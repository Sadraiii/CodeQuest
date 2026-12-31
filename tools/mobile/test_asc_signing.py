#!/usr/bin/env python3
"""Tests for asc_signing.py. Run: python3 -I tools/mobile/test_asc_signing.py"""

import base64
import contextlib
import importlib.util
import io
import os
import pathlib
import plistlib
import sys
import tempfile
import unittest
from unittest import mock

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location("asc_signing", pathlib.Path(__file__).with_name("asc_signing.py"))
asc = importlib.util.module_from_spec(spec)
spec.loader.exec_module(asc)

IDENTITY = "Apple Distribution: Jane Doe (ABCDE12345)"
GROUP = "group.com.example.app"


def profile(groups, identifier="com.example.app.widgets", uuid="uuid"):
    """A .mobileprovision as Apple sends it: a plist wrapped in signature bytes."""
    plist = plistlib.dumps({"Entitlements": {
        "application-identifier": f"ABCDE12345.{identifier}",
        "com.apple.developer.team-identifier": "ABCDE12345",
        "keychain-access-groups": ["ABCDE12345.*"],
        "beta-reports-active": True,
        "com.apple.security.application-groups": groups,
    }})
    return {"profileContent": base64.b64encode(b"\x30\x82\0" + plist + b"\0\x01").decode(), "uuid": uuid}


class SigningTests(unittest.TestCase):
    def test_masks_identity_owner_name_and_team(self):
        self.assertEqual(
            asc.identity_masks(IDENTITY),
            [IDENTITY, "Jane Doe (ABCDE12345)", "Jane Doe", "ABCDE12345"],
        )

    def run_main(self, work, **patches):
        environment = {
            "SIGNING_DIR": str(work / "signing"), "BUNDLE_ID": "com.example.app", "ASC_KEY_ID": "KEY1",
            "ASC_ISSUER_ID": "issuer", "ASC_KEY_P8": "p8", "IOS_DIST_KEY": "key",
            "GITHUB_OUTPUT": str(work / "output"), "HOME": str(work),
        }
        api = mock.Mock()
        api.return_value.call.return_value = {"data": [{"attributes": {"bundleId": "com.example.app"}}]}
        defaults = {
            "Api": api,
            "find_or_register_bundle_id": mock.Mock(return_value="bundle"),
            "find_or_create_certificate": mock.Mock(return_value=("certificate", b"der")),
            "enable_app_groups": mock.Mock(),
            "create_profile": mock.Mock(return_value=profile([GROUP])),
            "import_into_keychain": mock.Mock(return_value=IDENTITY),
        }
        log = io.StringIO()
        with mock.patch.dict(os.environ, environment), mock.patch.multiple(asc, **{**defaults, **patches}), \
                contextlib.redirect_stdout(log):
            asc.main()
        return log.getvalue()

    def test_main_masks_the_identity_and_deletes_the_keys(self):
        with tempfile.TemporaryDirectory() as folder:
            work = pathlib.Path(folder)
            log = self.run_main(work)
            self.assertIn(f"::add-mask::{IDENTITY}\n", log)
            self.assertIn(f"codesign_key={IDENTITY}\n", (work / "output").read_text())
            output = (work / "output").read_text()
            signing = work / "signing"
            self.assertIn(f"widget_profile={signing / 'widgets.mobileprovision'}\n", output)
            self.assertIn(f"widget_entitlements={signing / 'widgets.entitlements'}\n", output)
            # No key is left; the widget's profile and entitlements are for the build.
            self.assertEqual(sorted(p.name for p in signing.iterdir()),
                             ["widgets.entitlements", "widgets.mobileprovision"])
            self.assertEqual(plistlib.loads((signing / "widgets.entitlements").read_bytes()), {
                "application-identifier": "ABCDE12345.com.example.app.widgets",
                "com.apple.developer.team-identifier": "ABCDE12345",
                "get-task-allow": False,
                "beta-reports-active": True,
                "com.apple.security.application-groups": [GROUP],
            })

    def test_a_profile_without_the_group_is_replaced(self):
        create = mock.Mock(side_effect=[profile([]), profile([GROUP], uuid="new")])
        with mock.patch.object(asc, "create_profile", create):
            attributes, _ = asc.profile_with_group(None, "bundle", "certificate", "name", GROUP, "id")
        self.assertEqual(attributes["uuid"], "new")
        self.assertEqual([c.args[-1] for c in create.call_args_list], [False, True])

    def test_a_group_that_is_not_assigned_fails_with_the_manual_step(self):
        log = io.StringIO()
        with mock.patch.object(asc, "create_profile", mock.Mock(return_value=profile(["group.other"]))), \
                contextlib.redirect_stdout(log), self.assertRaises(SystemExit):
            asc.profile_with_group(None, "bundle", "certificate", "name", GROUP, "com.example.app")
        self.assertIn("by hand", log.getvalue())

    def test_app_groups_is_turned_on_only_when_off(self):
        for listed, calls in (([], ["GET", "POST"]), ([{"attributes": {"capabilityType": "APP_GROUPS"}}], ["GET"])):
            api = mock.Mock()
            api.call.return_value = {"data": listed}
            with contextlib.redirect_stdout(io.StringIO()):
                asc.enable_app_groups(api, "bundle")
            self.assertEqual([c.args[0] for c in api.call.call_args_list], calls)

    def test_keys_are_deleted_when_signing_fails(self):
        with tempfile.TemporaryDirectory() as folder:
            work = pathlib.Path(folder)
            with self.assertRaises(SystemExit):
                self.run_main(work, import_into_keychain=mock.Mock(side_effect=SystemExit(1)))
            self.assertEqual(list((work / "signing").iterdir()), [])


if __name__ == "__main__":
    unittest.main()
