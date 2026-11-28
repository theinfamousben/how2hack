const SPEED = 1000.0
const JUMP_VELOCITY = -400.0

func set_gravity(delta: float, host: CharacterBody2D) -> Vector2:
	if not host.is_on_floor():
		return host.get_gravity() * delta
	return Vector2.ZERO
	
func get_jump_vel() -> float:
	return JUMP_VELOCITY

func get_speed() -> float:
	return SPEED
