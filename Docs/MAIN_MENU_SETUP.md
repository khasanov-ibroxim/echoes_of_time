# Main Menu Setup

This guide wires the first menu buttons to the Unity scene.

## 1. Add the controller

1. Open `Assets/_Project/Scenes/Boot.unity`.
2. Select `MainMenuPanel` in the Hierarchy.
3. Add the `MainMenuController` component.
4. Assign the `PlayButton` to **Play Button**.
5. Assign the other button references only after creating those buttons.
6. Leave **First Level Scene Name** as `Observatory`.

## 2. Connect the Play button

The controller registers its own button listeners. Do not also add a duplicate Play action in the Button's **On Click()** list.

## 3. Add the first gameplay scene later

The Play button checks whether `Observatory` can be loaded before changing scenes. Until that scene exists and is included in the active Build Profile, clicking Play logs a clear warning instead of throwing a scene-loading exception.

Create `Observatory.unity`, then add it to **File > Build Profiles > Scene List** (the exact menu wording can vary by Unity version).

## 4. Settings and Quit

- Create a Settings panel under the Canvas and assign it to **Settings Panel**.
- Assign Settings and Close buttons when they exist.
- Quit exits a built player. In the Editor it writes a message to the Console, because `Application.Quit()` does not close the Editor.
