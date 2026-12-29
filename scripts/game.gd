extends Node3D
## Builds the practice world and a first procedural classic Mercedes W123 body.

var vehicle: VehicleBody3D
var camera_rig: Node3D
var speed_label: Label
var race_label: Label

func _ready() -> void:
	_build_world()
	_build_vehicle()
	_build_camera()
	_build_hud()
	_build_time_trial()

func _build_world() -> void:
	var environment := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_SKY
	env.sky = Sky.new()
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.65, 0.72, 0.82)
	env.ambient_light_energy = 0.8
	environment.environment = env
	add_child(environment)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-52.0, -28.0, 0.0)
	sun.light_energy = 1.2
	add_child(sun)

	var ground := StaticBody3D.new()
	ground.name = "Ground"
	var ground_mesh := MeshInstance3D.new()
	var plane := BoxMesh.new()
	plane.size = Vector3(220.0, 1.0, 220.0)
	ground_mesh.mesh = plane
	ground_mesh.position.y = -0.55
	var ground_mat := StandardMaterial3D.new()
	ground_mat.albedo_color = Color(0.19, 0.28, 0.20)
	ground_mesh.material_override = ground_mat
	ground.add_child(ground_mesh)
	var ground_collision := CollisionShape3D.new()
	var ground_shape := BoxShape3D.new()
	ground_shape.size = plane.size
	ground_collision.shape = ground_shape
	ground_collision.position.y = -0.55
	ground.add_child(ground_collision)
	add_child(ground)

	_add_box(self, Vector3(0, -0.02, 0), Vector3(12, 0.08, 150), Color(0.12, 0.13, 0.15))
	for z in range(-70, 75, 10):
		_add_box(self, Vector3(0, 0.04, z), Vector3(0.18, 0.04, 4), Color(0.92, 0.88, 0.62))
	for side in [-1, 1]:
		_add_box(self, Vector3(side * 6.2, 0.03, 0), Vector3(0.25, 0.05, 150), Color(0.85, 0.85, 0.82))

func _add_box(parent: Node3D, pos: Vector3, size: Vector3, color: Color) -> void:
	var mesh_instance := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	mesh_instance.mesh = mesh
	mesh_instance.position = pos
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mesh_instance.material_override = mat
	parent.add_child(mesh_instance)

func _add_vehicle_box(parent: Node3D, part_name: String, pos: Vector3, size: Vector3, color: Color, metallic: float = 0.0, roughness: float = 0.42) -> MeshInstance3D:
	var part := MeshInstance3D.new()
	part.name = part_name
	var mesh := BoxMesh.new()
	mesh.size = size
	part.mesh = mesh
	part.position = pos
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.metallic = metallic
	material.roughness = roughness
	part.material_override = material
	parent.add_child(part)
	return part

