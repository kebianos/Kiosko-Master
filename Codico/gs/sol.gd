extends DirectionalLight3D

# Velocidad de rotación en grados por segundo (ej. 5.0 es un ciclo rápido para probar)
@export var velocidad_rotacion: float = 5.0

func _process(delta: float) -> void:
	# Rota la luz en el eje X local para simular el paso del sol
	rotate_x(deg_to_rad(velocidad_rotacion * delta))
