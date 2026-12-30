# Unity vehicle prototype

This folder is the isolated Unity migration track for AutoLifeSimulator. The existing Godot project on `main` is intentionally untouched.

## Current contents

- `Assets/Scripts/Vehicle/VehicleDrivetrainController.cs`: WheelCollider vehicle controller with steering, service brake, handbrake, gear selection, clutch input, and axle torque allocation.\n- `Assets/Scripts/Vehicle/VehicleEngineModel.cs`: simplified crankshaft inertia, RPM, torque curve, friction, idle assistance, and clutch-slip approximation.\n- `Assets/Scripts/Vehicle/DifferentialTorqueModel.cs`: equal torque split for open differentials and bounded speed-difference coupling for a limited-slip approximation.

## Unity editor setup

1. Create or open a Unity 6 project using the Universal Render Pipeline (URP).
2. Copy the `Assets` folder from this directory into the Unity project's Assets folder.
3. Create a vehicle root GameObject and add a Rigidbody.
4. Add four WheelCollider components and assign them to the controller's four wheel fields.
5. Configure wheel radius, suspension distance, spring/damper, friction curves, Rigidbody mass, and center of mass using measured vehicle data.
6. Connect an input component to `SetDriverInput`; call `SelectGear` and `SetClutch` from the transmission/input layer.
7. Add wheel visual meshes and synchronize their transforms using WheelCollider.GetWorldPose in a separate visual component.

## Important limitations

This is an initial code foundation, not a validated vehicle simulation and not yet a complete Unity project. It has not been compiled in the Unity Editor or tested on Android in this repository. The engine torque curve and gear ratios are placeholders for prototype tuning, not measured specifications. Gear synchronizers and shift timing, a full physical differential, tire load sensitivity, calibrated drivetrain losses, audio, damage, and telemetry UI remain to be implemented and tested.

## Acceptance checks

- Vehicle remains stable at rest and under braking.
- Steering changes direction without uncontrolled oscillation.
- RPM responds to throttle and clutch engagement.\n- Open differential mode supplies equal torque to both wheels on an axle.\n- Limited-slip approximation applies bounded coupling torque when left/right wheel speeds differ; verify behavior in forward and reverse.
- Gear ratio changes wheel torque and coupled RPM in the expected direction.
- Reverse drives backward.
- No claim of realism is made until handling is calibrated against reference data and tested on target Android devices.

## Additional vehicle components

- `WheelVisualSynchronizer.cs`: updates wheel mesh transforms from WheelCollider poses.
- `WheelColliderSetup.cs`: applies a configurable starter radius, suspension spring/damper, and friction stiffness to assigned wheel colliders.
- `MobileVehicleInput.cs`: touch-input bridge with press/release methods for throttle, brake, steering, and handbrake, plus explicit gear selection methods.

## Scene wiring for the next prototype pass

1. Add `WheelColliderSetup` to the vehicle root, assign the four WheelColliders, then use its component context menu to apply starter values.
2. Add `WheelVisualSynchronizer` and bind each WheelCollider to its matching wheel mesh. Wheel mesh pivots and local axes must be checked in the actual model.
3. Add `MobileVehicleInput`, assign the drivetrain controller, and connect each mobile UI control's PointerDown and PointerUp events to the matching Down/Up method. A standard Button OnClick is not sufficient for continuous throttle/steering.
4. Set the Rigidbody mass and center-of-mass offset from the selected vehicle's measured/reference data. The controller's initial center-of-mass value is only a placeholder.
5. Test on a flat test track before adding road slopes, bumps, or traffic.

The input bridge does not create UI controls, and the wheel setup component does not infer correct suspension or tire data. Those remain scene/model configuration and validation tasks.

## Engine and manual gearbox foundation

- `VehicleEngineModel.cs` adds a crankshaft rotational-inertia state, RPM, a configurable torque curve, friction losses, idle assistance, and a bounded clutch-slip torque calculation.
- `VehicleDrivetrainController.cs` now consumes clutch torque from the engine model and applies the selected gear ratio and final-drive ratio to the driven wheels.
- Gear convention is now explicit: `-1 = reverse`, `0 = neutral`, and `1..N = forward gears`.
- `MobileVehicleInput.cs` exposes clutch press/release and neutral/reverse controls.

### Required scene wiring

1. Add `VehicleEngineModel` to the same root GameObject as the Rigidbody and drivetrain controller, then assign it to the controller's Engine field.
2. Configure engine idle RPM, redline, inertia, friction, clutch capacity, and torque curve from a selected reference vehicle.
3. Connect the clutch UI control using PointerDown -> `ClutchDown` and PointerUp -> `ClutchUp`.
4. Connect reverse and neutral buttons to their matching methods. The mobile input script releases the clutch by default; holding the clutch button disengages it.
5. Verify direction, clutch slip, stall/idle behavior, RPM response, and gear changes in a controlled test scene.

### Model limitations

The engine is a simplified single-inertia model. It does not yet simulate individual cylinders, combustion cycles, starter motor, fuel/air control, engine temperature, gear synchronizers, shift time, differential torque bias, tire load sensitivity, or drivetrain compliance. The clutch model is a bounded slip-torque approximation and requires calibration. Do not treat its current defaults as vehicle specifications or validated realism.

### Differential foundation

The drivetrain now allocates axle torque through `DifferentialTorqueModel`. Set each axle's differential lock to 0 for the open-differential baseline. Increasing lock enables a bounded coupling torque based on left/right WheelCollider RPM difference. The maximum transfer is constrained by `maximumTorqueBiasFraction`.

This is deliberately an approximation: WheelCollider does not expose a direct tire-grip or contact-patch traction value, so this code cannot yet model a physically validated clutch-pack LSD, Torsen unit, locking differential, or torque-vectoring system. Its response must be checked in a Unity test scene, especially under reverse and one-wheel-low-grip conditions.