func _build_vehicle() -> void:
	vehicle = VehicleBody3D.new()
	vehicle.name = "MercedesW123"
	vehicle.mass = 1450.0
	vehicle.position = Vector3(0, 1.0, 0)
	vehicle.linear_damp = 0.08
	vehicle.angular_damp = 0.7
	add_child(vehicle)

	# One continuous collision volume keeps the visual trim from affecting physics.
	var chassis_collision := CollisionShape3D.new()
	chassis_collision.name = "ChassisCollision"
	var chassis_shape := BoxShape3D.new()
	chassis_shape.size = Vector3(1.82, 0.62, 4.55)
	chassis_collision.shape = chassis_shape
	chassis_collision.position = Vector3(0, 0.28, 0)
	vehicle.add_child(chassis_collision)

	# Classic three-box W123 silhouette: long bonnet, upright cabin and boot.
	var paint := Color(0.72, 0.74, 0.72)
	var dark_trim := Color(0.10, 0.12, 0.13)
	var chrome := Color(0.72, 0.75, 0.77)
	var glass := Color(0.055, 0.12, 0.16)
	var rubber := Color(0.025, 0.028, 0.03)

	_add_vehicle_box(vehicle, "LowerBody", Vector3(0, 0.32, 0), Vector3(1.88, 0.48, 4.55), paint, 0.48, 0.3)
	_add_vehicle_box(vehicle, "Bonnet", Vector3(0, 0.59, -1.48), Vector3(1.84, 0.16, 1.42), paint, 0.48, 0.3)
	_add_vehicle_box(vehicle, "Boot", Vector3(0, 0.59, 1.67), Vector3(1.82, 0.16, 1.12), paint, 0.48, 0.3)
	_add_vehicle_box(vehicle, "Roof", Vector3(0, 1.29, 0.12), Vector3(1.57, 0.14, 1.88), paint, 0.42, 0.32)
	_add_vehicle_box(vehicle, "FrontPillarLeft", Vector3(-0.72, 1.00, -0.78), Vector3(0.10, 0.62, 0.12), paint)
	_add_vehicle_box(vehicle, "FrontPillarRight", Vector3(0.72, 1.00, -0.78), Vector3(0.10, 0.62, 0.12), paint)
	_add_vehicle_box(vehicle, "RearPillarLeft", Vector3(-0.72, 1.00, 0.99), Vector3(0.10, 0.62, 0.12), paint)
	_add_vehicle_box(vehicle, "RearPillarRight", Vector3(0.72, 1.00, 0.99), Vector3(0.10, 0.62, 0.12), paint)

	# Side window glazing and the central B-pillars.
	for side in [-1, 1]:
		_add_vehicle_box(vehicle, "FrontSideGlass", Vector3(side * 0.79, 1.12, -0.35), Vector3(0.035, 0.42, 0.72), glass)
		_add_vehicle_box(vehicle, "RearSideGlass", Vector3(side * 0.79, 1.12, 0.57), Vector3(0.035, 0.42, 0.62), glass)
		_add_vehicle_box(vehicle, "B_Pillar", Vector3(side * 0.79, 1.10, 0.12), Vector3(0.07, 0.52, 0.09), dark_trim)
		_add_vehicle_box(vehicle, "ChromeBeltline", Vector3(side * 0.947, 0.53, 0.05), Vector3(0.025, 0.035, 3.65), chrome, 0.8, 0.22)
		_add_vehicle_box(vehicle, "DoorHandleFront", Vector3(side * 0.96, 0.68, -0.48), Vector3(0.035, 0.045, 0.18), chrome, 0.8, 0.2)
		_add_vehicle_box(vehicle, "DoorHandleRear", Vector3(side * 0.96, 0.68, 0.78), Vector3(0.035, 0.045, 0.18), chrome, 0.8, 0.2)
		_add_vehicle_box(vehicle, "SideMirror", Vector3(side * 0.98, 1.02, -0.82), Vector3(0.20, 0.12, 0.16), chrome, 0.75, 0.2)

	# Windscreen and rear glass are angled only approximately in this blockout.
	_add_vehicle_box(vehicle, "Windscreen", Vector3(0, 1.10, -0.83), Vector3(1.38, 0.43, 0.035), glass)
	_add_vehicle_box(vehicle, "RearWindow", Vector3(0, 1.10, 1.08), Vector3(1.38, 0.40, 0.035), glass)

	# Chrome bumpers, grille and the paired rectangular headlamps.
	_add_vehicle_box(vehicle, "FrontBumperChrome", Vector3(0, 0.35, -2.34), Vector3(1.98, 0.16, 0.14), chrome, 0.85, 0.18)
	_add_vehicle_box(vehicle, "RearBumperChrome", Vector3(0, 0.35, 2.34), Vector3(1.98, 0.16, 0.14), chrome, 0.85, 0.18)
	_add_vehicle_box(vehicle, "FrontGrilleFrame", Vector3(0, 0.69, -2.30), Vector3(0.78, 0.42, 0.055), chrome, 0.85, 0.2)
	_add_vehicle_box(vehicle, "GrilleDarkInset", Vector3(0, 0.69, -2.335), Vector3(0.68, 0.33, 0.025), dark_trim)
	for y in range(5):
		_add_vehicle_box(vehicle, "GrilleSlat", Vector3(0, 0.56 + float(y) * 0.065, -2.355), Vector3(0.64, 0.018, 0.018), chrome, 0.8, 0.2)
	for side in [-1, 1]:
		_add_vehicle_box(vehicle, "HeadlampOuter", Vector3(side * 0.67, 0.72, -2.30), Vector3(0.42, 0.34, 0.08), chrome, 0.8, 0.2)
		_add_vehicle_box(vehicle, "HeadlampLens", Vector3(side * 0.67, 0.72, -2.35), Vector3(0.34, 0.26, 0.035), Color(0.88, 0.88, 0.76), 0.15, 0.18)
		_add_vehicle_box(vehicle, "TailLamp", Vector3(side * 0.72, 0.65, 2.31), Vector3(0.30, 0.30, 0.07), Color(0.62, 0.035, 0.025))
		_add_vehicle_box(vehicle, "FrontIndicator", Vector3(side * 0.82, 0.55, -2.30), Vector3(0.16, 0.12, 0.06), Color(0.95, 0.48, 0.08))
		_add_vehicle_box(vehicle, "WheelArchTrimFront", Vector3(side * 0.93, 0.23, -1.35), Vector3(0.035, 0.035, 0.95), chrome, 0.7, 0.25)
		_add_vehicle_box(vehicle, "WheelArchTrimRear", Vector3(side * 0.93, 0.23, 1.35), Vector3(0.035, 0.035, 0.95), chrome, 0.7, 0.25)

	_add_vehicle_box(vehicle, "FrontLicensePlate", Vector3(0, 0.39, -2.42), Vector3(0.42, 0.12, 0.025), Color(0.86, 0.86, 0.80))
	_add_vehicle_box(vehicle, "RearLicensePlate", Vector3(0, 0.39, 2.42), Vector3(0.42, 0.12, 0.025), Color(0.86, 0.86, 0.80))

	_add_wheel(Vector3(-0.98, 0.0, -1.35), true, false)
	_add_wheel(Vector3(0.98, 0.0, -1.35), true, false)
	_add_wheel(Vector3(-0.98, 0.0, 1.35), false, true)
	_add_wheel(Vector3(0.98, 0.0, 1.35), false, true)

