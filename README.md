# CrossRoad 2.1 English Restoration

This repository is a public transparency and review package for the CrossRoad 2.1 English Restoration Nexus release.

It is an English restoration/translation package for CrossRoad 2.1. Original CrossRoad module/content is by Nataku. English restoration, packaging, installer, and launcher work are by TechErrorCode.

This is not the original CrossRoad development repository. The original development repo was not available for this review package. This repo exists so reviewers can inspect the public release documentation, installer/launcher source snapshots, hashes, release manifest, and security notes around the Nexus installer upload.

The Nexus ZIP contains one root executable, `Install-CrossRoad-English.exe`. That EXE is only an installer. It embeds the CrossRoad English restoration payload and installs a small launcher named `CrossRoad 2.1 English Restoration.exe` into the selected output folder.

The installer and launcher do not include telemetry, network calls, an updater, hidden downloads, background services, or bundled helper executables. The package requires the user's own installed copy of Arcanum and does not include the base Arcanum game files.

Status: public beta / spot-tested. The release has not completed full start-to-finish QA. Remaining French text, dialogue issues, crashes, or progression blockers should still be reported.

## Repository Contents

- `README.md` - review overview.
- `INSTALL.md` - install and first-launch instructions.
- `CHANGELOG.md` - public beta release history.
- `CREDITS.md` - original author and restoration credits.
- `SECURITY-NOTES.md` - installer behavior and inspection notes.
- `RELEASE-MANIFEST.txt` - file manifest for the final Nexus ZIP.
- `SHA256SUMS.txt` - hashes for the final ZIP and review-repo files.
- `LICENSE-NOTES.md` - rights and redistribution notes.
- `installer-source/` - available C# installer source snapshot.
- `launcher-source/` - available C# launcher source snapshot.
- `assets/` - available packaging UI branding assets only.
- `NEXUS-REVIEW-REPLY.txt` - short Nexus reply draft with a GitHub URL placeholder.

## Important Scope Notes

The final Nexus ZIP is not included in this GitHub review folder because the installer binary is about 1.4 GB and contains the embedded CrossRoad payload. Use `SHA256SUMS.txt` and `RELEASE-MANIFEST.txt` to compare the Nexus upload against this review package.

No unrelated project files, internal working files, dev/test/temp files, private notes, or personal paths are intended to be included in this review repository.
