extends Node3D
## Procedural visual model inspired by the classic Mercedes-Benz W123 sedan.
## This is an original low-poly approximation, not an OEM CAD asset.

@export var paint_color := Color(0.68, 0.72, 0.76)
@export var trim_color := Color(0.78, 0.80, 0.82)

func _ready() -> void:
	_build_body()
	_build_cabin()
	_build_front_details()
	_build_rear_details()
	_build_side_details()

func _material(color: Color, metallic := 0.0, roughness := 0.5) -> StandardMaterial3D:
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.metallic = metallic
	mat.roughness = roughness
	return mat

func _box(part_name: String, at: Vector3, size: Vector3, mat: Material, angles := Vector3.ZERO) -> MeshInstance3D:
	var item := MeshInstance3D.new()
	item.name = part_name
	var mesh := BoxMesh.new()
	mesh.size = size
	item.mesh = mesh
	item.position = at
	item.rotation_degrees = angles
	item.material_override = mat
	add_child(item)
	return item

func _cylinder(part_name: String, at: Vector3, radius: float, depth: float, mat: Material) -> MeshInstance3D:
	var item := MeshInstance3D.new()
	item.name = part_name
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = depth
	item.mesh = mesh
	item.position = at
	item.rotation_degrees.x = 90.0
	item.material_override = mat
	add_child(item)
	return item

func _build_body() -> void:
	var paint := _material(paint_color, 0.72, 0.28)
	var chrome := _material(trim_color, 0.88, 0.2)
	var dark := _material(Color(0.045, 0.055, 0.065), 0.05, 0.55)
	var rubber := _material(Color(0.025, 0.03, 0.035), 0.0, 0.9)
	_box("Classic lower body", Vector3(0, 0.35, 0), Vector3(1.92, 0.58, 4.35), paint)
	_box("Long bonnet", Vector3(0, 0.61, -1.42), Vector3(1.88, 0.16, 1.35), paint)
	_box("Rear deck", Vector3(0, 0.61, 1.62), Vector3(1.88, 0.16, 0.95), paint)
	_box("Front chrome bumper", Vector3(0, 0.20, -2.23), Vector3(2.02, 0.16, 0.16), chrome)
	_box("Rear chrome bumper", Vector3(0, 0.20, 2.23), Vector3(2.02, 0.16, 0.16), chrome)
	_box("Front bumper rubber strip", Vector3(0, 0.21, -2.315), Vector3(1.72, 0.055, 0.035), dark)
	_box("Rear bumper rubber strip", Vector3(0, 0.21, 2.315), Vector3(1.72, 0.055, 0.035), dark)

func _build_cabin() -> void:
	var paint := _material(paint_color, 0.68, 0.3)
	var glass := StandardMaterial3D.new()
	glass.albedo_color = Color(0.10, 0.17, 0.21, 0.72)
	glass.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	glass.metallic = 0.18
	glass.roughness = 0.16
	_box("Cabin roof", Vector3(0, 1.16, 0.12), Vector3(1.57, 0.14, 1.92), paint)
	_box("Windshield", Vector3(0, 0.91, -0.78), Vector3(1.48, 0.48, 0.045), glass, Vector3(-12, 0, 0))
	_box("Rear window", Vector3(0, 0.91, 1.08), Vector3(1.46, 0.43, 0.045), glass, Vector3(12, 0, 0))
	for side in [-1.0, 1.0]:
		_box("Front side window", Vector3(side * 0.795, 0.94, -0.34), Vector3(0.035, 0.42, 0.82), glass)
		_box("Rear side window", Vector3(side * 0.795, 0.94, 0.59), Vector3(0.035, 0.42, 0.72), glass)
		_box("Front pillar", Vector3(side * 0.79, 0.94, -0.78), Vector3(0.075, 0.55, 0.09), paint, Vector3(-12, 0, 0))
		_box("Center pillar", Vector3(side * 0.80, 0.95, 0.13), Vector3(0.07, 0.52, 0.08), paint)
		_box("Rear pillar", Vector3(side * 0.79, 0.94, 1.08), Vector3(0.075, 0.52, 0.09), paint, Vector3(12, 0, 0))

func _build_front_details() -> void:
	var chrome := _material(trim_color, 0.9, 0.18)
	var grille := _material(Color(0.10, 0.12, 0.14), 0.45, 0.32)
	var lamp := _material(Color(0.92, 0.88, 0.70), 0.15, 0.2)
	_box("Wide front grille", Vector3(0, 0.57, -2.205), Vector3(0.88, 0.34, 0.055), grille)
	for y in [0.45, 0.53, 0.61, 0.69]:
		_box("Grille chrome slat", Vector3(0, y, -2.24), Vector3(0.78, 0.018, 0.018), chrome)
	for side in [-1.0, 1.0]:
		_box("Rectangular headlamp", Vector3(side * 0.70, 0.63, -2.205), Vector3(0.42, 0.29, 0.07), lamp)
		_box("Front indicator", Vector3(side * 0.91, 0.48, -2.20), Vector3(0.13, 0.10, 0.06), lamp)
	# Three-point star motif on the grille, built from simple original geometry.
	_cylinder("Star center", Vector3(0, 0.60, -2.285), 0.045, 0.035, chrome)
	_box("Star spoke vertical", Vector3(0, 0.68, -2.29), Vector3(0.035, 0.19, 0.025), chrome)
	_box("Star spoke left", Vector3(-0.065, 0.565, -2.29), Vector3(0.035, 0.19, 0.025), chrome, Vector3(0, 0, -58))
	_box("Star spoke right", Vector3(0.065, 0.565, -2.29), Vector3(0.035, 0.19, 0.025), chrome, Vector3(0, 0, 58))

func _build_rear_details() -> void:
	var chrome := _material(trim_color, 0.85, 0.2)
	var red := _material(Color(0.62, 0.035, 0.025), 0.1, 0.25)
	var amber := _material(Color(0.9, 0.32, 0.04), 0.1, 0.25)
	_box("Rear license plate", Vector3(0, 0.47, 2.205), Vector3(0.52, 0.17, 0.035), chrome)
	for side in [-1.0, 1.0]:
		_box("Tail lamp red", Vector3(side * 0.79, 0.59, 2.205), Vector3(0.30, 0.30, 0.06), red)
		_box("Tail lamp indicator", Vector3(side * 0.79, 0.42, 2.24), Vector3(0.25, 0.08, 0.04), amber)

func _build_side_details() -> void:
	var chrome := _material(trim_color, 0.9, 0.2)
	var dark := _material(Color(0.07, 0.08, 0.09), 0.2, 0.4)
	for side in [-1.0, 1.0]:
		_box("Side chrome waist trim", Vector3(side * 0.975, 0.55, 0), Vector3(0.025, 0.035, 3.55), chrome)
		_box("Front door seam", Vector3(side * 0.982, 0.56, -0.25), Vector3(0.018, 0.52, 0.025), dark)
		_box("Rear door seam", Vector3(side * 0.982, 0.56, 0.75), Vector3(0.018, 0.52, 0.025), dark)
		_box("Door handle front", Vector3(side * 1.0, 0.72, -0.28), Vector3(0.035, 0.045, 0.20), chrome)
		_box("Door handle rear", Vector3(side * 1.0, 0.72, 0.72), Vector3(0.035, 0.045, 0.20), chrome)
		_box("Side mirror", Vector3(side * 0.98, 0.91, -0.78), Vector3(0.18, 0.11, 0.16), chrome)
