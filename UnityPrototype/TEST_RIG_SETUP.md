# Vehicle physics test rig setup

This guide describes a deliberately simple test sedan in the Unity Editor. It is a repeatable engineering test fixture, not a finished game vehicle or a calibrated real-car model.

## 1. Generate the starter scene (recommended)

1. Create a Unity 6 URP project and copy the contents of `UnityPrototype/Assets` into its `Assets` folder.
2. Wait for Unity to compile scripts. Then run `Tools > AutoLifeSimulator > Create Vehicle Physics Test Scene`.
3. The tool creates `Assets/Scenes/VehiclePhysicsTest.unity` with a placeholder vehicle, four connected WheelColliders, wheel visuals, drivetrain and assist components, telemetry logger, flat ground, a ramp, lighting, and a camera.
4. Inspect wheel contact and chassis clearance before Play. The builder does not create touch UI controls; follow section 4 if you want on-screen controls.
5. If you prefer manual construction, use the steps below.

## 2. Manual scene construction

1. Create a scene named `VehiclePhysicsTest`.
3. Add a Plane named `TestTrack_Flat`, scale it to approximately 20 x 1 x 20, and keep its collider enabled.
4. Add a second wide plane or ramp for hill-hold tests. Keep it separate from the flat-track test area so runs are repeatable.
5. Add clear run-off space. Do not test braking or ESC near walls, people, or valuable objects.
6. Set the scene gravity to the normal Unity default and record any changes.

## 2. Create a placeholder test vehicle

Use a new empty GameObject named `TestVehicle` as the vehicle root. Keep its local forward direction along +Z and left/right along -X/+X.

Suggested starting geometry (all values are placeholders to make the first scene buildable):

| Item | Initial value |
|---|---:|
| Rigidbody mass | 1,400 kg |
| Root position | (0, 0.8, 0) |
| Chassis box size | (1.8, 0.55, 4.2) m |
| Wheelbase | 2.6 m |
| Track width | 1.56 m |
| Wheel radius | 0.34 m |
| Suspension distance | 0.18 m |
| Center of mass offset | (0, -0.35, 0.05) m |

Create a child chassis mesh and a BoxCollider. Keep the chassis collider clear of the wheel collider travel. The visual body can be a simple cube for the first physics pass; no detailed car model is required.

Create four child GameObjects with WheelCollider components at these local positions:

- FrontLeft: (-0.78, -0.35, +1.30)
- FrontRight: (+0.78, -0.35, +1.30)
- RearLeft: (-0.78, -0.35, -1.30)
- RearRight: (+0.78, -0.35, -1.30)

Set each WheelCollider radius to 0.34 m. Add simple cylinder wheel meshes as children or siblings and bind them through WheelVisualSynchronizer. Check wheel mesh axes and pivots visually; do not assume the primitive cylinder orientation matches the vehicle wheel orientation.

## 3. Add and connect components

On the `TestVehicle` root add:

- Rigidbody
- VehicleEngineModel
- VehicleDrivetrainController
- WheelSurfaceGripController
- VehicleStabilityAssist
- VehicleAdvancedAssist
- VehicleTestTelemetryLogger
- WheelColliderSetup
- WheelVisualSynchronizer
- MobileVehicleInput

In VehicleDrivetrainController assign all four WheelColliders and the VehicleEngineModel. Start with rear-wheel drive only. Set the nominal front brake bias to 0.62. Keep differential lock at 0 for the first open-differential baseline.

Assign the same four colliders to WheelSurfaceGripController and WheelColliderSetup. Apply WheelColliderSetup once after checking the values. Bind each collider to its corresponding visual wheel mesh in WheelVisualSynchronizer. Assign the root VehicleDrivetrainController to MobileVehicleInput.

## 4. Connect touch controls

Create a Canvas with separate throttle, brake, left, right, handbrake and clutch controls. Add EventTrigger components to the controls and connect PointerDown and PointerUp to the matching MobileVehicleInput methods. For gear selection, use Button OnClick to call SelectFirstGear, SelectSecondGear, SelectThirdGear, SelectFourthGear, SelectFifthGear, SelectReverse, and SelectNeutral as appropriate.

A press-and-hold control must call its Down method on PointerDown and its Up method on PointerUp. Do not use OnClick alone for throttle, brake, steering, handbrake, or clutch.

## 5. Test order

1. Disable VehicleStabilityAssist and VehicleAdvancedAssist. Verify the vehicle remains settled, all four wheels contact the track, and the chassis does not intersect the ground.
2. Test neutral, first gear, each available forward gear, reverse, clutch disengagement, and low-throttle launch.
3. Enable TCS only. Perform repeatable low-speed launches on dry asphalt, then compare wheel spin and drive-scale telemetry.
4. Enable ABS only. Brake in a straight line from the same starting speed on repeated runs. Compare wheel slip and stopping distance.
5. Enable EBD. Repeat the same braking runs and inspect rear brake torque and rear slip.
6. Enable ESC last. Start with a low maximum ESC brake torque and a wide, low-speed turn. Compare ESC enabled/disabled runs and inspect yaw error and which wheel receives brake torque. Stop if intervention increases instability.
7. Test hill hold separately on the mild ramp. Stop with the service brake, release the pedal, verify the hold, then apply throttle and verify release.
8. Repeat each test at least three times with the same starting conditions. Change one parameter at a time.

## 6. Collect logs

VehicleTestTelemetryLogger starts automatically when Play begins if Start On Play is enabled. The CSV is written to `Application.persistentDataPath`. The exact path is printed in the Unity Console. Copy the CSV out of the Editor or device and compare runs using the same conditions.

The logger records vehicle speed, engine RPM and torque, gear, driver inputs, ABS/TCS values, slip, EBD rear scale, yaw error, hill-hold state, wheel RPM, per-wheel brake torque, and grounded-wheel count.

## 7. Important limits

- The dimensions and physics values above are generic placeholders, not specifications for a real vehicle.
- The engine, clutch, differential, tire grip, ABS, TCS, EBD, ESC and hill-hold logic are simplified prototypes.
- ESC wheel selection and intervention strength are not validated. Do not treat this code as real vehicle safety logic.
- This folder does not currently include a complete Unity project, serialized scene, prefab, Android build configuration, or verified APK.
- A successful code review or CSV log does not prove physical accuracy. First compile in Unity, fix all compiler errors, then perform controlled tests and calibrate against reference data.
