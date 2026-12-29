extends Node3D
## Builds a small test track and a drivable vehicle at runtime.

var vehicle: VehicleBody3D
var player: PlayerCharacter
var is_driving: bool = false
var virtual_joystick: VirtualJoystick
var run_button: Button
var enter_exit_button: Button
var driving_controls: Control
var on_foot_controls: Control
var camera_rig: Node3D
var speed_label: Label
var damage_label: Label
var last_vehicle_speed_kmh: float = 0.0
var collision_damage_cooldown: float = 0.0
const COLLISION_DAMAGE_MIN_SPEED_KMH := 18.0
const COLLISION_DAMAGE_COOLDOWN := 1.25
var gear_label: Label
var gear_button: Button
var reverse_mode: bool = false
var automatic_gear: int = 1
var manual_mode: bool = false
var manual_gear: int = 1
var engine_rpm: float = 0.0
var engine_temperature_c: float = 90.0
var engine_running: bool = false
var engine_button: Button
var engine_rpm_label: Label
var temperature_label: Label
var fuel_label: Label
var refuel_button: Button
var fuel_liters: float = 42.0
const FUEL_CAPACITY_L: float = 55.0
const FUEL_PRICE_PER_LITER: float = 3.0
var fuel_station_position: Vector3 = Vector3(10.0, 0.0, -10.0)
var race_label: Label
var service_system: VehicleServiceSystem
var service_panel: PanelContainer
var service_report_label: Label
var save_button: Button
var save_elapsed: float = 0.0
const SAVE_PATH := "user://autolife_save.cfg"
const AUTOSAVE_INTERVAL := 15.0

func _ready() -> void:
	_build_world()
	_build_vehicle()
	_build_player()
	_build_service_system()
	_build_camera()
	_build_hud()
	_load_game_state()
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
		# Leave a wide opening near the spawn so the player can enter the road.
		for segment_z in [-47.5, 47.5]:
			_add_collision_box(Vector3(side * 6.55, 0.42, segment_z), Vector3(0.35, 0.84, 55), Color(0.62, 0.64, 0.66))
	# Simple roadside fuel stop blockout; refuelling is distance-gated in gameplay.
	_add_box(self, fuel_station_position + Vector3(0, -0.25, 0), Vector3(8.0, 0.5, 7.0), Color(0.30, 0.31, 0.32))
	_add_box(self, fuel_station_position + Vector3(0, 1.7, -2.0), Vector3(3.2, 3.4, 0.25), Color(0.85, 0.78, 0.18))
	_add_box(self, fuel_station_position + Vector3(-1.3, 0.65, 0.0), Vector3(0.65, 1.3, 0.55), Color(0.88, 0.88, 0.84))
	_add_box(self, fuel_station_position + Vector3(1.3, 0.65, 0.0), Vector3(0.65, 1.3, 0.55), Color(0.88, 0.88, 0.84))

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

func _add_collision_box(pos: Vector3, size: Vector3, color: Color) -> void:
	var body := StaticBody3D.new()
	body.position = pos
	var mesh_instance := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	mesh_instance.mesh = mesh
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	mesh_instance.material_override = material
	body.add_child(mesh_instance)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = size
	collision.shape = shape
	body.add_child(collision)
	add_child(body)

