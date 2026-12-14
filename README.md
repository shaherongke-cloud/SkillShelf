# SkillShelf

[简体中文](README.zh-CN.md) · Windows x64 · .NET Framework 4.8 · MIT

Browse agent skills, inspect a public GitHub repository or ZIP, and restore a skill without overwriting local edits.

![SkillShelf demo](docs/preview.png)

## Try it

Run `build.cmd` from the source folder, then double-click Demo.cmd to explore the bundled example. Demo mode uses examples/ as the library, so changes made there persist. Run SkillShelf.exe normally for your own folders. Click EN for English.

1. Choose Codex, Agents or Claude Code. Search by folder name and read SKILL.md.
2. Choose Backup ZIP and save to a new filename outside the skill. Backups include hidden files except .git directories. Keep them private.
3. Import a ZIP or paste a public repository URL like https://github.com/openai/skills in From GitHub. Select the correct SKILL.md, review paths and instructions, and choose a new folder name. Only install trusted content. Review scripts separately before use.
4. To compare, select a local skill, click Check GitHub, enter the repository URL and choose the matching skill. The comparison is byte-for-byte and read-only. It does not determine which version is newer.

## Scope

Scans direct, non-hidden skill directories under %CODEX_HOME%\skills (default %USERPROFILE%\.codex\skills), %USERPROFILE%\.agents\skills and %USERPROFILE%\.claude\skills. No project folders or plug-in caches. No automatic sync or execution of skill scripts.

GitHub actions download a public default-branch archive from codeload.github.com. Max ZIP 32 MiB / 10,000 entries. Selected subtree up to 32 MiB / 1,000 files, SKILL.md up to 512 KiB. Use a local ZIP for larger repositories. Restore to an unused name. ZIP backups preserve file content, not permissions or empty folders.

Run test.cmd for isolated local tests. For contributions, include Windows version, expected and actual behavior and a minimal example with personal data removed.
