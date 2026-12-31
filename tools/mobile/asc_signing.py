#!/usr/bin/env python3
"""Gets the runner ready to sign an App Store build, using only an App Store Connect API key.

Needs no Mac and no certificate request made by hand. It
  1. finds the distribution certificate that belongs to IOS_DIST_KEY, or creates it;
  2. registers the bundle ids of the app and its widgets if needed, turns App Groups on for both
     and checks that the app record exists;
  3. creates (or reuses) an App Store provisioning profile for each;
  4. puts certificate, key and profiles where codesign looks for them, and writes the
     entitlements the widgets are signed with.

The API can't create an App Group or assign it to a bundle id, so that is done once by hand
(docs/iphone.md); this script fails with a message until it is.

The private key stays the same from run to run (it is a secret), so the certificate
is created once and then reused. Nothing is ever revoked.

Outputs (GITHUB_OUTPUT): codesign_key, profile_name, widget_profile, widget_entitlements.
Environment: ASC_KEY_ID, ASC_ISSUER_ID, ASC_KEY_P8, IOS_DIST_KEY, BUNDLE_ID, SIGNING_DIR.
Secrets and API payloads are never printed; the signing identity (a person's name and team id)
is masked in the Actions log. The key files are deleted before this script ends.
"""

import base64
import json
import os
import pathlib
import plistlib
import re
import secrets
import subprocess
import sys
import time
import urllib.error
import urllib.parse
import urllib.request

API = "https://api.appstoreconnect.apple.com"
PROFILE_NAME = "CodeQuest CI App Store"
WIDGET_PROFILE_NAME = "CodeQuest CI App Store Widgets"
APP_GROUPS_KEY = "com.apple.security.application-groups"
# macOS's own LibreSSL writes .p12 files that `security import` can always read.
OPENSSL = "/usr/bin/openssl" if os.path.exists("/usr/bin/openssl") else "openssl"


def fail(message):
    print(f"::error::{message}")
    sys.exit(1)


def env(name):
    value = os.environ.get(name, "").strip()
    if not value:
        fail(f"{name} is empty. Add the environment secret (see docs/iphone.md).")
    return value


def run(*args, stdin=None):
    done = subprocess.run(args, input=stdin, capture_output=True)
    if done.returncode != 0:
        # Name the tool and subcommand only: arguments can hold a password.
        fail(f"{os.path.basename(args[0])} {args[1]} failed: {done.stderr.decode(errors='replace').strip()}")
    return done.stdout


def write_private(path, data):
    fd = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_TRUNC, 0o600)
    with os.fdopen(fd, "wb") as f:
        f.write(data)


def b64url(data):
    return base64.urlsafe_b64encode(data).rstrip(b"=").decode()


def der_to_raw(der):
    """An ECDSA signature from openssl (DER) as the 64 bytes r||s that JWT ES256 wants."""
    pos = 3 if der[1] == 0x81 else 2
    parts = []
    for _ in range(2):
        length = der[pos + 1]
        value = der[pos + 2 : pos + 2 + length]
        parts.append(value.lstrip(b"\0").rjust(32, b"\0"))
        pos += 2 + length
    return b"".join(parts)


class Api:
    def __init__(self, key_id, issuer_id, key_path):
        self.key_id, self.issuer_id, self.key_path = key_id, issuer_id, key_path

    def token(self):
        now = int(time.time())
        header = {"alg": "ES256", "kid": self.key_id, "typ": "JWT"}
        claims = {"iss": self.issuer_id, "iat": now, "exp": now + 600, "aud": "appstoreconnect-v1"}
        body = ".".join(b64url(json.dumps(part).encode()) for part in (header, claims))
        der = run(OPENSSL, "dgst", "-sha256", "-sign", self.key_path, stdin=body.encode())
        return f"{body}.{b64url(der_to_raw(der))}"

    def call(self, method, path, query=None, data=None):
        url = API + path + ("?" + urllib.parse.urlencode(query) if query else "")
        request = urllib.request.Request(url, method=method)
        request.add_header("Authorization", f"Bearer {self.token()}")
        if data is not None:
            request.add_header("Content-Type", "application/json")
            request.data = json.dumps({"data": data}).encode()
        try:
            with urllib.request.urlopen(request, timeout=60) as response:
                raw = response.read()
        except urllib.error.HTTPError as error:
            try:
                details = "; ".join(e.get("detail") or e.get("title", "") for e in json.load(error)["errors"])
            except (ValueError, KeyError):
                details = error.reason
            hint = ""
            if error.code == 401:
                hint = " Check ASC_KEY_ID, ASC_ISSUER_ID and ASC_KEY_P8."
            elif error.code == 403:
                hint = " The API key needs the Admin role, and the latest Apple agreements must be accepted."
            fail(f"Apple API {method} {path} returned {error.code}: {details}{hint}")
        return json.loads(raw) if raw else {}


