# Player Controller Foundation

## Scope
This branch adds the first on-foot player-controller foundation to the existing Godot 4 prototype.

## Included
- A CharacterBody3D player with capsule collision and a simple placeholder body/head mesh.
- Walk and run movement with gravity and turning.
- A virtual touch joystick for on-foot movement.
- A hold-to-run touch button.
- A procedural starter home, driveway and open-front garage oriented toward the driveway, with the player and starter vehicle positioned at the garage.
- Enter/exit vehicle interaction when the player is within 4.5 metres.
- Camera target switching between the player and the existing vehicle.
- Separate on-foot and driving touch-control groups.
- Keyboard actions for movement, running and interaction.

## Controls
- On foot: virtual joystick or WASD; hold RUN to sprint; press E to enter/exit.
- Driving: existing steering, accelerator and brake touch buttons; existing keyboard driving controls.
- Camera: existing Change camera button or C key.

## Known limitations
- The player mesh is a placeholder, not a finished human character or animation rig.
- No walk/run animations, interaction animation, doors, collision-aware vehicle entry, NPCs, town assets, combat, weapons, save/load, or persistence are included.
- On-foot movement is now camera-relative, so joystick/WASD directions follow the active camera's horizontal orientation.
- Vehicle entry/exit now requires the vehicle to be nearly stationary; exit candidates are ray-checked against world obstacles. This is a basic clearance check, not a full character-capsule sweep or door animation.
- The roadside scene now includes procedural hills, trees, street lamps, a fuel-stop structure, road signs, a starter house, driveway and open-front garage. The garage opening faces the driveway; these are primitive-mesh blockouts, not final art assets.
- The starter vehicle now has a chassis BoxShape3D collision matching its body mesh, and its spawn/reset height was lowered to better align the wheels with the ground.
- Initial wheel setup now explicitly defines suspension travel, maximum suspension force, compression/relaxation damping, friction slip, and roll influence. These are starting calibration values only; suspension travel, traction, rollover, braking and chassis-ground clearance still require Godot physics testing.
- Driving input now reduces steering lock as road speed rises, increases steering return response when the input is released, and gives braking priority over throttle. Brake strength and steering response remain provisional values pending runtime calibration.
- A provisional automatic four-ratio forward gearbox and stopped-only reverse selection were added. Reverse can be toggled with the on-screen D/R button or the V key; shifting is blocked while the vehicle is moving faster than the low-speed threshold. Gear ratios and shift thresholds are placeholders requiring runtime tuning.
- A selectable manual transmission mode was added alongside automatic mode. Manual forward gears can be shifted up/down only while the clutch input is held (space on keyboard or the on-screen CLUTCH button); on-screen G+/G- controls and F/Q keyboard actions shift gears (E remains vehicle interaction). A basic estimated RPM display and progressive clutch torque engagement were added. RPM is a gameplay estimate derived from wheel speed, selected gear ratio and throttle, not a physical engine model. Engine torque is reduced while the clutch is disengaged and ramps in as it is released. Engine stall, a clutch bite point, gear synchronization, clutch wear and true engine/drivetrain dynamics are not implemented.
- No Godot editor/runtime validation, Android device test, or APK export has been performed in this environment. Import and runtime testing are required before treating this feature as working.

## Verification status
Source changes are committed to gpt/player-controller-foundation. This is implementation work, not a claim that the project has been built or tested.
