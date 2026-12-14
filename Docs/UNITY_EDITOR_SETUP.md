# One-click Unity setup

The repository includes an Editor utility that builds the first playable menu shell and a placeholder Observatory scene.

## Run it

1. Open the project in Unity 6 and wait for scripts to compile.
2. In the top menu, choose **ECHOES OF TIME → Setup Main Menu + Observatory**.
3. Confirm the setup dialog.
4. Open the **Game** tab and press **Play**.
5. Test **Settings**, **Back**, **Quit**, and **Play**. Play opens the Observatory placeholder; Back returns to Boot.

The tool updates the existing `Boot.unity` scene, reuses the existing `MainMenuPanel` and `PlayButton`, creates the title and other menu controls, and assigns the controller references. It also creates `Observatory.unity` and adds both scenes to the active Build Settings scene list.

## What is not implemented yet

The Observatory is only a navigable placeholder. It is not the hidden-object gameplay level. The settings panel is a visual shell; language and audio controls still need to be implemented. The tool does not add ads, purchases, or paid content.

## Safety

The editor utility checks for the expected Canvas and MainMenuPanel before building the menu. Save your current scene changes before running it. If the expected objects are missing, it logs an error instead of creating a second unrelated menu.