func _build_vehicle() -> void:
	vehicle = VehicleBody3D.new()
	vehicle.name = "PlayerVehicle"
	vehicle.mass = 1150.0
	vehicle.position = Vector3(14.0, 0.62, 7.5)
	vehicle.rotation.y = PI / 2.0
	vehicle.linear_damp = 0.08
	vehicle.angular_damp = 0.7
	vehicle.contact_monitor = true
	vehicle.max_contacts_reported = 8
	vehicle.body_entered.connect(_on_vehicle_body_entered)
	add_child(vehicle)

	var chassis := MeshInstance3D.new()
	var body_mesh := BoxMesh.new()
	body_mesh.size = Vector3(1.9, 0.55, 4.0)
	chassis.mesh = body_mesh
	chassis.position = Vector3(0, 0.35, 0)
	var body_mat := StandardMaterial3D.new()
	body_mat.albedo_color = Color(0.12, 0.42, 0.78)
	body_mat.metallic = 0.35
	body_mat.roughness = 0.32
	chassis.material_override = body_mat
	vehicle.add_child(chassis)
	var chassis_collision := CollisionShape3D.new()
	var chassis_shape := BoxShape3D.new()
	chassis_shape.size = body_mesh.size
	chassis_collision.shape = chassis_shape
	chassis_collision.position = chassis.position
	vehicle.add_child(chassis_collision)

	var cabin := MeshInstance3D.new()
	var cabin_mesh := BoxMesh.new()
	cabin_mesh.size = Vector3(1.55, 0.65, 1.8)
	cabin.mesh = cabin_mesh
	cabin.position = Vector3(0, 0.92, -0.15)
	var glass_mat := StandardMaterial3D.new()
	glass_mat.albedo_color = Color(0.08, 0.15, 0.2, 0.82)
	glass_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	cabin.material_override = glass_mat
	vehicle.add_child(cabin)

	_add_wheel(Vector3(-0.98, 0.0, -1.35), true, false)
	_add_wheel(Vector3(0.98, 0.0, -1.35), true, false)
	_add_wheel(Vector3(-0.98, 0.0, 1.35), false, true)
	_add_wheel(Vector3(0.98, 0.0, 1.35), false, true)

func _add_wheel(pos: Vector3, steering: bool, traction: bool) -> void:
	var wheel := VehicleWheel3D.new()
	wheel.position = pos
	wheel.wheel_radius = 0.38
	wheel.wheel_rest_length = 0.18
	wheel.suspension_travel = 0.20
	wheel.suspension_stiffness = 28.0
	wheel.suspension_max_force = 6000.0
	wheel.damping_compression = 0.83
	wheel.damping_relaxation = 0.88
	wheel.use_as_steering = steering
	wheel.use_as_traction = traction
	wheel.wheel_friction_slip = 5.5
	wheel.wheel_roll_influence = 0.08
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

func _build_player() -> void:
	player = PlayerCharacter.new()
	player.name = "PlayerCharacter"
	player.position = Vector3(10.5, 0.05, 7.5)
	add_child(player)

func _build_service_system() -> void:
	service_system = VehicleServiceSystem.new()
	service_system.name = "VehicleServiceSystem"
	add_child(service_system)
	service_system.vehicle_service_changed.connect(_refresh_service_panel)

func _build_camera() -> void:
	camera_rig = Node3D.new()
	camera_rig.name = "CameraRig"
	camera_rig.set_script(load("res://scripts/camera_rig.gd"))
	camera_rig.set("target", player)
	add_child(camera_rig)
	call_deferred("_connect_player_camera")

