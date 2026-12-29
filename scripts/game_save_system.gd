extends Node
## Small versioned JSON save file for the single active career.

const SAVE_PATH := "user://autolife_save.json"
const SAVE_VERSION := 1

func save_game(data: Dictionary) -> bool:
	var payload := {
		"version": SAVE_VERSION,
		"saved_at_unix": int(Time.get_unix_time_from_system()),
		"game": data
	}
	var file := FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if file == null:
		push_error("Unable to open save file for writing: %s" % FileAccess.get_open_error())
		return false
	file.store_string(JSON.stringify(payload, "\t"))
	file.flush()
	return file.get_error() == OK

func load_game() -> Dictionary:
	if not FileAccess.file_exists(SAVE_PATH):
		return {}
	var file := FileAccess.open(SAVE_PATH, FileAccess.READ)
	if file == null:
		push_error("Unable to open save file for reading: %s" % FileAccess.get_open_error())
		return {}
	var parsed: Variant = JSON.parse_string(file.get_as_text())
	if not parsed is Dictionary:
		push_warning("Save file is invalid JSON; starting a new session.")
		return {}
	if int(parsed.get("version", -1)) != SAVE_VERSION:
		push_warning("Save version is not supported; starting a new session.")
		return {}
	var game_data: Variant = parsed.get("game", {})
	return game_data if game_data is Dictionary else {}
