extends Node
## Ordered checkpoint time trial. Passing all gates completes one run.

signal status_changed(message: String)

var target: VehicleBody3D
var gates: Array[Area3D] = []
var next_gate := 0
var elapsed := 0.0
var running := false
var last_time := -1.0

func configure(parent: Node3D, vehicle: VehicleBody3D, positions: Array[Vector3]) -> void:
	target = vehicle
	for i in positions.size():
		var gate := Area3D.new()
		gate.name = "Checkpoint_%02d" % (i + 1)
		gate.position = positions[i]
		gate.collision_layer = 0
		gate.collision_mask = 1
		gate.monitoring = true
		var shape_node := CollisionShape3D.new()
		var shape := BoxShape3D.new()
		shape.size = Vector3(10.0, 4.0, 2.0)
		shape_node.shape = shape
		gate.add_child(shape_node)
		_build_gate_visual(gate, i)
		gate.body_entered.connect(_on_gate_entered.bind(i))
		parent.add_child(gate)
		gates.append(gate)
	status_changed.emit("TIME TRIAL  •  Gate 1/%d" % gates.size())

func _build_gate_visual(parent: Node3D, index: int) -> void:
	var color := Color(0.12, 0.85, 0.72) if index == 0 else Color(0.95, 0.68, 0.16)
	_add_gate_box(parent, Vector3(-4.7, 1.8, 0), Vector3(0.25, 3.6, 0.25), color)
	_add_gate_box(parent, Vector3(4.7, 1.8, 0), Vector3(0.25, 3.6, 0.25), color)
	_add_gate_box(parent, Vector3(0, 3.55, 0), Vector3(9.65, 0.22, 0.25), color)

func _add_gate_box(parent: Node3D, local_pos: Vector3, box_size: Vector3, color: Color) -> void:
	var visual := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = box_size
	visual.mesh = mesh
	visual.position = local_pos
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.emission_enabled = true
	material.emission = color
	material.emission_energy_multiplier = 0.35
	visual.material_override = material
	parent.add_child(visual)

func _process(delta: float) -> void:
	if running:
		elapsed += delta
		status_changed.emit("TIME  %s   •   GATE %d/%d" % [_format_time(elapsed), next_gate + 1, gates.size()])

func _on_gate_entered(body: Node3D, gate_index: int) -> void:
	if body != target or gate_index != next_gate:
		return
	if gate_index == 0 and not running:
		elapsed = 0.0
		running = true
		status_changed.emit("TIME  00:00.00   •   GATE 1/%d" % gates.size())
	next_gate += 1
	if next_gate >= gates.size():
		running = false
		last_time = elapsed
		status_changed.emit("FINISH  %s   •   PASS GATE 1 TO RETRY" % _format_time(last_time))
		next_gate = 0
	else:
		status_changed.emit("CHECKPOINT %d/%d" % [next_gate, gates.size()])

func _format_time(value: float) -> String:
	var minutes := int(value / 60.0)
	var seconds := fmod(value, 60.0)
	return "%02d:%05.2f" % [minutes, seconds]
