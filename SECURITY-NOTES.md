# Security Notes

## What the EXE Does

`Install-CrossRoad-English.exe` is a Windows Forms installer for CrossRoad 2.1 English Restoration.

It asks the user to select:

- an existing Arcanum install folder, used as the source for required base runtime/support files;
- a separate CrossRoad output folder, used as the install target.

It then creates the target folder, copies required files from the user-selected Arcanum install, extracts the embedded CrossRoad English restoration payload, and places the installed launcher `CrossRoad 2.1 English Restoration.exe` in the target folder.

The launcher starts `Arcanum.exe` from the installed CrossRoad folder and reminds the user to select the CrossRoad module from the in-game Options / Settings menu before starting New Journey.

## What Files It Writes Or Copies

The installer writes to the user-selected CrossRoad output folder. Based on source inspection and release reports, expected writes include:

- target folder creation;
- copied base runtime/support files from the user's own Arcanum install;
- the embedded CrossRoad English restoration payload;
- `CrossRoad 2.1 English Restoration.exe`;
- normal installed support folders and files needed by the module.

The installer source also contains backup-copy behavior when overwriting a target file inside the selected output tree.

## What It Does Not Do

The installer and launcher are not intended to do any of the following:

- modify the source Arcanum install folder;
- repack DAT files during install;
- download files;
- call a remote server;
- collect telemetry;
- install an updater;
- install a Windows service;
- add startup persistence;
- write outside the selected install/output folders, except normal Windows folder browsing and optional detection of common Arcanum install locations.

No network APIs, updater flow, hidden downloader, or helper executable route is present in the available source snapshot.

## Network Behavior

No network behavior is intended. The available installer and launcher source snapshots do not use `HttpClient`, `WebClient`, remote URLs, downloads, sockets, telemetry endpoints, or update checks.

## Persistence

No persistence outside the selected install/output folders is intended. The installer may read standard Windows uninstall registry locations to help locate existing Arcanum installs, but the available source snapshot does not create startup entries, services, scheduled tasks, or updater persistence.

## How To Inspect Or Build

Source snapshots are available in:

- `installer-source/CrossRoadEnglishInstaller.cs`
- `launcher-source/CrossRoadEnglishLauncher.cs`

These are source snapshots for transparency review. They are not the original CrossRoad development repository.

The final Nexus installer embeds a large payload ZIP and UI resources. Rebuilding a byte-identical public EXE requires the same release payload/resource inputs that were embedded during packaging. This GitHub review folder intentionally does not include the full embedded CrossRoad payload or the final 1.4 GB installer binary.