def public_key(private_key_path):
    return run(OPENSSL, "pkey", "-in", private_key_path, "-pubout", "-outform", "DER")


def certificate_matches(der, wanted_public_key, work):
    path = work / "candidate.cer"
    path.write_bytes(der)
    pem = run(OPENSSL, "x509", "-inform", "DER", "-in", str(path), "-pubkey", "-noout")
    (work / "candidate.pub").write_bytes(pem)
    found = run(OPENSSL, "pkey", "-pubin", "-in", str(work / "candidate.pub"), "-outform", "DER")
    still_valid = subprocess.run(
        [OPENSSL, "x509", "-inform", "DER", "-in", str(path), "-checkend", "86400", "-noout"],
        capture_output=True,
    ).returncode == 0
    return found == wanted_public_key and still_valid


def find_or_create_certificate(api, key_path, work):
    wanted = public_key(key_path)
    listed = api.call("GET", "/v1/certificates", {
        "filter[certificateType]": "DISTRIBUTION,IOS_DISTRIBUTION",
        "limit": 200,
    })["data"]
    for item in listed:
        der = base64.b64decode(item["attributes"]["certificateContent"])
        if certificate_matches(der, wanted, work):
            print("Reusing the distribution certificate that belongs to IOS_DIST_KEY.")
            return item["id"], der

    print("No certificate for IOS_DIST_KEY yet; asking Apple for one.")
    csr = run(OPENSSL, "req", "-new", "-key", key_path, "-subj", "/CN=CodeQuest CI/C=US")
    if listed:
        print(f"Note: the team already has {len(listed)} distribution certificate(s). Apple limits how many "
              "can exist; if the next step is refused, revoke an unused one at "
              "https://developer.apple.com/account/resources/certificates/list and run again.")
    created = api.call("POST", "/v1/certificates", data={
        "type": "certificates",
        "attributes": {"certificateType": "DISTRIBUTION", "csrContent": csr.decode()},
    })["data"]
    return created["id"], base64.b64decode(created["attributes"]["certificateContent"])


def find_or_register_bundle_id(api, identifier, name="CodeQuest"):
    listed = api.call("GET", "/v1/bundleIds", {"filter[identifier]": identifier, "limit": 200})["data"]
    for item in listed:
        # The filter also returns longer ids that start the same way.
        if item["attributes"]["identifier"] == identifier:
            return item["id"]
    print(f"Registering the bundle id {identifier}.")
    return api.call("POST", "/v1/bundleIds", data={
        "type": "bundleIds",
        "attributes": {"identifier": identifier, "name": name, "platform": "IOS"},
    })["data"]["id"]


def enable_app_groups(api, bundle_resource_id):
    listed = api.call("GET", f"/v1/bundleIds/{bundle_resource_id}/bundleIdCapabilities")["data"]
    if any(item["attributes"]["capabilityType"] == "APP_GROUPS" for item in listed):
        return
    print("Turning App Groups on for a bundle id.")
    api.call("POST", "/v1/bundleIdCapabilities", data={
        "type": "bundleIdCapabilities",
        "attributes": {"capabilityType": "APP_GROUPS"},
        "relationships": {"bundleId": {"data": {"type": "bundleIds", "id": bundle_resource_id}}},
    })