func _connect_player_camera() -> void:
	if is_instance_valid(player) and is_instance_valid(camera_rig):
		player.movement_camera = camera_rig.get_node_or_null("Camera3D") as Camera3D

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
	gear_label = Label.new()
	gear_label.text = "D1"
	column.add_child(gear_label)
	engine_rpm_label = Label.new()
	engine_rpm_label.text = "RPM: 850"
	column.add_child(engine_rpm_label)
	temperature_label = Label.new()
	temperature_label.text = "Engine: 90°C"
	column.add_child(temperature_label)
	fuel_label = Label.new()
	fuel_label.text = "Fuel: 42.0 / 55 L"
	column.add_child(fuel_label)
	damage_label = Label.new()
	damage_label.text = "Body: 100% | Damage: none"
	column.add_child(damage_label)
	refuel_button = Button.new()
	refuel_button.text = "Refuel"
	refuel_button.visible = false
	refuel_button.pressed.connect(_refuel_vehicle)
	column.add_child(refuel_button)
	engine_button = Button.new()
	engine_button.text = "Engine: OFF"
	engine_button.visible = false
	engine_button.pressed.connect(_toggle_engine)
	column.add_child(engine_button)
	race_label = Label.new()
	race_label.text = "TIME TRIAL  •  Gate 1/4"
	race_label.add_theme_font_size_override("font_size", 15)
	column.add_child(race_label)
	var help := Label.new()
	help.text = "Walk: virtual stick / WASD   Run: hold RUN   E: enter or exit"
	column.add_child(help)
	var camera_button := Button.new()
	camera_button.text = "Change camera"
	camera_button.pressed.connect(func(): camera_rig.next_mode())
	column.add_child(camera_button)
	save_button = Button.new()
	save_button.text = "Save progress"
	save_button.pressed.connect(_save_game_state)
	column.add_child(save_button)
	var service_button := Button.new()
	service_button.text = "Vehicle service / Diagnose"
	service_button.pressed.connect(_toggle_service_panel)
	column.add_child(service_button)

	service_panel = PanelContainer.new()
	service_panel.position = Vector2(18, 125)
	service_panel.custom_minimum_size = Vector2(310, 230)
	service_panel.visible = false
	layer.add_child(service_panel)
	var service_column := VBoxContainer.new()
	service_panel.add_child(service_column)
	var service_title := Label.new()
	service_title.text = "VEHICLE DIAGNOSTICS"
	service_title.add_theme_font_size_override("font_size", 18)
	service_column.add_child(service_title)
	service_report_label = Label.new()
	service_report_label.text = "Press Diagnose to inspect vehicle components."
	service_report_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	service_column.add_child(service_report_label)
	var diagnose_button := Button.new()
	diagnose_button.text = "Diagnose vehicle"
	diagnose_button.pressed.connect(_refresh_service_panel)
	service_column.add_child(diagnose_button)
	var close_button := Button.new()
	close_button.text = "Close"
	close_button.pressed.connect(func(): service_panel.visible = false)
	service_column.add_child(close_button)

	driving_controls = HBoxContainer.new()
	var controls := driving_controls as HBoxContainer
	controls.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_RIGHT)
	controls.position = Vector2(-330, -115)
	controls.size = Vector2(390, 90)
	layer.add_child(controls)
	controls.visible = false
	_add_touch_button(controls, "◀", "steer_left")
	_add_touch_button(controls, "▲", "accelerate")
	_add_touch_button(controls, "▼", "brake")
	_add_touch_button(controls, "▶", "steer_right")
	gear_button = Button.new()
	gear_button.text = "D / R"
	gear_button.custom_minimum_size = Vector2(76, 76)
	gear_button.pressed.connect(_toggle_reverse)
	controls.add_child(gear_button)
	var mode_button := Button.new()
	mode_button.text = "A / M"
	mode_button.custom_minimum_size = Vector2(70, 76)
	mode_button.pressed.connect(_toggle_transmission_mode)
	controls.add_child(mode_button)
	var up_button := Button.new()
	up_button.text = "G+"
	up_button.custom_minimum_size = Vector2(58, 76)
	up_button.pressed.connect(func(): _shift_manual_gear(1))
	controls.add_child(up_button)
	var down_button := Button.new()
	down_button.text = "G-"
	down_button.custom_minimum_size = Vector2(58, 76)
	down_button.pressed.connect(func(): _shift_manual_gear(-1))
	controls.add_child(down_button)

	virtual_joystick = VirtualJoystick.new()
	virtual_joystick.name = "MovementJoystick"
	virtual_joystick.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_LEFT)
	virtual_joystick.position = Vector2(28, -178)
	virtual_joystick.size = Vector2(148, 148)
	layer.add_child(virtual_joystick)
	virtual_joystick.value_changed.connect(_on_joystick_changed)

	on_foot_controls = VBoxContainer.new()
	var action_column := on_foot_controls as VBoxContainer
	action_column.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_RIGHT)
	action_column.position = Vector2(-175, -205)
	action_column.size = Vector2(145, 180)
	layer.add_child(action_column)
	run_button = Button.new()
	run_button.text = "RUN"
	run_button.custom_minimum_size = Vector2(120, 58)
	run_button.button_down.connect(func(): player.running = true)
	run_button.button_up.connect(func(): player.running = false)
	action_column.add_child(run_button)
	enter_exit_button = Button.new()
	enter_exit_button.text = "Enter vehicle"
	enter_exit_button.custom_minimum_size = Vector2(120, 58)
	enter_exit_button.pressed.connect(_toggle_vehicle)
	action_column.add_child(enter_exit_button)

func _on_joystick_changed(value: Vector2) -> void:
	if is_instance_valid(player):
		player.move_input = value

