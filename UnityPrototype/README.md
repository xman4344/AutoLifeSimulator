# Unity vehicle prototype

This folder is the isolated Unity migration track for AutoLifeSimulator. The existing Godot project on `main` is intentionally untouched.

## Current components

- `VehicleDrivetrainController.cs`: WheelCollider steering, braking, gear selection, clutch integration, axle torque allocation, and differential settings.
- `VehicleEngineModel.cs`: simplified crankshaft inertia, RPM, torque curve, friction loss, idle assistance, and clutch-slip approximation.
- `DifferentialTorqueModel.cs`: open differential equal split and bounded limited-slip approximation.
- `WheelSurfaceGripController.cs`: configurable dry asphalt, wet asphalt, gravel, dirt, and mud friction multipliers, plus wheel contact/slip telemetry.
- `VehicleStabilityAssist.cs`: prototype ABS and traction-control intervention using WheelCollider slip telemetry and per-axle brake scaling.
- `WheelColliderSetup.cs`: configurable starter wheel radius, suspension, and friction setup.
- `WheelVisualSynchronizer.cs`: visual wheel mesh pose synchronization.
- `MobileVehicleInput.cs`: touch input bridge for throttle, brake, steering, handbrake, clutch, and gear selection.

## Unity scene setup

1. Create or open a Unity 6 project using URP, then copy this folder's `Assets` contents into the project's Assets folder.
2. Create a vehicle root with a Rigidbody, VehicleEngineModel, and VehicleDrivetrainController.
3. Add four WheelColliders and assign all four to the drivetrain controller.
4. Assign the engine component to the drivetrain controller's Engine field.
5. Add WheelSurfaceGripController and assign the same four WheelColliders. Its friction multipliers are illustrative starting values, not measured coefficients.
6. Add VehicleStabilityAssist to the vehicle root. Tune ABS and traction thresholds only after logging WheelHit slip on a controlled track.
7. Add WheelColliderSetup, assign the colliders, and apply its starter setup only after checking the selected vehicle's dimensions and mass.
8. Add WheelVisualSynchronizer and bind each collider to the matching wheel mesh. Check mesh pivots and local axes.
9. Add MobileVehicleInput and connect UI PointerDown/PointerUp events to the corresponding press/release methods. A Button OnClick alone is not suitable for continuous controls.
10. Calibrate mass, center of mass, wheel radius, suspension, torque curve, gear ratios, and friction using measured reference data.

## Gear convention

- `-1`: reverse
- `0`: neutral
- `1..N`: forward gears

## Validation checklist

- Test on a flat track first, then on slopes and different surface profiles.
- Check stable rest, braking, steering, and suspension response.
- Check engine RPM under throttle, clutch disengagement, and gear changes.
- Verify reverse direction and neutral torque isolation.
- Verify open differential equal torque split and limited-slip behavior in forward and reverse.
- Verify surface changes do not cumulatively multiply friction stiffness.
- Record forward/sideways slip and grounded-wheel count during acceleration, braking, and cornering.
- Verify ABS only reduces brake torque while braking and releases after wheel slip falls.
- Verify TCS reduces drive torque under driven-wheel spin and restores torque smoothly as slip recovers.
- Test high-speed camera visibility, world bounds, and audio separately; these are known validation risks from the earlier Godot prototype.
- Validate frame pacing, memory, heat, load time, and handling on low-end and higher-end Android devices before making performance claims.

## Model limitations

This is a code foundation, not a complete Unity project or validated simulator. It has not yet been compiled in the Unity Editor or tested on Android. All default engine, gearbox, suspension, differential, and surface values are placeholders.

The engine is a simplified single-inertia model. The differential is a bounded speed-difference approximation, not a validated clutch-pack LSD, Torsen, locking differential, or torque-vectoring implementation. The surface controller scales WheelCollider friction stiffness and reads WheelHit slip; it does not implement a full Pacejka tire model, tire temperature/wear, load sensitivity, water depth, or deformable terrain. VehicleStabilityAssist is only a simple prototype ABS/TCS: ABS uses a shared scale per axle, not independent hydraulic pressure modulation per wheel; TCS estimates driven-wheel slip from wheel RPM and vehicle speed. Neither system has been calibrated or validated and both may need substantial redesign after tests. Gear synchronizers and shift timing, detailed drivetrain compliance/losses, engine thermal/fuel systems, audio, damage, and telemetry UI remain future work.

Do not describe the vehicle physics as realistic or production-ready until the project compiles, is tested in controlled Unity scenes, and is calibrated against reference measurements.
