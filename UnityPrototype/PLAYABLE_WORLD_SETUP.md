# First playable driving-world greybox

This milestone adds an Editor-generated Unity scene with a drivable placeholder vehicle, a small city-road greybox, touch controls and three camera modes.

## Create the scene

1. Open this folder's Assets directory inside a Unity 6 URP project.
2. Wait for script compilation to finish.
3. In the Unity menu, choose Tools > AutoLifeSimulator > Create Playable Driving World.
4. Open Assets/Scenes/PlayableWorld.unity and press Play.
5. On a touchscreen, hold the left/right, brake and throttle controls. Tap CAMERA to cycle third-person, first-person and free-orbit views. Gear 1, Gear 2 and Reverse are currently exposed on the HUD.
6. In the Editor, the keyboard test input supports the configured keyboard mappings in VehicleTestKeyboardInput; verify those mappings before relying on them.

The builder creates the scene and enables it in Build Settings. It does not create final vehicle art, a finished city, missions, a garage interface, or a release APK.

## Included in this scene

- Greybox road network, sidewalks, simple buildings, trees, streetlights and garage exterior.
- Placeholder sedan with Rigidbody, four WheelColliders, wheel visuals, drivetrain and prototype assistance components.
- Touch-and-hold throttle, brake, steering and handbrake controls.
- Camera cycling between third-person, first-person and free-orbit views.
- Basic HUD labels.

## Validation gates

This is a scene-generation milestone, not proof that the game is complete or that the vehicle is realistic. Before making an Android build:

- Open the project in the intended Unity 6 editor and resolve all compiler/package errors.
- Check all four wheel contacts, suspension travel, chassis clearance and wheel mesh alignment.
- Verify that pointer-down, pointer-up and pointer-exit release every continuous control.
- Verify all camera modes and that first-person view is not obstructed by the greybox cabin.
- Test acceleration, braking, reverse, neutral and steering at low speed on a clear track.
- Profile frame pacing, memory, heat and loading on a low-end Android phone as well as a stronger device.
- Calibrate the engine, drivetrain, tires and assists against a defined reference before describing handling as realistic.

The engine, differential, tire grip, ABS/TCS, EBD, ESC and hill-hold code remains provisional and is not automotive safety logic. Do not use this prototype as a real-vehicle controller.