func _toggle_vehicle() -> void:
	if not is_instance_valid(player) or not is_instance_valid(vehicle):
		return
	if not is_driving:
		if player.global_position.distance_to(vehicle.global_position) > 4.5:
			race_label.text = "Move closer to your vehicle"
			return
		if vehicle.linear_velocity.length() > 1.5:
			race_label.text = "Stop the vehicle before entering"
			return
		is_driving = true
		reverse_mode = false
		automatic_gear = 1
		gear_label.text = "D1"
		manual_gear = 1
		player.controls_enabled = false
		player.visible = false
		var player_collision := player.get_node_or_null("CollisionShape3D") as CollisionShape3D
		if player_collision != null:
			player_collision.disabled = true
		camera_rig.set("target", vehicle)
		enter_exit_button.text = "Exit vehicle"
		driving_controls.visible = true
		on_foot_controls.visible = false
		virtual_joystick.visible = false
		engine_button.visible = true
		_update_engine_button()
	else:
		if vehicle.linear_velocity.length() > 1.5:
			race_label.text = "Stop the vehicle before getting out"
			return
		var exit_position := _find_safe_exit_position()
		if exit_position == Vector3.INF:
			race_label.text = "No safe space to exit the vehicle"
			return
		is_driving = false
		player.global_position = exit_position
		player.global_rotation.y = vehicle.global_rotation.y
		player.visible = true
		player.controls_enabled = true
		player.velocity = Vector3.ZERO
		var player_collision := player.get_node_or_null("CollisionShape3D") as CollisionShape3D
		if player_collision != null:
			player_collision.disabled = false
		camera_rig.set("target", player)
		enter_exit_button.text = "Enter vehicle"
		driving_controls.visible = false
		on_foot_controls.visible = true
		virtual_joystick.visible = true
		engine_button.visible = false
		_save_game_state()

func _on_vehicle_body_entered(other_body: Node) -> void:
	if not is_instance_valid(vehicle) or service_system == null:
		return
	if other_body == null or other_body.name == "Ground":
		return
	if collision_damage_cooldown > 0.0:
		return
	var other_velocity := Vector3.ZERO
	if other_body is RigidBody3D:
		other_velocity = (other_body as RigidBody3D).linear_velocity
	var relative_impact_speed_kmh := (vehicle.linear_velocity - other_velocity).length() * 3.6
	var impact_speed_kmh := maxf(last_vehicle_speed_kmh, relative_impact_speed_kmh)
	if impact_speed_kmh < COLLISION_DAMAGE_MIN_SPEED_KMH:
		return
	var severity := clampf((impact_speed_kmh - COLLISION_DAMAGE_MIN_SPEED_KMH) / 55.0, 0.05, 1.0)
	var body_damage := 4.0 + severity * 26.0
	_apply_component_damage("body", body_damage)
	_apply_component_damage("radiator", body_damage * 0.45)
	if impact_speed_kmh >= 32.0:
		_apply_component_damage("engine", body_damage * 0.22)
	if impact_speed_kmh >= 42.0:
		_apply_component_damage("wheel", body_damage * 0.30)
		_apply_component_damage("suspension", body_damage * 0.24)
		_apply_component_damage("steering", body_damage * 0.16)
	collision_damage_cooldown = COLLISION_DAMAGE_COOLDOWN
	_update_damage_display()
	_save_game_state()
	race_label.text = "Collision! Vehicle components damaged"

func _apply_component_damage(part_id: String, damage: float) -> void:
	var current_condition := service_system.get_component_condition(part_id)
	service_system.set_component_condition(part_id, current_condition - damage)

func _update_damage_display() -> void:
	if not is_instance_valid(damage_label) or service_system == null:
		return
	var body_health := roundi(service_system.get_component_condition("body"))
	var radiator_health := roundi(service_system.get_component_condition("radiator"))
	var engine_health := roundi(service_system.get_component_condition("engine"))
	var wheel_health := roundi(service_system.get_component_condition("wheel"))
	var suspension_health := roundi(service_system.get_component_condition("suspension"))
	var steering_health := roundi(service_system.get_component_condition("steering"))
	damage_label.text = "Body %d | Rad %d | Eng %d\nWheel %d | Susp %d | Steer %d" % [
		body_health, radiator_health, engine_health, wheel_health, suspension_health, steering_health
	]

