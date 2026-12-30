# AutoLifeSimulator — Unity foundation

## Engine decision

The new production direction is **Unity 6.7 LTS** with the **Universal Render Pipeline (URP)**. This branch is a parallel Unity foundation. The existing Godot project on `main` is preserved as a historical prototype and fallback; it is not deleted or overwritten.

Unity 6.7 LTS is the current LTS target selected on 2026-12-30. Pin the exact Editor patch and package versions in the Unity project once the first Unity Editor validation run is available. Do not silently upgrade the project version or packages.

## Product definition

AutoLifeSimulator is a vehicle ownership and life simulator, not only a driving or racing game. Its core loops are:

1. Explore a persistent 3D world.
2. Find, inspect, bid on, buy, or decline vehicles at in-person auctions.
3. Own and maintain vehicles; diagnose faults before choosing repair or replacement.
4. Order compatible parts, receive deliveries, and install them only when tools and conditions permit.
5. Work, earn money, complete missions, and build persistent relationships with important NPCs.
6. Save and resume the player's world and progression.

## Architecture boundaries

- **Domain**: vehicle specifications, condition, ownership, economy, NPC relationships, missions, and save data. Must not depend on UnityEngine.
- **Simulation**: powertrain, drivetrain, tire forces, suspension, damage, wear, fuel, and service rules. Keep deterministic inputs/outputs where practical so systems can be tested independently.
- **Unity presentation**: scenes, URP rendering, cameras, input, animation, audio, UI, and asset streaming.
- **World**: roads, traffic, pedestrians, buildings, interiors, time, and weather.
- **Persistence**: versioned save schema and migration. Save data must not depend on Unity scene object references.

## Rendering and device tiers

Use URP as the baseline. Create Low, Medium, and High quality profiles, but do not equate a quality preset with a guaranteed frame rate. Profile GPU time, CPU time, memory, thermal behavior, loading, and frame pacing on physical Android devices.

The Redmi 9 is an early low-end validation device, not yet the formal minimum device specification. Do not promise a performance target until measured.

## First vertical slice (acceptance gates)

Build a small, measurable slice before attempting a large city:

- One controllable vehicle with a chase camera and cockpit camera.
- A bounded road/urban test environment with stable visibility at speed.
- A configurable powertrain model (engine torque curve, clutch, gearbox, final drive, differential, and wheel radius).
- RPM-dependent engine audio with idle, load, and gear-change behavior.
- A garage scene that displays the vehicle and its parts.
- Low/Medium/High quality settings.
- Android build and on-device profiling.

A gate is complete only when its source, build result, and runtime test evidence are recorded. A successful project export alone does not prove correct gameplay.

## Migration rules

- Do not merge this branch into `main` without explicit approval.
- Do not delete the Godot prototype or its history.
- Reuse transferable product rules and data, not Godot scene files or GDScript as if they were Unity assets.
- Every implemented feature must be distinguished from planned, partial, and unverified work.
- No APK or performance claim without an actual build and device test.

## Known toolchain requirement

Unity Android builds require Android Build Support, Android SDK, Android NDK, and OpenJDK. Use the versions supported by the selected Unity Editor and record them in the build documentation.
