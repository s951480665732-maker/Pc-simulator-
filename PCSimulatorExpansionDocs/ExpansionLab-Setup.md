# ExpansionLab installation

1. Open the supplied project in **Unity 2022.3.62f1**.
2. Wait for import/compilation to finish.
3. In the Unity menu choose **Tools → PC Simulator → Create Expansion Lab Scene**.
4. The installer creates `Assets/Scenes/ExpansionLab.unity` and adds it to Build Settings.
5. Open that scene and press Play. Controls: WASD, mouse look, Space jump, Escape unlocks/locks cursor.
6. Use the on-screen buttons to open/close the garage, request microphone/camera permission, start the camera preview and choose an audio file.
7. The laptop is inside the generator's charging trigger zone. Its battery increases while the generator is active.

## What's integrated in this expansion scene
- A new room/map built from Unity primitives, including a garage bay and animated door.
- A simple first-person controller for testing the room.
- Laptop, generator charging zone, wandering cat, PC tower, monitor and phone placeholder models.
- UI buttons connected to the garage, permission requests, camera preview and MP3 picker.
- A hidden one-time collectible behind the desk that awards Credits.
- A separate Credits balance label.

## Limitations that remain
- The room uses placeholder primitive models, not final polished 3D art.
- The phone is a visual prop; a complete custom phone operating system and app ecosystem are not implemented.
- The monitor and computer props are visual placeholders; the original PC operating system remains the existing in-game computer system.
- The external browser button opens the system browser, not an embedded Chromium browser. The original in-game browser still displays bundled Website pages.
- Microphone permission is requested, but there is no voice recorder yet.
- Camera preview requires a supported webcam and permission. On Android, the device's physical camera is used if available.
- Avatars, full new shop catalogue and hidden collectibles are not yet authored as final art/content.
- This environment cannot run Unity Editor, so the generated scene and APK have not been runtime-tested here.