func _update_vehicle_damage_effects() -> void:
	if service_system == null or not is_instance_valid(vehicle):
		return
	var wheel_health := service_system.get_component_condition("wheel") / 100.0
	var suspension_health := service_system.get_component_condition("suspension") / 100.0
	for child in vehicle.get_children():
		if child is VehicleWheel3D:
			var wheel := child as VehicleWheel3D
			wheel.wheel_friction_slip = lerpf(1.4, 5.5, wheel_health)
			wheel.suspension_stiffness = lerpf(10.0, 28.0, suspension_health)
			wheel.suspension_max_force = lerpf(2400.0, 6000.0, suspension_health)

func _update_engine_temperature(delta: float, throttle: float, speed_kmh: float) -> void:
	var radiator_health := service_system.get_component_condition("radiator") / 100.0
	var airflow := clampf(speed_kmh / 100.0, 0.0, 1.0)
	var heating_rate := (0.08 + throttle * 0.30) if engine_running else 0.0
	var cooling_rate := (0.08 + airflow * 0.42) * maxf(0.10, radiator_health) if engine_running else (0.18 + airflow * 0.30)
	engine_temperature_c = clampf(engine_temperature_c + (heating_rate - cooling_rate) * delta, 20.0, 160.0)
	if engine_running and engine_temperature_c >= 140.0:
		engine_running = false
		engine_rpm = 0.0
		_update_engine_button()
		if is_instance_valid(race_label):
			race_label.text = "Engine stopped — overheating"
			_save_game_state()
	if is_instance_valid(temperature_label):
		temperature_label.text = "Engine: %d°C" % roundi(engine_temperature_c)

func _toggle_engine() -> void:
	if not is_driving or not is_instance_valid(vehicle):
		return
	if engine_running:
		engine_running = false
		engine_rpm = 0.0
		race_label.text = "Engine stopped"
	else:
		if fuel_liters <= 0.0:
			race_label.text = "Cannot start — fuel tank is empty"
			return
		if vehicle.linear_velocity.length() > 1.5:
			race_label.text = "Stop the vehicle before starting the engine"
			return
		engine_running = true
		engine_rpm = 850.0
		race_label.text = "Engine started"
	_update_engine_button()
	_save_game_state()

func _update_engine_button() -> void:
	if is_instance_valid(engine_button):
		engine_button.text = "Engine: ON" if engine_running else "Engine: OFF"

func _toggle_transmission_mode() -> void:
	if not is_driving:
		return
	if vehicle.linear_velocity.length() > 1.5:
		race_label.text = "Stop before changing transmission mode"
		return
	manual_mode = not manual_mode
	reverse_mode = false
	manual_gear = 1
	automatic_gear = 1
	gear_label.text = "M1" if manual_mode else "D1"

func _shift_manual_gear(step: int) -> void:
	if not is_driving or not manual_mode:
		return
	manual_gear = clampi(manual_gear + step, 1, 4)
	gear_label.text = "M%d" % manual_gear

func _toggle_reverse() -> void:
	if not is_driving or not is_instance_valid(vehicle):
		return
	if vehicle.linear_velocity.length() > 1.5:
		race_label.text = "Stop before selecting reverse"
		return
	reverse_mode = not reverse_mode
	automatic_gear = 1
	gear_label.text = "R" if reverse_mode else ("M%d" % manual_gear if manual_mode else "D1")

func _update_automatic_gear(speed_kmh: float) -> void:
	if reverse_mode:
		gear_label.text = "R"
		return
	# Small hysteresis avoids rapid gear changes around a shift threshold.
	if automatic_gear == 1 and speed_kmh > 19.0:
		automatic_gear = 2
	elif automatic_gear == 2 and speed_kmh < 14.0:
		automatic_gear = 1
	elif automatic_gear == 2 and speed_kmh > 39.0:
		automatic_gear = 3
	elif automatic_gear == 3 and speed_kmh < 33.0:
		automatic_gear = 2
	elif automatic_gear == 3 and speed_kmh > 66.0:
		automatic_gear = 4
	elif automatic_gear == 4 and speed_kmh < 58.0:
		automatic_gear = 3
	gear_label.text = "D%d" % automatic_gear

