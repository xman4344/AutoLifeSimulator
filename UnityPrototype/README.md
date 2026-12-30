# Unity vehicle prototype

This folder is the isolated Unity migration track for AutoLifeSimulator. The existing Godot project on `main` is intentionally untouched.

## Current components

### First playable-world systems (new prototype foundation)

- `Progression/SaveGameService.cs`: versioned local JSON save in PlayerPrefs, wallet, owned vehicles, mission completion, and player pose.
- `Garage/VehicleCondition.cs`: condition wear, fuel consumption/refuelling, and paid repair.
- `Garage/GarageManager.cs`: prefab catalog, vehicle purchase/ownership checks, selection, and active-vehicle repair.
- `Progression/MissionManager.cs`: configured one-shot missions, trigger-based completion, and rewards.
- `Traffic/TrafficWaypointAgent.cs`: low-density waypoint traffic with a simple forward obstacle stop.
- `World/WorldChunkStreamer.cs`: deterministic grid chunk loading/unloading with a per-frame spawn budget.

These are code foundations, not a finished city, garage UI, mission campaign, traffic simulation, or tested save system. They require scene objects, prefab references, colliders, tags, and tuning in the Unity Editor. The save service must be placed once in the bootstrap scene; configure mission definitions and triggers; assign garage vehicle prefabs and chunk prefabs in the Inspector. Keep the traffic obstacle mask limited to the vehicle/obstacle layers so an agent does not raycast against its own collider.

- `VehicleDrivetrainController.cs`: WheelCollider steering, braking, gear selection, clutch integration, axle torque allocation, and differential settings.
- `VehicleEngineModel.cs`: simplified crankshaft inertia, RPM, torque curve, friction loss, idle assistance, and clutch-slip approximation.
- `DifferentialTorqueModel.cs`: open differential equal split and bounded limited-slip approximation.
- `WheelSurfaceGripController.cs`: configurable dry asphalt, wet asphalt, gravel, dirt, and mud friction multipliers, plus wheel contact/slip telemetry.
- `VehicleStabilityAssist.cs`: prototype ABS and traction-control intervention using WheelCollider slip telemetry and per-axle brake scaling.
- `VehicleAdvancedAssist.cs`: first-pass EBD, ESC selective-wheel braking hooks, and timed hill-start brake hold.
- `VehicleTestTelemetryLogger.cs`: fixed-interval CSV logging of vehicle state, wheel speeds/brake torque, slip, assist outputs, and grounded-wheel count.
- `WheelColliderSetup.cs`: configurable starter wheel radius, suspension, and friction setup.
- `WheelVisualSynchronizer.cs`: visual wheel mesh pose synchronization.
- `MobileVehicleInput.cs`: touch input bridge for throttle, brake, steering, handbrake, clutch, and gear selection.
- `VehicleTestKeyboardInput.cs`: desktop keyboard input for the generated test rig; not used as the mobile control system.

## Unity scene setup

1. Create or open a Unity 6 project using URP, then copy this folder's `Assets` contents into the project's Assets folder.
2. In the Unity Editor, run `Tools > AutoLifeSimulator > Create Vehicle Physics Test Scene`. The editor utility generates `Assets/Scenes/VehiclePhysicsTest.unity`, a placeholder sedan, four assigned WheelColliders, wheel visuals, drivetrain/assist components, a flat track, a ramp, lighting, and a camera.
3. Open the generated scene and inspect the wheel contact, collider placement, chassis clearance, and ramp orientation before entering Play mode. The generated geometry and values are provisional; the tool does not create mobile UI controls. For Editor testing, use W/Up to accelerate, S/Down to brake, A/D or arrow keys to steer, Space for handbrake, Left Shift to disengage the clutch, R for reverse, N for neutral, and 1–5 for forward gears.
### Manual scene assembly

1. Create a vehicle root with a Rigidbody, VehicleEngineModel, and VehicleDrivetrainController.
2. Add four WheelColliders and assign all four to the drivetrain controller.
3. Assign the engine component to the drivetrain controller's Engine field.
4. Add WheelSurfaceGripController and assign the same four WheelColliders. Its friction multipliers are illustrative starting values, not measured coefficients.
5. Add VehicleStabilityAssist to the vehicle root. Tune ABS and traction thresholds only after logging WheelHit slip on a controlled track.
6. Add VehicleAdvancedAssist for prototype EBD, ESC and hill-start hold. Confirm that its per-wheel ESC braking does not destabilize the vehicle before enabling it in a playable build.
7. Add VehicleTestTelemetryLogger to the vehicle root. Keep `Start On Play` enabled for test runs; its CSV is written under `Application.persistentDataPath`.
8. Add WheelColliderSetup, assign the colliders, and apply its starter setup only after checking the selected vehicle's dimensions and mass.
9. Add WheelVisualSynchronizer and bind each collider to the matching wheel mesh. Check mesh pivots and local axes.
10. Add MobileVehicleInput and connect UI PointerDown/PointerUp events to the corresponding press/release methods. A Button OnClick alone is not suitable for continuous controls.
11. Calibrate mass, center of mass, wheel radius, suspension, torque curve, gear ratios, and friction using measured reference data.

