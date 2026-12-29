# Development roadmap

## Phase 1 — Playable foundation
- [x] Godot 4 project and main scene
- [x] Basic 3D practice road
- [x] Physics vehicle with steering, acceleration, and braking
- [x] Third-person, first-person, and free-orbit cameras
- [x] Keyboard and basic touch controls
- [x] Source-level procedural roadside scenery, starter house, driveway, and open garage (runtime validation pending)
- [ ] Tune suspension, grip, steering, and camera behavior on Android hardware
- [ ] Add a proper Android export preset and verify an installable APK

## Phase 2 — Driving experience
- [ ] Vehicle selection and garage
- [ ] Multiple test environments
- [ ] Gearbox and configurable vehicle parameters
- [x] Source-level engine start/stop controls (HUD button + I key), safe start checks, RPM off/on state, and empty-fuel stall
- [ ] Validate engine controls, fuel depletion, and save/resume behavior in Godot and on Android
- [ ] Improved mobile control layout and sensitivity settings
- [ ] Save and load player settings

## Phase 3 — Simulation systems
- [ ] Traffic vehicles and pedestrian-safe test scenarios
- [ ] Vehicle damage and repair
  - [x] Initial service/parts gameplay logic added on `gpt/vehicle-service-foundation`
  - [x] Connect diagnosis panel to the driving HUD
  - [x] Apply engine and steering component condition to vehicle acceleration and steering response
  - [ ] Add interactive repair, parts ordering, courier delivery, and installation screens
  - [x] Add source-level collision-triggered damage to body, radiator, engine, wheel, suspension, and steering; component condition uses existing save data
  - [x] Apply wheel-condition changes to tire grip and suspension-condition changes to suspension stiffness/force
  - [x] Add source-level radiator-condition cooling, engine temperature display/persistence, power reduction, and overheat shutdown
  - [ ] Add visible body deformation using production vehicle meshes
  - [ ] Tune impact thresholds, damage amounts, and handling effects after Godot runtime testing
  - [ ] Verify all service flows in Godot and on Android
  - [x] Add source-level persistence for player money, vehicle/player positions, fuel, component condition, and owned tools
  - [ ] Verify save/load, app pause/resume, and repair outcomes in Godot and on Android
- [x] Initial fuel level, throttle/speed-based consumption, low-fuel warning, and empty-tank engine cutoff added at source level
- [x] Roadside fuel-stop blockout with stopped/nearby refuelling and payment from player funds
- [x] Persist fuel level through versioned ConfigFile save data, manual save, 15-second autosave, and application-pause/close notifications (source-level)
- [ ] Verify save/load and tune consumption/refuelling after Godot runtime and Android testing
- [ ] Fuel, service, and maintenance systems
- [ ] Time and weather systems

## Phase 4 — Content and release
- [ ] Missions, challenges, and progression
- [ ] Audio, effects, and optimized assets
- [ ] Performance profiling on target Android devices
- [ ] QA, accessibility, and release packaging

## Engineering rule

A feature is not marked complete merely because its UI exists. It must be implemented, run, and tested. Android APK availability must be reported separately from desktop project readiness.
