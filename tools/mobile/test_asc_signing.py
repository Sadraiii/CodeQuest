#!/usr/bin/env python3
"""Tests for asc_signing.py. Run: python3 -I tools/mobile/test_asc_signing.py"""

import contextlib
import importlib.util
import io
import os
import pathlib
import sys
import tempfile
import unittest
from unittest import mock

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location("asc_signing", pathlib.Path(__file__).with_name("asc_signing.py"))
asc = importlib.util.module_from_spec(spec)
spec.loader.exec_module(asc)

IDENTITY = "Apple Distribution: Jane Doe (ABCDE12345)"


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
            "create_profile": mock.Mock(return_value={"profileContent": "", "uuid": "uuid"}),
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
            self.assertEqual(list((work / "signing").iterdir()), [])

    def test_keys_are_deleted_when_signing_fails(self):
        with tempfile.TemporaryDirectory() as folder:
            work = pathlib.Path(folder)
            with self.assertRaises(SystemExit):
                self.run_main(work, import_into_keychain=mock.Mock(side_effect=SystemExit(1)))
            self.assertEqual(list((work / "signing").iterdir()), [])


if __name__ == "__main__":
    unittest.main()
