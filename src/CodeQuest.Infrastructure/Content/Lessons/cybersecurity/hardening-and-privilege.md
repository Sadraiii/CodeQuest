## Hardening means removing what you do not need

Hardening is changing a system's settings so there is less to attack and less to gain. A freshly installed machine is built to work for many people, so it often has services, accounts and permissions that your machine has no use for.

A basic pass looks like this on both Linux and Windows:

- Install updates, and decide who makes sure it keeps happening.
- Stop and disable services you do not use.
- Remove or disable unused accounts.
- Let the host firewall block incoming connections unless you have a reason to allow them.
- Give each account and service only the rights its job needs.

On a Linux server you reach over SSH, a few lines in `sshd_config` close common doors. The third one matters because keyboard-interactive login can otherwise still ask for a password. Set up and test key login first, or you can lock yourself out.

```text
PermitRootLogin no
PasswordAuthentication no
KbdInteractiveAuthentication no
```

`sudo sshd -T` prints the settings the SSH server ends up with, including defaults and included files.

?> You have hardened a lab server by editing `sshd_config`. What is the best evidence that password login is off?
- The file contains the line `PasswordAuthentication no`
- The server has not logged any errors since the edit
+ A login attempt with a password, made from another lab machine, is refused
hint: A setting in a file and the behaviour of the running service can differ.
why: The service may not have reloaded, or another file may override the line. Testing the behaviour from outside shows what an attacker would actually meet.

## Privilege escalation on Linux

Privilege escalation is getting more rights than you were given, for example going from an ordinary user to `root`. The usual cause is something that runs with high rights and that a low user can influence.

On your own lab machine, these commands show where to look:

```bash
sudo -l                                  # what may I run through sudo?
find / -perm -4000 -type f 2>/dev/null   # programs with the SUID bit
ls -l /opt/scripts                       # who can change scripts that root runs?
```

A SUID program runs with the rights of the file's owner, whoever starts it. Some are expected, such as `passwd`. A SUID bit on an editor, an interpreter or a home-made tool owned by root is a finding.

The fix is the same idea every time: whatever `root` runs must be writable only by `root`, including the folder it sits in.

?> Root runs this file every night. What is wrong?
```text
-rwxrwxrwx 1 root root 214 /opt/scripts/cleanup.sh
```
+ Any user on the machine can change what root will run
- The file should not be owned by root
- Scripts must never be executable
hint: Read the last three permission letters. Who do they apply to?
why: The last `rwx` gives everyone write access. A low user can add a command, and it runs as root at the next scheduled time.

## Privilege escalation on Windows

Windows has the same weak spots under other names. Services often run as `LocalSystem`, which has very high rights on the machine. If an ordinary user can replace the service's program or change its settings, that user can borrow those rights.

```powershell
whoami /priv                                   # privileges held by this account
Get-LocalGroupMember -Group "Administrators"   # who is a local administrator?
sc.exe qc LabService                           # which file runs, and as which account
icacls "C:\LabApp\service.exe"                 # who may change that file
```

In `icacls` output, `F` is full control and `M` is modify. Either one for `Users` on a service program is a serious problem.

Also read the service path. If it contains spaces and has no quotation marks, Windows may try shorter paths first, such as `C:\Program.exe`. That is only exploitable if the user can write there, and the fix is to quote the path.

Daily work in an administrator account is its own risk: anything you start by mistake gets your rights. Use a standard account and elevate only for the task.

?> A service runs as LocalSystem. `icacls` shows that the group `Users` has `M` on its `.exe` file. What should the fix be?
- Rename the service so it is harder to find
+ Remove the modify right, so only administrators and the system can change the file
- Ask users not to open that folder
hint: The fix has to hold even when a user tries on purpose.
why: The weakness is the right itself. Remove it from the file and its folder, then check again with an ordinary account.

## Passwords

Guessing happens in two places. **Online** guessing goes through a login form, where the server can slow it down and notice it. **Offline** guessing happens after someone has copied the password hashes, and then only the strength of the password and the cost of the hash stand in the way.

[NIST SP 800-63B](https://pages.nist.gov/800-63-4/sp800-63b.html) says what a system that checks passwords should do:

- Require at least 15 characters when the password is the only factor (8 if it is part of multi-factor login).
- Reject passwords that are common or known from breaches.
- Do not demand a mix of character types.
- Do not force changes on a schedule. Force a change when there is evidence of compromise.

Add multi-factor authentication where you can, use a password manager, and never reuse a password between systems. A local administrator password that is the same on every machine lets one stolen password open all of them.

?> Which change makes a login system follow the NIST guidance better?
- Force everyone to pick a new password every 30 days
- Require one capital letter, one digit and one symbol
+ Refuse new passwords that appear on a list of breached passwords
hint: Think about which rule targets the passwords attackers actually try.
why: Attackers try known and common passwords first. Scheduled changes and composition rules push people toward predictable patterns.