func _find_safe_exit_position() -> Vector3:
	var origin := vehicle.global_position + Vector3.UP * 0.9
	var basis := vehicle.global_transform.basis
	var candidates: Array[Vector3] = [
		vehicle.global_position - basis.z * 3.2 + Vector3.UP * 0.1,
		vehicle.global_position + basis.z * 3.2 + Vector3.UP * 0.1,
		vehicle.global_position + basis.x * 2.8 + Vector3.UP * 0.1,
		vehicle.global_position - basis.x * 2.8 + Vector3.UP * 0.1
	]
	var space := get_world_3d().direct_space_state
	for candidate in candidates:
		var query := PhysicsRayQueryParameters3D.create(origin, candidate + Vector3.UP * 0.9)
		query.exclude = [vehicle.get_rid()]
		if space.intersect_ray(query).is_empty():
			return candidate
	return Vector3.INF

func _save_game_state() -> void:
	if not is_instance_valid(vehicle) or not is_instance_valid(player) or service_system == null:
		return
	var config := ConfigFile.new()
	config.set_value("save", "version", 1)
	config.set_value("player", "money", service_system.player_money)
	var saved_player_position := player.global_position
	if is_driving:
		saved_player_position = vehicle.global_position + vehicle.global_transform.basis.x * 2.8 + Vector3.UP * 0.1
	config.set_value("player", "position", saved_player_position)
	config.set_value("player", "rotation", vehicle.global_rotation if is_driving else player.global_rotation)
	config.set_value("vehicle", "position", vehicle.global_position)
	config.set_value("vehicle", "rotation", vehicle.global_rotation)
	config.set_value("vehicle", "fuel_liters", fuel_liters)
	config.set_value("vehicle", "engine_running", engine_running)
	config.set_value("vehicle", "engine_temperature_c", engine_temperature_c)
	config.set_value("vehicle", "components", service_system.components.duplicate(true))
	config.set_value("vehicle", "tools", service_system.tools.duplicate(true))
	var error := config.save(SAVE_PATH)
	if error == OK:
		if is_instance_valid(race_label):
			race_label.text = "Progress saved"
	else:
		if is_instance_valid(race_label):
			race_label.text = "Save failed — error %d" % error

func _load_game_state() -> void:
	var config := ConfigFile.new()
	var error := config.load(SAVE_PATH)
	if error != OK:
		return
	if int(config.get_value("save", "version", 0)) != 1:
		return
	service_system.player_money = maxi(0, int(config.get_value("player", "money", service_system.player_money)))
	var saved_vehicle_position: Variant = config.get_value("vehicle", "position", vehicle.global_position)
	var saved_vehicle_rotation: Variant = config.get_value("vehicle", "rotation", vehicle.global_rotation)
	if saved_vehicle_position is Vector3:
		vehicle.global_position = saved_vehicle_position
	if saved_vehicle_rotation is Vector3:
		vehicle.global_rotation = saved_vehicle_rotation
	vehicle.linear_velocity = Vector3.ZERO
	vehicle.angular_velocity = Vector3.ZERO
	fuel_liters = clampf(float(config.get_value("vehicle", "fuel_liters", fuel_liters)), 0.0, FUEL_CAPACITY_L)
	# Always resume with the engine safely off, regardless of its previous state.
	engine_running = false
	engine_rpm = 0.0
	engine_temperature_c = clampf(float(config.get_value("vehicle", "engine_temperature_c", 90.0)), 20.0, 160.0)
	_update_engine_button()
	var saved_player_position: Variant = config.get_value("player", "position", player.global_position)
	var saved_player_rotation: Variant = config.get_value("player", "rotation", player.global_rotation)
	if saved_player_position is Vector3:
		player.global_position = saved_player_position
	if saved_player_rotation is Vector3:
		player.global_rotation = saved_player_rotation
	var saved_components: Variant = config.get_value("vehicle", "components", {})
	if saved_components is Dictionary:
		for part_id in service_system.components.keys():
			if saved_components.has(part_id) and saved_components[part_id] is Dictionary:
				service_system.components[part_id] = saved_components[part_id].duplicate(true)
	var saved_tools: Variant = config.get_value("vehicle", "tools", {})
	if saved_tools is Dictionary:
		for tool_id in service_system.tools.keys():
			if saved_tools.has(tool_id):
				service_system.tools[tool_id] = bool(saved_tools[tool_id])
	if fuel_label != null:
		fuel_label.text = "Fuel: %.1f / %.0f L" % [fuel_liters, FUEL_CAPACITY_L]
	_refresh_service_panel()
	_update_damage_display()

