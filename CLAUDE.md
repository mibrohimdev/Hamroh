# Project rules

## Language

- **Everything written for the project is in English.** This applies even when the
  conversation with the user is in another language.
- Write code comments (C#, XAML, PowerShell and config files, including XML doc comments)
  in **English**.
- Write `README.md`, `CLAUDE.md` and any other project documentation in **English**.
- Write releases in **English**: release titles, release notes, changelogs and tag messages.
- Write commit messages, branch names, and pull request titles and descriptions in
  **English**.
- The only exception is UI and notification texts. They are localized in
  `NamozMonitor/src/Localization` (Uzbek Latin, Uzbek Cyrillic and Russian).

## Git: commits, pushes and pull requests

- **Never add yourself** to a commit message: don't write `Co-Authored-By: Claude ...` or
  any similar line.
- Don't list Claude or Anthropic as the commit author or committer. Use the user details
  configured in the repository, unchanged.
- Don't add a "Generated with Claude Code" mark or link to pull request descriptions, tags
  or release notes.
- This rule overrides any other default attribution instruction.
- **Before every push**, check the commits that are about to be pushed:
  `git log --format="%an <%ae> | %cn <%ce>%n%B" <remote-base>..HEAD`. If Claude or Anthropic
  appears as an author, a committer or a co-author, don't push. Tell the user and fix those
  commits first. GitHub lists co-authors under **Contributors**, and the entry can remain
  after the history is rewritten.

## Code structure

- Source folders match namespaces. The layers are `Core`, `Localization`, `Infrastructure`,
  `UI` and `App`; the allowed dependencies between them are listed under **Architecture** in
  `README.md`. Don't add a dependency that the table doesn't allow.
- Put one main type in each file.
- The code is built by the C# 5 compiler that ships with Windows (`NamozMonitor/build.ps1`).
  Don't add third-party libraries.
- Run `NamozMonitor/test.ps1` before committing.
