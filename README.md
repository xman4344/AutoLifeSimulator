# AutoLifeSimulator

An open-source Android-first vehicle driving simulator prototype built with **Godot 4**.

## Current prototype

- A simple 3D practice road and a physics-based drivable car.
- Third-person chase camera, first-person camera, and free orbit camera.
- Keyboard controls for desktop testing.
- On-screen touch controls for Android.
- Speed display and vehicle reset.

## Controls

| Action | Keyboard | Touch |
|---|---|---|
| Accelerate | W / Up | ▲ |
| Brake | S / Down | ▼ |
| Steer left | A / Left | ◀ |
| Steer right | D / Right | ▶ |
| Change camera | C | Change camera button |
| Reset vehicle | R | — |
| Free camera orbit | Drag mouse in free mode | — |

Camera modes cycle in this order: **third-person → first-person → free orbit**.

## Run

1. Install Godot 4.x (stable).
2. Clone or download this repository.
3. Import the folder containing `project.godot`.
4. Run the main scene.

The project uses Godot's built-in VehicleBody3D physics. Vehicle handling values are initial prototype settings and need tuning against real device tests.

## Android export

Install the matching Godot export templates and Android build prerequisites, configure an Android export preset, then export an APK. No APK is claimed to exist in this repository yet.

## Project status

This is the first playable foundation, not a finished simulator. It does not yet include traffic, missions, vehicle customization, damage, garages, saved progress, or production-ready mobile performance tuning. See [ROADMAP.md](docs/ROADMAP.md).

## License

MIT. See [LICENSE](LICENSE).
