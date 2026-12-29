extends Control
class_name VirtualJoystick
## Small touch joystick. Emits a normalized vector in the -1..1 range.

signal value_changed(value: Vector2)

@export var dead_zone: float = 0.12
var value: Vector2 = Vector2.ZERO
var _touch_index: int = -1
var _mouse_active: bool = false
var _knob_offset: Vector2 = Vector2.ZERO

func _ready() -> void:
	custom_minimum_size = Vector2(148, 148)
	mouse_filter = Control.MOUSE_FILTER_STOP
	queue_redraw()

func _gui_input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		if event.pressed and _touch_index == -1:
			_touch_index = event.index
			_update_from_position(event.position)
		elif not event.pressed and event.index == _touch_index:
			_touch_index = -1
			_reset_value()
	elif event is InputEventScreenDrag and event.index == _touch_index:
		_update_from_position(event.position)
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		_mouse_active = event.pressed
		if _mouse_active:
			_update_from_position(event.position)
		else:
			_reset_value()
	elif event is InputEventMouseMotion and _mouse_active:
		_update_from_position(event.position)

func _update_from_position(position: Vector2) -> void:
	var center := size * 0.5
	var radius := minf(size.x, size.y) * 0.38
	_knob_offset = (position - center).limit_length(radius)
	value = _knob_offset / radius
	if value.length() < dead_zone:
		value = Vector2.ZERO
	value_changed.emit(value)
	queue_redraw()

func _reset_value() -> void:
	value = Vector2.ZERO
	_knob_offset = Vector2.ZERO
	value_changed.emit(value)
	queue_redraw()

func _draw() -> void:
	var center := size * 0.5
	var radius := minf(size.x, size.y) * 0.42
	draw_circle(center, radius, Color(0.05, 0.07, 0.1, 0.48))
	draw_arc(center, radius, 0.0, TAU, 48, Color(0.8, 0.86, 0.92, 0.7), 2.0, true)
	draw_circle(center + _knob_offset, radius * 0.43, Color(0.72, 0.82, 0.92, 0.82))