func _notification(what: int) -> void:
	if what == NOTIFICATION_WM_CLOSE_REQUEST or what == NOTIFICATION_APPLICATION_PAUSED:
		_save_game_state()

func _update_fuel(delta: float, throttle: float, speed_kmh: float) -> void:
	if fuel_liters <= 0.0:
		fuel_liters = 0.0
		return
	var consumption_lps := 0.00012 + throttle * (0.0005 + speed_kmh * 0.000015)
	fuel_liters = maxf(0.0, fuel_liters - consumption_lps * delta)
	if fuel_liters <= 0.0 and engine_running:
		engine_running = false
		engine_rpm = 0.0
		_update_engine_button()
		race_label.text = "Engine stopped — out of fuel"
		_save_game_state()
	if fuel_label != null:
		fuel_label.text = "Fuel: %.1f / %.0f L" % [fuel_liters, FUEL_CAPACITY_L]
	if fuel_liters <= 5.0 and race_label != null:
		race_label.text = "LOW FUEL — find a fuel station"

func _refuel_vehicle() -> void:
	if not is_instance_valid(vehicle) or service_system == null:
		return
	if vehicle.global_position.distance_to(fuel_station_position) > 7.0:
		race_label.text = "Move closer to the fuel pump"
		return
	if vehicle.linear_velocity.length() > 0.5:
		race_label.text = "Stop the vehicle before refuelling"
		return
	var needed := FUEL_CAPACITY_L - fuel_liters
	if needed <= 0.01:
		race_label.text = "Fuel tank is already full"
		return
	var affordable_liters := float(service_system.player_money) / FUEL_PRICE_PER_LITER
	var purchased := minf(needed, affordable_liters)
	if purchased <= 0.0:
		race_label.text = "Not enough money to buy fuel"
		return
	var cost := roundi(purchased * FUEL_PRICE_PER_LITER)
	if cost > service_system.player_money:
		cost = service_system.player_money
	service_system.player_money -= cost
	fuel_liters = minf(FUEL_CAPACITY_L, fuel_liters + float(cost) / FUEL_PRICE_PER_LITER)
	fuel_label.text = "Fuel: %.1f / %.0f L" % [fuel_liters, FUEL_CAPACITY_L]
	race_label.text = "Refuelled %.1f L — $%d" % [float(cost) / FUEL_PRICE_PER_LITER, cost]
	_refresh_service_panel()
	_save_game_state()

func _toggle_service_panel() -> void:
	service_panel.visible = not service_panel.visible
	if service_panel.visible:
		_refresh_service_panel()

