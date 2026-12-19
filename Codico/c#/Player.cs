using Godot;
using System;

public partial class Player : Area2D
{
	[Export]
	public int Speed { get; set; } = 400; // Velocidad (píxeles/seg).

	public Vector2 ScreenSize; // Tamaño de la ventana del juego.

	// Destino tocado con el dedo. El "?" significa que puede ser null (= no hay destino).
	private Vector2? _target;

	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
	}

	// _Input se llama cada vez que ocurre un evento de entrada (tacto incluido).
	public override void _Input(InputEvent @event)
	{
		// Dedo que toca la pantalla: guardamos dónde.
		if (@event is InputEventScreenTouch touch && touch.Pressed)
		{
			_target = touch.Position;
		}
		// Dedo que se arrastra: actualizamos el destino para que lo siga.
		else if (@event is InputEventScreenDrag drag)
		{
			_target = drag.Position;
		}
	}

	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero;

		// Teclado (igual que el tuyo)
		if (Input.IsActionPressed("move_right")) velocity.X += 1;
		if (Input.IsActionPressed("move_left"))  velocity.X -= 1;
		if (Input.IsActionPressed("move_down"))  velocity.Y += 1;
		if (Input.IsActionPressed("arriba"))     velocity.Y -= 1;

		// Tacto: solo si no hay teclas pulsadas, caminamos hacia el destino.
		if (velocity == Vector2.Zero && _target.HasValue)
		{
			var toTarget = _target.Value - Position; // Vector desde el jugador al destino
			if (toTarget.Length() > 10)  // Más de 10 px: seguimos caminando
				velocity = toTarget;
			else
				_target = null;          // Ya llegamos: borramos el destino
		}

		var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
			animatedSprite2D.Play();
		}
		else
		{
			animatedSprite2D.Stop();
		}

		// LO QUE FALTABA: aplicar la velocidad a la posición y no salirse de la pantalla.
		Position += velocity * (float)delta;
		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, ScreenSize.X),
			Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}
}