def create_profile(api, bundle_resource_id, certificate_id, name=PROFILE_NAME, replace=False):
    listed = api.call("GET", "/v1/profiles", {"filter[name]": name, "limit": 200})["data"]
    for item in listed:
        if item["attributes"]["name"] != name:
            continue
        certificates = api.call("GET", f"/v1/profiles/{item['id']}/certificates", {"limit": 200})["data"]
        bundle = api.call("GET", f"/v1/profiles/{item['id']}/bundleId")["data"]
        if (not replace and item["attributes"]["profileState"] == "ACTIVE"
                and bundle["id"] == bundle_resource_id
                and any(c["id"] == certificate_id for c in certificates)):
            print("Reusing the App Store provisioning profile.")
            return item["attributes"]
        # Only profiles with this workflow's own name are ever removed.
        api.call("DELETE", f"/v1/profiles/{item['id']}")

    print("Creating the App Store provisioning profile.")
    return api.call("POST", "/v1/profiles", data={
        "type": "profiles",
        "attributes": {"name": name, "profileType": "IOS_APP_STORE"},
        "relationships": {
            "bundleId": {"data": {"type": "bundleIds", "id": bundle_resource_id}},
            "certificates": {"data": [{"type": "certificates", "id": certificate_id}]},
        },
    })["data"]["attributes"]


def profile_entitlements(content):
    """The entitlements a .mobileprovision grants: a plist inside a signed envelope."""
    start, end = content.find(b"<?xml"), content.find(b"</plist>")
    if start < 0 or end < 0:
        fail("Apple sent a provisioning profile without a readable plist.")
    return plistlib.loads(content[start : end + len(b"</plist>")])["Entitlements"]


def profile_with_group(api, bundle_resource_id, certificate_id, name, group, identifier):
    """A profile that grants the App Group, as (attributes, content). A reused one may predate it."""
    for replace in (False, True):
        profile = create_profile(api, bundle_resource_id, certificate_id, name, replace)
        content = base64.b64decode(profile["profileContent"])
        if group in profile_entitlements(content).get(APP_GROUPS_KEY, []):
            return profile, content
    fail(f"The App Group {group} is not assigned to {identifier}. Apple's API can't do that: register the "
         "group and assign it to both bundle ids by hand (docs/iphone.md, step 2), then run this again.")


def widget_signing_entitlements(granted, group):
    """What the widget extension is signed with. .NET passes this file to codesign as it is."""
    wanted = {key: granted[key] for key in ("application-identifier", "com.apple.developer.team-identifier")}
    wanted["get-task-allow"] = False
    if "beta-reports-active" in granted:
        wanted["beta-reports-active"] = granted["beta-reports-active"]
    wanted[APP_GROUPS_KEY] = [group]
    return wanted


def install_profile(profile, content):
    home = pathlib.Path.home()
    # Xcode 16 moved the folder; write both so every tool finds it.
    for folder in (home / "Library/MobileDevice/Provisioning Profiles",
                   home / "Library/Developer/Xcode/UserData/Provisioning Profiles"):
        folder.mkdir(parents=True, exist_ok=True)
        (folder / f"{profile['uuid']}.mobileprovision").write_bytes(content)


def import_into_keychain(key_path, certificate_der, work):
    password = secrets.token_urlsafe(24)
    print(f"::add-mask::{password}", flush=True)
    cer, pem, p12 = work / "dist.cer", work / "dist.pem", work / "dist.p12"
    cer.write_bytes(certificate_der)
    run(OPENSSL, "x509", "-inform", "DER", "-in", str(cer), "-out", str(pem))
    os.environ["P12_PASSWORD"] = password
    run(OPENSSL, "pkcs12", "-export", "-inkey", key_path, "-in", str(pem),
        "-out", str(p12), "-passout", "env:P12_PASSWORD")

    keychain = str(work / "signing.keychain-db")
    run("security", "create-keychain", "-p", password, keychain)
    run("security", "set-keychain-settings", "-lut", "21600", keychain)
    run("security", "unlock-keychain", "-p", password, keychain)
    run("security", "import", str(p12), "-k", keychain, "-P", password,
        "-T", "/usr/bin/codesign", "-T", "/usr/bin/security")
    run("security", "set-key-partition-list", "-S", "apple-tool:,apple:,codesign:",
        "-s", "-k", password, keychain)
    existing = re.findall(r'"(.+)"', run("security", "list-keychains", "-d", "user").decode())
    run("security", "list-keychains", "-d", "user", "-s", keychain, *existing)
    p12.unlink()

    identities = run("security", "find-identity", "-v", "-p", "codesigning", keychain).decode()
    match = re.search(r'"((?:Apple|iPhone) Distribution: [^"]+)"', identities)
    if not match:
        fail("The certificate was imported but macOS does not accept it for code signing.")
    return match[1]


