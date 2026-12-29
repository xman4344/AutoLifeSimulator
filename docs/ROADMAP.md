# Development roadmap

## Phase 1 — Classic Mercedes driving foundation
- [x] Godot 4 project and main scene
- [x] Basic 3D practice road
- [x] Initial VehicleBody3D chassis, steering, acceleration, and braking
- [x] Third-person, first-person, and free-orbit cameras
- [x] Keyboard and basic touch controls
- [x] First procedural W123-inspired sedan body visual
- [ ] Run the project in Godot and fix parse/runtime errors
- [x] Add a first-pass automatic powertrain controller (4 forward ratios, reverse, RPM estimate, shift logic)
- [ ] Tune suspension, grip, steering, braking, and engine response
- [ ] Verify vehicle handling and touch controls on Android hardware
- [ ] Produce and install a verified Android APK

## Phase 2 — Classic Mercedes vehicle systems
- [ ] Accurate proportions and improved exterior/interior assets
- [ ] Engine and gearbox behavior
- [ ] Vehicle lights, indicators, and audio
- [ ] Garage, inspection, repair, and parts replacement
- [ ] Save and load vehicle condition and player progress

## Phase 3 — World and simulation
- [ ] Larger explorable 3D environment and multiple roads
- [ ] Traffic vehicles and safe traffic scenarios
- [ ] Vehicle damage, fuel, service, and maintenance
- [ ] Time and weather systems
- [ ] Missions and challenges

## Phase 4 — Android quality and release
- [ ] Mobile control layout and sensitivity settings
- [ ] Performance profiling on target Android devices
- [ ] Memory, thermal, and battery optimization
- [ ] QA, accessibility, and release packaging

## Engineering rule

A feature is not marked complete merely because its UI or source code exists. It must be run and tested. Android APK availability must be reported separately from desktop project readiness.
