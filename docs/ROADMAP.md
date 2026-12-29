# Development roadmap

## Phase 1 — Playable foundation
- [x] Godot 4 project and main scene
- [x] Basic 3D practice road
- [x] Physics vehicle with steering, acceleration, and braking
- [x] Third-person, first-person, and free-orbit cameras
- [x] Keyboard and basic touch controls
- [ ] Tune suspension, grip, steering, and camera behavior on Android hardware
- [ ] Add a proper Android export preset and verify an installable APK

## Phase 2 — Driving experience
- [ ] Vehicle selection and garage
- [ ] Multiple test environments
- [ ] Gearbox and configurable vehicle parameters
- [ ] Improved mobile control layout and sensitivity settings
- [ ] Save and load player settings

## Phase 3 — Simulation systems
- [ ] Traffic vehicles and pedestrian-safe test scenarios
- [ ] Vehicle damage and repair
  - [x] Initial service/parts gameplay logic added on `gpt/vehicle-service-foundation` (not yet integrated or runtime-tested)
  - [ ] Connect diagnosis, repair, parts ordering, delivery, and installation to the in-game UI and vehicle state
  - [ ] Add persistence and verify repair outcomes in Godot
- [ ] Fuel, service, and maintenance systems
- [ ] Time and weather systems

## Phase 4 — Content and release
- [ ] Missions, challenges, and progression
- [ ] Audio, effects, and optimized assets
- [ ] Performance profiling on target Android devices
- [ ] QA, accessibility, and release packaging

## Engineering rule

A feature is not marked complete merely because its UI exists. It must be implemented, run, and tested. Android APK availability must be reported separately from desktop project readiness.
