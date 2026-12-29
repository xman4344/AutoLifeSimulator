extends Node
## Simplified, tunable automatic powertrain for the classic W123 prototype.
## This is a gameplay model, not a homologated reconstruction of a specific engine.

const FORWARD_RATIOS: Array[float] = [3.90, 2.30, 1.40, 1.00]
const REVERSE_RATIO: float = 3.70
const FINAL_DRIVE: float = 3.58
const IDLE_RPM: float = 780.0
const REDLINE_RPM: float = 5600.0
const UPSHIFT_RPM: float = 4300.0
const DOWNSHIFT_RPM: float = 1550.0
const MAX_ENGINE_FORCE: float = 4600.0
const MAX_BRAKE_FORCE: float = 52.0
const MAX_REVERSE_FORCE: float = 2100.0

var gear_index: int = 0
var engine_rpm: float = IDLE_RPM
var shift_lock: float = 0.0
var reverse_selected: bool = false

func calculate_engine_force(speed_mps: float, throttle: float, brake: float, delta: float) -> float:
	shift_lock = maxf(0.0, shift_lock - delta)
	var speed_kmh := speed_mps * 3.6

	if brake > 0.12 and speed_kmh < 1.8 and throttle < 0.08:
		reverse_selected = true
	elif throttle > 0.08:
		reverse_selected = false

	if reverse_selected:
		engine_rpm = lerpf(engine_rpm, IDLE_RPM + throttle * 2300.0, clampf(delta * 5.0, 0.0, 1.0))
		return -throttle * MAX_REVERSE_FORCE

	var ratio: float = FORWARD_RATIOS[gear_index] * FINAL_DRIVE
	var wheel_rpm := speed_mps / (2.0 * PI * 0.38) * 60.0
	var target_rpm := maxf(IDLE_RPM, wheel_rpm * ratio)
	if speed_kmh < 2.0:
		target_rpm = IDLE_RPM + throttle * 850.0
	engine_rpm = lerpf(engine_rpm, minf(target_rpm, REDLINE_RPM), clampf(delta * 4.5, 0.0, 1.0))

	if shift_lock <= 0.0:
		if engine_rpm > UPSHIFT_RPM and gear_index < FORWARD_RATIOS.size() - 1:
			gear_index += 1
			shift_lock = 0.42
		elif engine_rpm < DOWNSHIFT_RPM and gear_index > 0 and speed_kmh > 12.0:
			gear_index -= 1
			shift_lock = 0.35

	var torque_factor := 1.0
	if engine_rpm > 4200.0:
		torque_factor = lerpf(1.0, 0.72, clampf((engine_rpm - 4200.0) / 1400.0, 0.0, 1.0))
	return throttle * MAX_ENGINE_FORCE * torque_factor * (FORWARD_RATIOS[gear_index] / FORWARD_RATIOS[0]) * 1.8

func calculate_brake_force(brake_input: float) -> float:
	return clampf(brake_input, 0.0, 1.0) * MAX_BRAKE_FORCE

func get_gear_label() -> String:
	return "R" if reverse_selected else "D%d" % (gear_index + 1)