## Test rig assembly

See [TEST_RIG_SETUP.md](TEST_RIG_SETUP.md) for a repeatable placeholder sedan scene, WheelCollider placement, component wiring, touch-control setup, and test order.

## Controlled test sequence

1. Begin with a flat, long, level track and all assists disabled. Confirm wheel grounding, stable idle, neutral behavior, forward/reverse direction, and basic steering.
2. Test engine and drivetrain at low throttle: clutch disengaged/engaged, each forward gear, reverse, and neutral. Do not tune torque or ratios from feel alone; compare logged RPM and speed with a chosen reference vehicle.
3. Test braking in a straight line on dry asphalt. Repeat with ABS disabled/enabled and compare wheel slip and stopping behavior. Do not test emergency braking near obstacles or people.
4. Repeat acceleration and braking on wet asphalt, gravel, dirt, and mud. Change only one surface profile at a time.
5. Test EBD on a straight track at repeatable starting speeds and brake inputs. Inspect rear slip and rear brake torque; stop if the rear axle becomes unstable.
6. Test ESC only in a wide, low-speed test area with generous run-off. Start with a low maximum ESC brake torque and log yaw error plus the selected wheel's brake torque. Compare with ESC disabled. The current wheel-selection heuristic is provisional and must not be assumed correct.
7. Test hill hold on a mild ramp: stop with the brake applied, release the pedal, observe hold duration, then apply throttle and verify release. Repeat in both forward and reverse if the game design requires it.
8. Export the CSV from the device's app-specific persistent-data folder and compare repeated runs under the same conditions.

The telemetry logger records speed, engine RPM/torque, gear, driver inputs, ABS/TCS scales and slip, EBD rear scale, yaw-rate error, hill-hold state, wheel RPM, wheel brake torque, and grounded-wheel count. The controller applies a nominal front/rear brake bias before EBD; keep the controller's nominal front bias and EBD calculation linked through the exposed setting. It does not automatically score a test or prove correctness.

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
- Verify EBD shifts brake contribution away from the rear axle under stronger deceleration without causing premature rear lock.
- Verify ESC adds selective wheel braking in controlled understeer/oversteer tests; validate the intervention direction and thresholds before use.
- Verify hill-start hold only engages on a slope at near-zero speed, then releases smoothly on throttle or after its timeout.
- Test high-speed camera visibility, world bounds, and audio separately; these are known validation risks from the earlier Godot prototype.
- Validate frame pacing, memory, heat, load time, and handling on low-end and higher-end Android devices before making performance claims.

## Model limitations

This is a code foundation, not a complete Unity project or validated simulator. The new garage, save, mission, traffic, and chunk-streaming scripts have been committed to the Unity branch but have not yet been compiled in the Unity Editor or tested on Android. All default engine, gearbox, suspension, differential, and surface values are placeholders.

The engine is a simplified single-inertia model. The differential is a bounded speed-difference approximation, not a validated clutch-pack LSD, Torsen, locking differential, or torque-vectoring implementation. The surface controller scales WheelCollider friction stiffness and reads WheelHit slip; it does not implement a full Pacejka tire model, tire temperature/wear, load sensitivity, water depth, or deformable terrain. VehicleStabilityAssist is only a simple prototype ABS/TCS: ABS uses a shared scale per axle, not independent hydraulic pressure modulation per wheel; TCS estimates driven-wheel slip from wheel RPM and vehicle speed. VehicleAdvancedAssist is also an unvalidated heuristic: EBD estimates load transfer from longitudinal speed change, ESC uses a simple bicycle-model yaw target and selective wheel-brake heuristic with independent per-wheel brake requests, and hill-start hold uses slope projection plus a timed brake hold. These are not automotive-grade control algorithms, and intervention direction, thresholds, brake authority, and interaction with ABS/TCS must be verified in controlled tests. None of these systems has been calibrated or validated and all may need substantial redesign after tests. Gear synchronizers and shift timing, detailed drivetrain compliance/losses, engine thermal/fuel systems, audio, damage, and telemetry UI remain future work.

Do not describe the vehicle physics as realistic or production-ready until the project compiles, is tested in controlled Unity scenes, and is calibrated against reference measurements.