func _add_wheel(pos: Vector3, steering: bool, traction: bool) -> void:
	var wheel := VehicleWheel3D.new()
	wheel.position = pos
	wheel.wheel_radius = 0.34
	wheel.wheel_rest_length = 0.20
	wheel.suspension_stiffness = 24.0
	wheel.damping_compression = 0.38
	wheel.damping_relaxation = 0.52
	wheel.use_as_steering = steering
	wheel.use_as_traction = traction
	wheel.wheel_friction_slip = 3.2
	vehicle.add_child(wheel)
	var visual := MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.34
	cylinder.bottom_radius = 0.34
	cylinder.height = 0.22
	visual.mesh = cylinder
	visual.rotation_degrees.z = 90
	var rubber := StandardMaterial3D.new()
	rubber.albedo_color = Color(0.025, 0.028, 0.03)
	visual.material_override = rubber
	wheel.add_child(visual)

func _build_camera() -> void:
	camera_rig = Node3D.new()
	camera_rig.name = "CameraRig"
	camera_rig.set_script(load("res://scripts/camera_rig.gd"))
	camera_rig.set("target", vehicle)
	add_child(camera_rig)

func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.custom_minimum_size = Vector2(210, 86)
	layer.add_child(panel)
	var column := VBoxContainer.new()
	panel.add_child(column)
	speed_label = Label.new()
	speed_label.text = "0 km/h"
	speed_label.add_theme_font_size_override("font_size", 24)
	column.add_child(speed_label)
	race_label = Label.new()
	race_label.text = "TIME TRIAL  •  Gate 1/4"
	race_label.add_theme_font_size_override("font_size", 15)
	column.add_child(race_label)
	var help := Label.new()
	help.text = "WASD / arrows: drive   C: camera   R: reset"
	column.add_child(help)
	var camera_button := Button.new()
	camera_button.text = "Change camera"
	camera_button.pressed.connect(func(): camera_rig.next_mode())
	column.add_child(camera_button)
	var controls := HBoxContainer.new()
	controls.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_RIGHT)
	controls.position = Vector2(-330, -115)
	controls.size = Vector2(310, 90)
	layer.add_child(controls)
	_add_touch_button(controls, "◀", "steer_left")
	_add_touch_button(controls, "▲", "accelerate")
	_add_touch_button(controls, "▼", "brake")
	_add_touch_button(controls, "▶", "steer_right")

func _build_time_trial() -> void:
	var race_manager := Node.new()
	race_manager.name = "TimeTrial"
	race_manager.set_script(load("res://scripts/time_trial.gd"))
	add_child(race_manager)
	var gate_positions: Array[Vector3] = [
		Vector3(0, 0, -15),
		Vector3(0, 0, -32),
		Vector3(0, 0, -49),
		Vector3(0, 0, -66)
	]
	race_manager.call("configure", self, vehicle, gate_positions)
	race_manager.connect("status_changed", Callable(self, "_on_race_status_changed"))

func _on_race_status_changed(message: String) -> void:
	if is_instance_valid(race_label):
		race_label.text = message

func _add_touch_button(parent: HBoxContainer, caption: String, action: String) -> void:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(70, 76)
	button.button_down.connect(func(): Input.action_press(action))
	button.button_up.connect(func(): Input.action_release(action))
	parent.add_child(button)

func _physics_process(_delta: float) -> void:
	if not is_instance_valid(vehicle):
		return
	var throttle := Input.get_action_strength("accelerate")
	var braking := Input.get_action_strength("brake")
	var steering_input := Input.get_action_strength("steer_left") - Input.get_action_strength("steer_right")
	vehicle.engine_force = throttle * 1250.0
	vehicle.brake = braking * 45.0
	vehicle.steering = move_toward(vehicle.steering, steering_input * 0.42, 1.8 * get_physics_process_delta_time())
	if Input.is_action_just_pressed("camera_next"):
		camera_rig.next_mode()
	if Input.is_action_just_pressed("reset_vehicle"):
		vehicle.global_position = Vector3(0, 1.2, 0)
		vehicle.rotation = Vector3.ZERO
		vehicle.linear_velocity = Vector3.ZERO
		vehicle.angular_velocity = Vector3.ZERO
	speed_label.text = "%d km/h" % roundi(vehicle.linear_velocity.length() * 3.6)
