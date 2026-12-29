extends Node3D
## Procedural roadside scenery for the first playable driving area.
## All meshes are lightweight primitives so the scene needs no external assets.

func _ready() -> void:
	_build_hills()
	_build_tree_rows()
	_build_lamps()
	_build_gas_station()
	_build_roadside_signs()
	_build_home_area()

func _material(color: Color, roughness: float = 0.9) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = roughness
	return material

func _box(parent: Node3D, position: Vector3, size: Vector3, color: Color) -> MeshInstance3D:
	var item := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	item.mesh = mesh
	item.position = position
	item.material_override = _material(color)
	parent.add_child(item)
	return item

func _cylinder(parent: Node3D, position: Vector3, radius: float, height: float, color: Color) -> MeshInstance3D:
	var item := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = height
	item.mesh = mesh
	item.position = position
	item.material_override = _material(color)
	parent.add_child(item)
	return item

func _sphere(parent: Node3D, position: Vector3, scale: Vector3, color: Color) -> MeshInstance3D:
	var item := MeshInstance3D.new()
	var mesh := SphereMesh.new()
	item.mesh = mesh
	item.position = position
	item.scale = scale
	item.material_override = _material(color)
	parent.add_child(item)
	return item

func _build_hills() -> void:
	var hill_colors := [Color(0.25, 0.34, 0.23), Color(0.29, 0.37, 0.25), Color(0.22, 0.31, 0.22)]
	for i in range(7):
		var z := -58.0 + float(i) * 19.0
		var side := -1.0 if i % 2 == 0 else 1.0
		var hill := _sphere(self, Vector3(side * (30.0 + float(i % 3) * 5.0), 5.0, z), Vector3(19.0, 7.0 + float(i % 3), 24.0), hill_colors[i % hill_colors.size()])
		hill.name = "DistantHill_%02d" % i

func _build_tree_rows() -> void:
	for side in [-1.0, 1.0]:
		for i in range(13):
			var z := -61.0 + float(i) * 10.0
			var x: float = side * (11.5 + float((i * 7) % 4) * 2.0)
			var height := 3.2 + float((i * 3) % 4) * 0.35
			_cylinder(self, Vector3(x, height * 0.42, z), 0.22, height * 0.84, Color(0.25, 0.15, 0.09))
			_sphere(self, Vector3(x, height + 0.7, z), Vector3(1.45, 2.0, 1.45), Color(0.12, 0.30 + float(i % 3) * 0.035, 0.16))
			_sphere(self, Vector3(x + side * 0.55, height + 1.45, z - 0.2), Vector3(1.0, 1.35, 1.0), Color(0.15, 0.34, 0.18))

func _build_lamps() -> void:
	for side in [-1.0, 1.0]:
		for i in range(6):
			var z := -50.0 + float(i) * 20.0
			var x: float = side * 7.5
			_cylinder(self, Vector3(x, 2.5, z), 0.075, 5.0, Color(0.22, 0.24, 0.25))
			_box(self, Vector3(x - side * 0.38, 4.95, z), Vector3(0.85, 0.09, 0.12), Color(0.22, 0.24, 0.25))
			_sphere(self, Vector3(x - side * 0.72, 4.88, z), Vector3(0.18, 0.12, 0.18), Color(1.0, 0.83, 0.52))

func _build_gas_station() -> void:
	var station := Node3D.new()
	station.name = "RoadsideFuelStop"
	station.position = Vector3(23.0, 0.0, -31.0)
	add_child(station)
	_box(station, Vector3(0, 2.0, 0), Vector3(11.0, 4.0, 8.0), Color(0.68, 0.70, 0.66))
	_box(station, Vector3(0, 4.15, 0), Vector3(11.8, 0.35, 8.8), Color(0.12, 0.28, 0.42))
	_box(station, Vector3(0, 2.5, -4.08), Vector3(4.0, 2.4, 0.08), Color(0.12, 0.22, 0.28))
	_box(station, Vector3(-3.2, 1.0, -4.15), Vector3(1.3, 2.0, 0.12), Color(0.16, 0.35, 0.48))
	_box(station, Vector3(3.2, 1.0, -4.15), Vector3(1.3, 2.0, 0.12), Color(0.16, 0.35, 0.48))
	for x in [-3.0, 3.0]:
		_cylinder(station, Vector3(x, 1.05, 6.0), 0.12, 2.1, Color(0.75, 0.76, 0.72))
		_box(station, Vector3(x, 2.1, 6.0), Vector3(0.85, 1.2, 0.7), Color(0.78, 0.12, 0.08))
		_box(station, Vector3(x, 2.18, 5.62), Vector3(0.52, 0.32, 0.04), Color(0.92, 0.94, 0.90))
	_box(station, Vector3(0, 5.4, 2.5), Vector3(5.5, 0.22, 0.22), Color(0.86, 0.88, 0.84))

func _build_roadside_signs() -> void:
	for data in [
		[Vector3(-8.0, 1.7, -19.0), Color(0.08, 0.32, 0.20), "NORTH"],
		[Vector3(8.0, 1.7, -45.0), Color(0.08, 0.25, 0.42), "FUEL"]
	]:
		var pos: Vector3 = data[0]
		var color: Color = data[1]
		_cylinder(self, pos + Vector3(0, -0.75, 0), 0.07, 1.5, Color(0.30, 0.31, 0.30))
		_box(self, pos, Vector3(2.5, 0.85, 0.12), color)

