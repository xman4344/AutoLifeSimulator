extends Node3D
## Builds a small test track and a drivable classic sedan at runtime.

var vehicle: VehicleBody3D
var camera_rig: Node3D
var speed_label: Label
var race_label: Label
var powertrain: Node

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

func _build_vehicle() -> void:
	vehicle = VehicleBody3D.new()
	vehicle.name = "PlayerVehicle_W123"
	vehicle.mass = 1500.0
	vehicle.position = Vector3(0, 1.0, 0)
	vehicle.linear_damp = 0.08
	vehicle.angular_damp = 0.7
	add_child(vehicle)

	powertrain = Node.new()
	powertrain.name = "W123AutomaticPowertrain"
	powertrain.set_script(load("res://scripts/w123_powertrain.gd"))
	vehicle.add_child(powertrain)

	var classic_body := Node3D.new()
	classic_body.name = "ClassicMercedesW123Visual"
	classic_body.set_script(load("res://scripts/classic_mercedes_w123.gd"))
	vehicle.add_child(classic_body)

	_add_wheel(Vector3(-0.98, 0.0, -1.35), true, false)
	_add_wheel(Vector3(0.98, 0.0, -1.35), true, false)
	_add_wheel(Vector3(-0.98, 0.0, 1.35), false, true)
	_add_wheel(Vector3(0.98, 0.0, 1.35), false, true)

func _add_wheel(pos: Vector3, steering: bool, traction: bool) -> void:
	var wheel := VehicleWheel3D.new()
	wheel.position = pos
	wheel.wheel_radius = 0.38
	wheel.wheel_rest_length = 0.18
	wheel.suspension_stiffness = 28.0
	wheel.damping_compression = 0.35
	wheel.damping_relaxation = 0.45
	wheel.use_as_steering = steering
	wheel.use_as_traction = traction
	wheel.wheel_friction_slip = 3.0
	vehicle.add_child(wheel)
	var visual := MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.36
	cylinder.bottom_radius = 0.36
	cylinder.height = 0.22
	visual.mesh = cylinder
	visual.rotation_degrees.z = 90
	var rubber := StandardMaterial3D.new()
	rubber.albedo_color = Color(0.035, 0.04, 0.045)
	visual.material_override = rubber
	wheel.add_child(visual)
	var hub := MeshInstance3D.new()
	var hub_mesh := CylinderMesh.new()
	hub_mesh.top_radius = 0.20
	hub_mesh.bottom_radius = 0.20
	hub_mesh.height = 0.025
	hub.mesh = hub_mesh
	hub.rotation_degrees.z = 90
	hub.position.x = -0.12 if pos.x < 0.0 else 0.12
	var hub_material := StandardMaterial3D.new()
	hub_material.albedo_color = Color(0.72, 0.74, 0.76)
	hub_material.metallic = 0.85
	hub.material_override = hub_material
	wheel.add_child(hub)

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
	vehicle.engine_force = powertrain.calculate_engine_force(vehicle.linear_velocity.length(), throttle, braking, get_physics_process_delta_time())
	vehicle.brake = powertrain.calculate_brake_force(braking)
	vehicle.steering = move_toward(vehicle.steering, steering_input * 0.42, 1.8 * get_physics_process_delta_time())
	if Input.is_action_just_pressed("camera_next"):
		camera_rig.next_mode()
	if Input.is_action_just_pressed("reset_vehicle"):
		vehicle.global_position = Vector3(0, 1.2, 0)
		vehicle.rotation = Vector3.ZERO
		vehicle.linear_velocity = Vector3.ZERO
		vehicle.angular_velocity = Vector3.ZERO
	speed_label.text = "%d km/h   %s   %d rpm" % [roundi(vehicle.linear_velocity.length() * 3.6), powertrain.get_gear_label(), roundi(powertrain.engine_rpm)]
