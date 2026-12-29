extends Node
class_name VehicleServiceSystem
## Data and gameplay rules for diagnosis, repair, parts ordering and manual vehicle pushing.

signal order_delivered(order_id: int, part_id: String)
signal vehicle_service_changed

const PART_QUALITY := {
	"new": {"condition": 100.0, "price_factor": 1.0, "life_factor": 1.0},
	"refurbished": {"condition": 85.0, "price_factor": 0.72, "life_factor": 0.78},
	"used": {"condition": 62.0, "price_factor": 0.48, "life_factor": 0.52}
}

const PARTS := {
	"engine": {"name": "Engine", "base_price": 2400, "tool": "engine_kit"},
	"body": {"name": "Body", "base_price": 900, "tool": "mechanic_kit"},
	"radiator": {"name": "Radiator", "base_price": 420, "tool": "mechanic_kit"},
	"gearbox": {"name": "Gearbox", "base_price": 1350, "tool": "mechanic_kit"},
	"wheel": {"name": "Wheel", "base_price": 180, "tool": "wheel_kit"},
	"suspension": {"name": "Suspension", "base_price": 520, "tool": "mechanic_kit"},
	"steering": {"name": "Steering", "base_price": 460, "tool": "mechanic_kit"}
}

var player_money: int = 5000
var tools: Dictionary = {
	"basic_toolkit": true,
	"mechanic_kit": false,
	"engine_kit": false,
	"wheel_kit": false
}
var components: Dictionary = {}
var orders: Dictionary = {}
var _next_order_id: int = 1

func _ready() -> void:
	_reset_default_components()

func _reset_default_components() -> void:
	components = {
		"engine": {"condition": 100.0, "installed_quality": "new"},
		"body": {"condition": 100.0, "installed_quality": "new"},
		"radiator": {"condition": 100.0, "installed_quality": "new"},
		"gearbox": {"condition": 100.0, "installed_quality": "new"},
		"wheel": {"condition": 100.0, "installed_quality": "new"},
		"suspension": {"condition": 100.0, "installed_quality": "new"},
		"steering": {"condition": 100.0, "installed_quality": "new"}
	}

func get_component_condition(part_id: String) -> float:
	if not components.has(part_id):
		return 0.0
	return clampf(float(components[part_id].get("condition", 0.0)), 0.0, 100.0)

func set_component_condition(part_id: String, condition: float) -> bool:
	if not components.has(part_id):
		return false
	components[part_id]["condition"] = clampf(condition, 0.0, 100.0)
	vehicle_service_changed.emit()
	return true

func diagnose_vehicle() -> Array[Dictionary]:
	var report: Array[Dictionary] = []
	for part_id in components:
		var condition := get_component_condition(String(part_id))
		if condition >= 75.0:
			continue
		var recommendation := "inspect"
		if condition < 25.0:
			recommendation = "major_repair_or_optional_replacement"
		elif condition < 50.0:
			recommendation = "repair_recommended"
		else:
			recommendation = "maintenance"
		report.append({
			"part_id": part_id,
			"name": PARTS[part_id]["name"],
			"condition": condition,
			"recommendation": recommendation,
			"replacement_is_optional": true
		})
	return report

func repair_component(part_id: String, repair_cost: int = 0) -> Dictionary:
	if not components.has(part_id):
		return {"ok": false, "reason": "unknown_part"}
	if repair_cost < 0:
		return {"ok": false, "reason": "invalid_cost"}
	var required_tool: String = PARTS[part_id]["tool"]
	if not bool(tools.get(required_tool, false)):
		return {"ok": false, "reason": "missing_tool", "required_tool": required_tool}
	var condition := get_component_condition(part_id)
	if condition >= 100.0:
		return {"ok": false, "reason": "no_repair_needed"}
	if player_money < repair_cost:
		return {"ok": false, "reason": "insufficient_funds"}
	player_money -= repair_cost
	components[part_id]["condition"] = 100.0
	vehicle_service_changed.emit()
	return {"ok": true, "part_id": part_id, "condition": 100.0}

func order_part(part_id: String, quality: String, shop_distance_m: float) -> Dictionary:
	if not PARTS.has(part_id):
		return {"ok": false, "reason": "unknown_part"}
	if not PART_QUALITY.has(quality):
		return {"ok": false, "reason": "unknown_quality"}
	var price := roundi(float(PARTS[part_id]["base_price"]) * float(PART_QUALITY[quality]["price_factor"]))
	if player_money < price:
		return {"ok": false, "reason": "insufficient_funds", "price": price}
	player_money -= price
	var order_id := _next_order_id
	_next_order_id += 1
	var delivery_seconds := 8.0 + maxf(shop_distance_m, 0.0) / 20.0
	orders[order_id] = {
		"part_id": part_id,
		"quality": quality,
		"price": price,
		"remaining_seconds": delivery_seconds,
		"delivered": false
	}
	vehicle_service_changed.emit()
	return {"ok": true, "order_id": order_id, "price": price, "delivery_seconds": delivery_seconds}

func _process(delta: float) -> void:
	for order_id in orders:
		var order: Dictionary = orders[order_id]
		if bool(order["delivered"]):
			continue
		order["remaining_seconds"] = maxf(0.0, float(order["remaining_seconds"]) - delta)
		if float(order["remaining_seconds"]) <= 0.0:
			order["delivered"] = true
			orders[order_id] = order
			order_delivered.emit(int(order_id), String(order["part_id"]))

func get_order(order_id: int) -> Dictionary:
	if not orders.has(order_id):
		return {}
	return orders[order_id].duplicate(true)

func install_delivered_part(order_id: int) -> Dictionary:
	if not orders.has(order_id):
		return {"ok": false, "reason": "unknown_order"}
	var order: Dictionary = orders[order_id]
	if not bool(order["delivered"]):
		return {"ok": false, "reason": "not_delivered"}
	var part_id: String = String(order["part_id"])
	var required_tool: String = PARTS[part_id]["tool"]
	if not bool(tools.get(required_tool, false)):
		return {"ok": false, "reason": "missing_tool", "required_tool": required_tool}
	var quality: String = String(order["quality"])
	components[part_id] = {
		"condition": float(PART_QUALITY[quality]["condition"]),
		"installed_quality": quality
	}
	orders.erase(order_id)
	vehicle_service_changed.emit()
	return {"ok": true, "part_id": part_id, "quality": quality}

func calculate_push_capacity(vehicle_mass_kg: float, slope_degrees: float, npc_helpers: int = 0) -> Dictionary:
	var mass := maxf(vehicle_mass_kg, 1.0)
	var slope := deg_to_rad(clampf(absf(slope_degrees), 0.0, 45.0))
	var resistance := mass * 9.81 * sin(slope) + mass * 9.81 * 0.035
	var available_force := 350.0 + maxi(npc_helpers, 0) * 300.0
	return {
		"can_push": available_force >= resistance,
		"required_force_n": resistance,
		"available_force_n": available_force,
		"npc_helpers": maxi(npc_helpers, 0)
	}
