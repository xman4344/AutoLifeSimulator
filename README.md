# AutoLifeSimulator

An open-source Android-first vehicle driving simulator prototype built with **Godot 4**.

## Current prototype

- A procedural low-poly classic Mercedes-Benz W123-inspired sedan visual.
- Godot VehicleBody3D chassis with front steering and rear-wheel traction.
- Prototype automatic 4-speed forward gearbox, reverse selection, RPM estimate, and gear/speed HUD.
- Third-person chase camera, first-person camera, and free orbit camera.
- Keyboard controls for desktop testing.
- On-screen touch controls for Android.
- Speed display, vehicle reset, and a four-checkpoint time trial.

The W123 model is an original procedural approximation for the prototype, not an official Mercedes-Benz CAD model or licensed asset.

## Controls

| Action | Keyboard | Touch |
|---|---|---|
| Accelerate | W / Up | ▲ |
| Brake | S / Down | ▼ |
| Steer left | A / Left | ◀ |
| Steer right | D / Right | ▶ |
| Change camera | C | Change camera button |
| Reset vehicle | R | — |

Camera modes cycle in this order: **third-person → first-person → free orbit**.

## Run

1. Install Godot 4.x (stable).
2. Clone or download this repository.
3. Import the folder containing `project.godot`.
4. Run the main scene.

The vehicle currently uses Godot's built-in VehicleBody3D physics. Handling values are prototype settings and still require runtime tuning.

## Android export

Install the matching Godot export templates and Android build prerequisites, configure an Android export preset, then export an APK. APK availability must be confirmed from a successful build artifact; source code alone is not proof of an installable build.

## Project status

This is an early playable foundation, not a finished simulator. Traffic, missions, vehicle customization, damage, garages, saved progress, and production-ready mobile performance tuning remain unfinished. See [ROADMAP.md](docs/ROADMAP.md).

## License

MIT. See [LICENSE](LICENSE).