def identity_masks(identity):
    """The strings to hide in the log: the identity, the part naming the person or company, and the team id."""
    owner = identity.partition(": ")[2]
    team = re.search(r"\(([A-Z0-9]+)\)$", owner)
    name = owner[: team.start()].strip() if team else ""
    return [part for part in (identity, owner, name, team[1] if team else "") if part]


def main():
    work = pathlib.Path(env("SIGNING_DIR"))
    work.mkdir(mode=0o700, parents=True, exist_ok=True)
    bundle_id = env("BUNDLE_ID")
    key_id = env("ASC_KEY_ID")
    if not re.fullmatch(r"[A-Za-z0-9]+", key_id):
        fail("ASC_KEY_ID should be only letters and digits.")

    # Secrets pasted on Windows arrive with CRLF line endings.
    p8_path = work / "asc.p8"
    key_path = work / "dist.key"
    try:
        write_private(p8_path, (env("ASC_KEY_P8").replace("\r", "") + "\n").encode())
        sign(work, p8_path, key_path, bundle_id, key_id)
    finally:
        # Certificate and key are in the keychain by now; the upload step writes its own copy of the API key.
        for path in (p8_path, key_path, work / "dist.p12"):
            path.unlink(missing_ok=True)


def sign(work, p8_path, key_path, bundle_id, key_id):
    dist_key = env("IOS_DIST_KEY").replace("\r", "") + "\n"
    if "BEGIN OPENSSH PRIVATE KEY" in dist_key:
        fail("IOS_DIST_KEY is in OpenSSH format. Make it again with `-m PEM` (see docs/iphone.md).")
    write_private(key_path, dist_key.encode())

    api = Api(key_id, env("ASC_ISSUER_ID"), str(p8_path))

    group, widget_id = f"group.{bundle_id}", f"{bundle_id}.widgets"
    bundle_resource_id = find_or_register_bundle_id(api, bundle_id)
    widget_resource_id = find_or_register_bundle_id(api, widget_id, "CodeQuest Widgets")
    for resource_id in (bundle_resource_id, widget_resource_id):
        enable_app_groups(api, resource_id)
    apps = api.call("GET", "/v1/apps", {"filter[bundleId]": bundle_id})["data"]
    if not any(a["attributes"]["bundleId"] == bundle_id for a in apps):
        fail(f"App Store Connect has no app with bundle id {bundle_id}. "
             "Create the app record (docs/iphone.md, step 3) and run this again.")

    certificate_id, certificate_der = find_or_create_certificate(api, str(key_path), work)
    install_profile(*profile_with_group(
        api, bundle_resource_id, certificate_id, PROFILE_NAME, group, bundle_id))
    widget_profile, widget_content = profile_with_group(
        api, widget_resource_id, certificate_id, WIDGET_PROFILE_NAME, group, widget_id)
    install_profile(widget_profile, widget_content)

    identity = import_into_keychain(str(key_path), certificate_der, work)

    # Before anything can print it: the build step's log would otherwise show who signs.
    for value in identity_masks(identity):
        print(f"::add-mask::{value}", flush=True)

    profile_path, entitlements_path = work / "widgets.mobileprovision", work / "widgets.entitlements"
    profile_path.write_bytes(widget_content)
    entitlements = widget_signing_entitlements(profile_entitlements(widget_content), group)
    entitlements_path.write_bytes(plistlib.dumps(entitlements))

    with open(env("GITHUB_OUTPUT"), "a", encoding="utf-8") as output:
        output.write(f"codesign_key={identity}\n")
        output.write(f"profile_name={PROFILE_NAME}\n")
        output.write(f"widget_profile={profile_path}\n")
        output.write(f"widget_entitlements={entitlements_path}\n")
    print("Signing is ready.")


if __name__ == "__main__":
    main()
