extends CharacterBody3D
class_name PlayerCharacter
## Lightweight third-person on-foot controller for touch and keyboard input.

@export var walk_speed: float = 4.0
@export var run_speed: float = 6.5
@export var acceleration: float = 18.0
@export var turn_speed: float = 10.0
@export var movement_camera: Camera3D

var move_input: Vector2 = Vector2.ZERO
var running: bool = false
var controls_enabled: bool = true
var _gravity: float = float(ProjectSettings.get_setting("physics/3d/default_gravity"))

func _ready() -> void:
	_build_visual()

func _build_visual() -> void:
	var collision := CollisionShape3D.new()
	var capsule := CapsuleShape3D.new()
	capsule.radius = 0.34
	capsule.height = 1.75
	collision.shape = capsule
	collision.position.y = 0.88
	add_child(collision)

	var body := MeshInstance3D.new()
	var body_mesh := CapsuleMesh.new()
	body_mesh.radius = 0.32
	body_mesh.height = 1.65
	body.mesh = body_mesh
	body.position.y = 0.88
	var body_material := StandardMaterial3D.new()
	body_material.albedo_color = Color(0.18, 0.34, 0.62)
	body_material.roughness = 0.82
	body.material_override = body_material
	add_child(body)

	var head := MeshInstance3D.new()
	var head_mesh := SphereMesh.new()
	head_mesh.radius = 0.22
	head_mesh.height = 0.44
	head.mesh = head_mesh
	head.position = Vector3(0, 1.92, 0)
	var head_material := StandardMaterial3D.new()
	head_material.albedo_color = Color(0.72, 0.52, 0.38)
	head.material_override = head_material
	add_child(head)

func _physics_process(delta: float) -> void:
	if not controls_enabled:
		return
	var input_vector := move_input
	if input_vector.length() < 0.08:
		input_vector = Input.get_vector("move_left", "move_right", "move_forward", "move_back")
	input_vector = input_vector.limit_length(1.0)
	var direction := Vector3(input_vector.x, 0.0, input_vector.y)
	if is_instance_valid(movement_camera):
		var camera_forward := -movement_camera.global_transform.basis.z
		camera_forward.y = 0.0
		camera_forward = camera_forward.normalized()
		var camera_right := movement_camera.global_transform.basis.x
		camera_right.y = 0.0
		camera_right = camera_right.normalized()
		direction = camera_right * input_vector.x - camera_forward * input_vector.y
		direction = direction.limit_length(1.0)
	var speed := run_speed if running or Input.is_action_pressed("run") else walk_speed
	var target_velocity := direction * speed
	velocity.x = move_toward(velocity.x, target_velocity.x, acceleration * delta)
	velocity.z = move_toward(velocity.z, target_velocity.z, acceleration * delta)
	if not is_on_floor():
		velocity.y -= _gravity * delta
	else:
		velocity.y = 0.0
	if direction.length_squared() > 0.01:
		var target_yaw := atan2(-direction.x, -direction.z)
		rotation.y = lerp_angle(rotation.y, target_yaw, minf(1.0, turn_speed * delta))
	move_and_slide()
