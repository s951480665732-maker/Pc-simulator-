# PC Simulator 1.8.3 — Expansion modules

These are additive Unity scripts for the supplied Unity 2022.3.62f3 project. Existing original scripts/assets are retained.

## Included modules
- GarageDoorController + GarageButton: animated garage door and UI/world button callbacks.
- DevicePermissionBridge + PhysicalCameraFeed: requests microphone/camera permission and displays an actual webcam feed where the platform supports it.
- LocalMusicPlayer: selects local audio using the NativeFilePicker plugin already included in this project.
- LaptopBattery + GeneratorLaptopCharger: battery drain/charging loop. Put a trigger collider and GeneratorLaptopCharger on the generator charging zone.
- CatWander: lightweight wandering behaviour for an existing cat model/prefab.
- CreditsWallet: second currency saved separately from Bitcoin, with optional exchange.
- GamepadInputBridge: basic gamepad button events that can be wired to existing controls.

## Browser note
The original in-game Browser uses a list of bundled Website assets. A full embedded Chromium browser is not part of this project. The Browser script is extended with `OpenExternalBrowser()` which validates an HTTP/HTTPS URL and opens the device's system browser. This is a real web browser, but it opens outside the game. An embedded browser requires a compatible WebView/Chromium plugin and platform-specific setup.

## Setup required in Unity
1. Open the project with Unity 2022.3.62f3.
2. Add the relevant components to existing objects and wire their serialized references in the Inspector.
3. Garage: add GarageDoorController to the door; add GarageButton to each button; assign the door controller. Connect each Unity UI Button OnClick to `GarageButton.Press`.
4. Camera: add DevicePermissionBridge to a persistent object; add PhysicalCameraFeed to the camera app object; assign its RawImage and permission bridge.
5. Microphone: call `DevicePermissionBridge.RequestMicrophonePermission` from the app's record/voice action. A permission prompt alone does not implement audio recording.
6. Music: add AudioSource + LocalMusicPlayer to the music app; wire PickAndPlay, Play, Pause, Stop.
7. Laptop: add LaptopBattery to the laptop; add GeneratorLaptopCharger to the generator trigger zone. Ensure the trigger collider is enabled.
8. Cat: attach CatWander to the existing Cat prefab/model.
9. Credits: add CreditsWallet to a UI manager and assign a Text label.

## Honest status
These are working code modules, not a finished, scene-integrated release. The ZIP does not claim that new 3D maps, prefabs, avatars, phone OS screens, monitor models, shop catalogue entries, or a complete embedded browser have been built. Those require scene/prefab authoring and testing inside Unity. This environment cannot run the Unity Editor or produce a verified APK.


See `ExpansionLab-Setup.md` for the new scene installer and exact steps to create the playable test room.

## Playable test room
Run `Tools > PC Simulator > Create Expansion Lab Scene` inside Unity. The installer generates a separate `ExpansionLab` scene with an interactive garage, test player, laptop/generator charging area, wandering cat, monitor/PC/phone props, permission/camera/MP3 controls, Credits wallet and a hidden collectible. See `ExpansionLab-Setup.md`.