func _solid_box(parent: Node3D, position: Vector3, size: Vector3, color: Color) -> void:
	var body := StaticBody3D.new()
	body.position = position
	var visual := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	visual.mesh = mesh
	visual.material_override = _material(color)
	body.add_child(visual)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = size
	collision.shape = shape
	body.add_child(collision)
	parent.add_child(body)

func _build_home_area() -> void:
	var home := Node3D.new()
	home.name = "PlayerHomeAndGarage"
	add_child(home)

	# Driveway connects the private parking area to the main road.
	_box(home, Vector3(10.2, 0.015, 8.0), Vector3(8.5, 0.10, 7.0), Color(0.34, 0.34, 0.32))
	_box(home, Vector3(10.2, 0.075, 8.0), Vector3(8.5, 0.025, 0.18), Color(0.72, 0.70, 0.62))

	# Compact starter house, with visible door and windows.
	var house := Node3D.new()
	house.name = "StarterHouse"
	house.position = Vector3(23.0, 0.0, 13.0)
	home.add_child(house)
	_solid_box(house, Vector3(0, 1.65, 0), Vector3(10.0, 3.3, 7.0), Color(0.72, 0.65, 0.52))
	_box(house, Vector3(0, 3.55, 0), Vector3(10.8, 0.38, 7.8), Color(0.28, 0.19, 0.16))
	_box(house, Vector3(0, 3.88, 0), Vector3(10.2, 0.22, 7.3), Color(0.34, 0.22, 0.18))
	_box(house, Vector3(-2.8, 1.8, -3.56), Vector3(1.55, 1.25, 0.08), Color(0.18, 0.35, 0.43))
	_box(house, Vector3(2.8, 1.8, -3.56), Vector3(1.55, 1.25, 0.08), Color(0.18, 0.35, 0.43))
	_box(house, Vector3(0, 1.1, -3.58), Vector3(1.15, 2.2, 0.12), Color(0.28, 0.16, 0.10))
	_box(house, Vector3(0, 0.12, 3.65), Vector3(11.5, 0.24, 8.5), Color(0.24, 0.31, 0.22))

	# Open-front garage with roof, side walls and a visible tool/storage area.
	var garage := Node3D.new()
	garage.name = "PlayerGarage"
	garage.position = Vector3(14.0, 0.0, 7.5)
	# Rotate the open face toward the driveway and road (negative world X).
	garage.rotation.y = PI / 2.0
	home.add_child(garage)
	_solid_box(garage, Vector3(-3.0, 1.55, 0), Vector3(0.35, 3.1, 7.0), Color(0.66, 0.68, 0.65))
	_solid_box(garage, Vector3(3.0, 1.55, 0), Vector3(0.35, 3.1, 7.0), Color(0.66, 0.68, 0.65))
	_solid_box(garage, Vector3(0, 1.55, 3.35), Vector3(6.3, 3.1, 0.3), Color(0.62, 0.64, 0.61))
	_solid_box(garage, Vector3(0, 3.18, 0), Vector3(6.6, 0.28, 7.4), Color(0.22, 0.27, 0.30))
	_box(garage, Vector3(0, 0.08, 0), Vector3(6.4, 0.16, 7.2), Color(0.42, 0.42, 0.39))
	_box(garage, Vector3(-2.72, 1.05, 2.9), Vector3(0.18, 1.8, 0.12), Color(0.12, 0.15, 0.17))
	_box(garage, Vector3(-2.35, 1.05, 2.9), Vector3(0.18, 1.8, 0.12), Color(0.12, 0.15, 0.17))
	_box(garage, Vector3(2.35, 1.05, 2.9), Vector3(0.18, 1.8, 0.12), Color(0.12, 0.15, 0.17))
	_box(garage, Vector3(2.72, 1.05, 2.9), Vector3(0.18, 1.8, 0.12), Color(0.12, 0.15, 0.17))
	_box(garage, Vector3(-2.25, 0.75, -2.7), Vector3(0.9, 1.5, 0.55), Color(0.55, 0.30, 0.10))
	_box(garage, Vector3(-1.25, 0.75, -2.7), Vector3(0.9, 1.5, 0.55), Color(0.12, 0.28, 0.42))
	_box(garage, Vector3(2.0, 1.0, -2.7), Vector3(0.9, 2.0, 0.08), Color(0.18, 0.20, 0.20))

	# Yard boundary markers and a small tree beside the house.
	for z in [3.0, 19.0]:
		_cylinder(home, Vector3(29.0, 0.55, z), 0.10, 1.1, Color(0.48, 0.43, 0.34))
	_cylinder(home, Vector3(30.0, 1.1, 16.0), 0.18, 2.2, Color(0.25, 0.15, 0.09))
	_sphere(home, Vector3(30.0, 3.1, 16.0), Vector3(1.5, 2.0, 1.5), Color(0.12, 0.30, 0.16))
