extends Node3D
## Camera modes: 0 = third person, 1 = first person, 2 = free orbit.

@export var target: VehicleBody3D
var camera: Camera3D
var mode := 0
var orbit_yaw := 0.0
var orbit_pitch := -0.18
var orbit_distance := 8.0
var dragging := false

func _ready() -> void:
	camera = Camera3D.new()
	camera.current = true
	camera.fov = 72.0
	add_child(camera)

func next_mode() -> void:
	mode = (mode + 1) % 3

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		dragging = event.pressed
	if event is InputEventMouseMotion and dragging and mode == 2:
		_apply_orbit_drag(event.relative)
	if event is InputEventScreenDrag and mode == 2:
		_apply_orbit_drag(event.relative)
	if event is InputEventMagnifyGesture and mode == 2:
		orbit_distance = clampf(orbit_distance / event.factor, 3.0, 22.0)
	if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_WHEEL_UP:
		orbit_distance = maxf(3.0, orbit_distance - 0.7)
	if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_WHEEL_DOWN:
		orbit_distance = minf(18.0, orbit_distance + 0.7)

func _apply_orbit_drag(relative: Vector2) -> void:
	orbit_yaw -= relative.x * 0.005
	orbit_pitch = clampf(orbit_pitch - relative.y * 0.004, -1.1, 0.35)

func _process(delta: float) -> void:
	if not is_instance_valid(target) or camera == null:
		return
	var desired: Vector3
	var look_at_point: Vector3
	if mode == 1:
		desired = target.global_position + target.global_transform.basis * Vector3(0, 1.05, -0.35)
		look_at_point = desired + -target.global_transform.basis.z * 12.0
	elif mode == 2:
		var focus := target.global_position + Vector3.UP * 0.8
		var offset := Vector3(sin(orbit_yaw) * cos(orbit_pitch), -sin(orbit_pitch), cos(orbit_yaw) * cos(orbit_pitch)) * orbit_distance
		desired = focus + offset
		look_at_point = focus
	else:
		var backward := target.global_transform.basis.z
		desired = target.global_position + Vector3.UP * 3.0 + backward * 7.0
		look_at_point = target.global_position + Vector3.UP * 0.8
	global_position = global_position.lerp(desired, minf(1.0, delta * 7.0))
	look_at_point.y = maxf(look_at_point.y, -5.0)
	look_at(look_at_point, Vector3.UP)
