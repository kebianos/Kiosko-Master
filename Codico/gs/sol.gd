extends Node3D

@onready var sol: DirectionalLight3D = $Sol
@onready var luna: DirectionalLight3D = $Luna
@onready var ambiente: Environment = $WorldEnvironment.environment

func _ready() -> void:
	ambiente.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	ambiente.ambient_light_color = Color(0.35, 0.45, 0.75)
	ambiente.ambient_light_energy = 0.15

	sol.light_energy = 0.0
	luna.light_color = Color(0.55, 0.70, 1.0)
	luna.light_energy = 0.15
