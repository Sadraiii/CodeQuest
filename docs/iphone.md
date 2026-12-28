# CodeQuest on your iPhone

No Mac needed. GitHub's Mac builds and signs the app, and you install it with TestFlight.
You do steps 1 to 4 once. After that, a new version is step 5 alone.

You need your paid Apple Developer account, a Windows PC and an iPhone with
[TestFlight](https://apps.apple.com/app/testflight/id899247664) installed.

Sign in to [App Store Connect](https://appstoreconnect.apple.com/) first and accept any agreement
it shows you (also under **Business**). Uploads and new apps are blocked until you do.

## 1. Register the app's identifier

In [Identifiers](https://developer.apple.com/account/resources/identifiers/list), press **+**, choose
**App IDs**, then **App**. Description `CodeQuest`, **Explicit** Bundle ID `com.sadraiii.codequest`.
No capabilities needed. **Register**.
([Apple's guide](https://developer.apple.com/help/account/identifiers/register-an-app-id/))

## 2. Create the app record

In App Store Connect: **Apps → + → New App**. Platform **iOS**, any free name (for example
`CodeQuest Sadra`, because names are unique across the App Store), your language, bundle ID
`com.sadraiii.codequest`, SKU `codequest`, **Full Access**, **Create**.
([Apple's guide](https://developer.apple.com/help/app-store-connect/create-an-app-record/add-a-new-app/))

## 3. Create the two keys

**An App Store Connect API key** lets GitHub talk to Apple for you.

1. **Users and Access → Integrations → App Store Connect API → Team Keys**. The first time, press
   **Request Access**.
2. **Generate API Key** (or **+**). Name `GitHub`, access **Admin**. Admin is needed to create the
   signing certificate.
3. Note the **Key ID** (in the key's row) and the **Issuer ID** (above the list).
4. **Download** the `AuthKey_….p8` file. Apple lets you download it only once.

([Apple's guide](https://developer.apple.com/documentation/appstoreconnectapi/creating-api-keys-for-app-store-connect-api))

**A signing key** is what your app's certificate belongs to. Open PowerShell and run this, pressing
**Enter** twice when it asks for a passphrase (leave it empty):

```powershell
ssh-keygen -t rsa -b 2048 -m PEM -f "$HOME\codequest-signing-key"
```

Keep that file and the `.p8` somewhere safe, for example in your password manager. Never commit them.

## 4. Add four secrets to a GitHub environment

In the [repository](https://github.com/sadraiii/codequest):
**Settings → Environments → New environment**, name it `testflight`, **Configure environment**.

1. Under **Deployment branches and tags**, choose **Selected branches and tags**, then
   **Add deployment branch or tag rule** and enter `main`.
2. Under **Environment secrets**, add the four secrets below with **Add environment secret**.

([GitHub's guide](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments))

Do step 1 before the first run: a run creates a missing environment without any restriction. If you
already added these as repository secrets, delete those under **Settings → Secrets and variables →
Actions**.

| Name | Value |
| --- | --- |
| `ASC_KEY_ID` | the Key ID |
| `ASC_ISSUER_ID` | the Issuer ID |
| `ASC_KEY_P8` | everything in the `.p8` file |
| `IOS_DIST_KEY` | everything in `codequest-signing-key` (the one **without** `.pub`) |

To copy a file to the clipboard so you can paste it (change the `.p8` name to yours):

```powershell
Get-Content -Raw "$HOME\Downloads\AuthKey_XXXXXXXXXX.p8" | Set-Clipboard
Get-Content -Raw "$HOME\codequest-signing-key" | Set-Clipboard
```

The repository is public, but secrets are not. Use environment secrets, not repository secrets:
any workflow on any branch can read a repository secret, so anyone with write access could add one
that does. Environment secrets only go to jobs that name the `testflight` environment and run from
`main`. Whatever is merged into `main` can therefore use them, so review pull requests before merging.

## 5. Build and upload

The workflow has to be on the `main` branch first (merge the pull request that adds it). Then:
**Actions → iOS TestFlight → Run workflow → Run workflow**.
([GitHub's guide](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/manually-run-a-workflow))

On the first run it creates the certificate and provisioning profile itself; later runs reuse them.
When it turns green, Apple still needs a while to process the build before it shows up under your
app's **TestFlight** tab.

## 6. Install on your iPhone (first time)

1. In your app's **TestFlight** tab, press **+** next to **Internal Testing**, name the group `Me`,
   keep **Enable automatic distribution** on, and **Create**.
2. Press **+** next to Testers and add yourself.
3. Open the invitation email on your iPhone, or just open TestFlight, and press **Install**.

([Apple's guide](https://developer.apple.com/help/app-store-connect/test-a-beta-version/add-internal-testers/))

Later builds appear in TestFlight by themselves.

## Good to know

- **Builds expire after 90 days.** Run the workflow again for a fresh one.
  ([TestFlight overview](https://developer.apple.com/help/app-store-connect/test-a-beta-version/testflight-overview/))
- **No review for you.** Internal testers (up to 100 people on your App Store Connect team) get builds
  straight from the upload. Apple describes App Review for *external* testers and the App Store.
  ([TestFlight](https://developer.apple.com/testflight/))
- **If you later publish it**, the rule that matters is
  [guideline 2.5.2](https://developer.apple.com/app-store/review/guidelines/):

  > Apps should be self-contained in their bundles, and may not read or write data outside the designated
  > container area, nor may they download, install, or execute code which introduces or changes features
  > or functionality of the app, including other apps. Educational apps designed to teach, develop, or
  > allow students to test executable code may, in limited circumstances, download code provided that such
  > code is not used for other purposes. Such apps must make the source code provided by the app completely
  > viewable and editable by the user.

  CodeQuest ships its Python and C# runtimes inside the app and runs what the learner types and can
  see. That fits the rule as written, but only App Review decides.

## When the workflow fails

| Message | Fix |
| --- | --- |
| Missing secret | Add it to the `testflight` environment (step 4). The names must match exactly. |
| Branch is not allowed to deploy to testflight | Run the workflow from `main`. |
| `401` from Apple | One of `ASC_KEY_ID`, `ASC_ISSUER_ID`, `ASC_KEY_P8` is wrong. |
| `403` from Apple | The API key must be **Admin**, and all agreements accepted. |
| No app with bundle id | Do step 2. |
| Creating the certificate is refused | Your team is at Apple's certificate limit. Revoke an unused distribution certificate under [Certificates](https://developer.apple.com/account/resources/certificates/list) and run again. |
| `IOS_DIST_KEY is in OpenSSH format` | Make the key again with `-m PEM` (step 3) and update the secret. |

## For developers

- **iOS simulator** runs on pull requests: it builds the app, runs its self-test in a simulator
  (screenshots and logs are in the `ios-simulator` artifact) and compiles an unsigned Release build.
- Xcode, the .NET workload and the SDK are pinned together in `tools/mobile/setup.sh` and the two
  `ios-*.yml` workflows. Each [.NET for iOS release](https://github.com/dotnet/macios/releases) needs
  one exact Xcode.
- From [April 2027](https://developer.apple.com/app-store/submitting/) Apple requires uploads built with
  the iOS 27 SDK. The pinned Xcode 27.2 already is.