func _refresh_service_panel() -> void:
	if service_report_label == null or service_system == null:
		return
	var lines := PackedStringArray()
	lines.append("Cash: $%d" % service_system.player_money)
	var report := service_system.diagnose_vehicle()
	if report.is_empty():
		lines.append("No faults detected. All tracked components are above 75%.")
	else:
		lines.append("Issues found:")
		for item in report:
			lines.append("%s — %d%% — %s" % [
				String(item["name"]),
				roundi(float(item["condition"])),
				String(item["recommendation"]).replace("_", " ")
			])
	lines.append("Repairs and parts installation require the matching tool.")
	service_report_label.text = "\n".join(lines)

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
	save_elapsed += _delta
	if save_elapsed >= AUTOSAVE_INTERVAL:
		save_elapsed = 0.0
		_save_game_state()
	if not is_instance_valid(vehicle):
		return
	collision_damage_cooldown = maxf(0.0, collision_damage_cooldown - _delta)
	last_vehicle_speed_kmh = vehicle.linear_velocity.length() * 3.6
	_update_vehicle_damage_effects()
	if Input.is_action_just_pressed("interact"):
		_toggle_vehicle()
	if Input.is_action_just_pressed("camera_next"):
		camera_rig.next_mode()
	if Input.is_action_just_pressed("engine_toggle"):
		_toggle_engine()
	if Input.is_action_just_pressed("gear_reverse"):
		_toggle_reverse()
	if Input.is_action_just_pressed("gear_up"):
		_shift_manual_gear(1)
	if Input.is_action_just_pressed("gear_down"):
		_shift_manual_gear(-1)
	if not is_driving:
		vehicle.engine_force = 0.0
		vehicle.brake = 8.0
		speed_label.text = "ON FOOT"
		if refuel_button != null:
			refuel_button.visible = false
		return
	var throttle := Input.get_action_strength("accelerate")
	var braking := Input.get_action_strength("brake")
	var steering_input := Input.get_action_strength("steer_left") - Input.get_action_strength("steer_right")
	var engine_health := service_system.get_component_condition("engine") / 100.0
	var steering_health := service_system.get_component_condition("steering") / 100.0
	var speed_kmh := vehicle.linear_velocity.length() * 3.6
	_update_engine_temperature(_delta, throttle, speed_kmh)
	if engine_running:
		_update_fuel(_delta, throttle, speed_kmh)
	if refuel_button != null:
		refuel_button.visible = vehicle.global_position.distance_to(fuel_station_position) <= 7.0 and vehicle.linear_velocity.length() <= 0.5 and fuel_liters < FUEL_CAPACITY_L
	if not manual_mode:
		_update_automatic_gear(speed_kmh)
	else:
		gear_label.text = "R" if reverse_mode else "M%d" % manual_gear
	# Reduce steering lock progressively as speed rises to avoid twitchy high-speed input.
	var speed_steering_factor := lerpf(1.0, 0.42, clampf(speed_kmh / 120.0, 0.0, 1.0))
	var steering_limit := 0.42 * steering_health * speed_steering_factor
	var steering_response := 3.2 if absf(steering_input) > 0.01 else 4.2
	vehicle.steering = move_toward(
		vehicle.steering,
		steering_input * steering_limit,
		steering_response * get_physics_process_delta_time()
	)
	# Four forward ratios reduce wheel force as speed increases.
	var gear_force_factors := [1.0, 0.76, 0.57, 0.43]
	var selected_gear := manual_gear if manual_mode else automatic_gear
	var drive_force := 700.0 if reverse_mode else 1250.0 * float(gear_force_factors[selected_gear - 1])
	var direction_sign := -1.0 if reverse_mode else 1.0
	# Simplified mobile-friendly RPM estimate; no clutch input is required.
	var wheel_rpm := (vehicle.linear_velocity.length() / (TAU * 0.38)) * 60.0
	var ratio := float(gear_force_factors[selected_gear - 1]) * 3.2
	var coupled_rpm := maxf(850.0, wheel_rpm * ratio)
	var throttle_rpm := 850.0 + throttle * 900.0
	var target_rpm := maxf(coupled_rpm, throttle_rpm) if engine_running else 0.0
	engine_rpm = move_toward(engine_rpm, clampf(target_rpm, 0.0, 6500.0), 5200.0 * _delta)
	# Manual mode uses direct up/down shifts; no clutch button or pedal.
	var overheat_factor := clampf(1.0 - maxf(0.0, engine_temperature_c - 110.0) / 45.0, 0.20, 1.0)
	vehicle.engine_force = throttle * drive_force * engine_health * overheat_factor * direction_sign if braking < 0.05 and fuel_liters > 0.0 and engine_running else 0.0
	engine_rpm_label.text = "RPM: %d" % roundi(engine_rpm)
	vehicle.brake = braking * 38.0
	if Input.is_action_just_pressed("reset_vehicle"):
		vehicle.global_position = Vector3(14.0, 0.62, 7.5)
		vehicle.rotation = Vector3(0.0, PI / 2.0, 0.0)
		vehicle.linear_velocity = Vector3.ZERO
		vehicle.angular_velocity = Vector3.ZERO
	speed_label.text = "%d km/h" % roundi(vehicle.linear_velocity.length() * 3.6)
