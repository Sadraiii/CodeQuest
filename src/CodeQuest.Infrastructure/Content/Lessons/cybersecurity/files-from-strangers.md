## A file name is input

A download page joins a folder and a name from the request. The name is chosen by the client.

```python
import posixpath

base = "/srv/files"
name = "../../etc/passwd"
print(posixpath.normpath(posixpath.join(base, name)))   # /etc/passwd
```

Each `..` climbs one folder. This is **path traversal**.

?> What does `posixpath.join("/srv/files", "/etc/passwd")` give?
- `/srv/files/etc/passwd`
+ `/etc/passwd`
- An error
hint: The second part starts with a slash.
why: An absolute part throws away everything before it. Checking only for `..` would miss this.

## Resolve first, then check

Build the full path, tidy it, then check that it is still inside your folder.

```python
import posixpath

def inside(base, name):
    path = posixpath.normpath(posixpath.join(base, name))
    return path.startswith(base + "/")

print(inside("/srv/files", "a/b.txt"))      # True
print(inside("/srv/files", "../files2"))    # False
```

On a real disk, links can point elsewhere too, so resolve them with `os.path.realpath` before the check. Better still, store files under names you generate.

?> Why compare with `base + "/"` and not just `base`?
- It is faster
- `startswith` needs a slash
+ So that a neighbour such as `/srv/files2` does not pass
hint: Think of another folder whose name starts the same way.
why: `/srv/files2/x` starts with `/srv/files` but is a different folder.

## Uploads

The client also chooses the file name, the declared type and the content. Decide on the server:

- Allow only the extensions you need, and check that the content looks like it.
- Limit the size.
- Give the file a new name that you generate.
- Store it outside the folder your web server can run code from.

?> An upload is called `photo.jpg` and says it is `image/jpeg`. What do you know?
+ Only what the client claims
- That it is a safe picture
- That it cannot contain code
hint: Who wrote the name and the type?
why: Both are sent by the client. The server has to check the content and decide how to store and serve it.

## Least privilege helps again

If the program that serves files can only read its own folder, a mistake in the path check exposes far less. Defences are layers: check the path, and run with few rights.

?> Which change limits the damage if the path check has a bug?
- A longer URL
+ Running the service as a user that can read only its file folder
- Hiding the download button
hint: The operating system has its own checks.
why: The operating system refuses the read even when the program asks for the wrong file.
