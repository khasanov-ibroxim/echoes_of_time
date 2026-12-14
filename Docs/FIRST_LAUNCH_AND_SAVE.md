# First launch and save flow

- On a fresh local profile, selecting **PLAY** opens a three-page story introduction.
- The intro is shown in Russian when the operating system language is Russian; otherwise it uses English.
- Completing the intro stores `hasSeenIntro` locally and opens the Observatory scene.
- On later launches, the main menu button reads **CONTINUE** and loads the last saved scene.
- The Chapter 1 demo save currently stores the intro flag and scene checkpoint using Unity PlayerPrefs. The save schema is versioned so stage, found-object, puzzle, and journal progress can be added as those gameplay systems are implemented.
- The intro overlay is created at runtime inside the existing Boot Canvas; no manual scene hierarchy changes are required.

## Unity verification

Open the project, allow scripts to compile, then test:
1. Clear the local save only for testing (use a fresh device/profile or clear PlayerPrefs).
2. Press Play and complete all three intro pages.
3. Confirm Observatory opens.
4. Return to Boot and press Play again; it should load Observatory directly and show CONTINUE.
