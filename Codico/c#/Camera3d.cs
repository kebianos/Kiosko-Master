using Godot;
using System;

public partial class Camera3d : Camera3D
{
	[Export]
	public float VelocidadMovimiento { get; set; } = 10.0f;

	[Export]
	public float MultiplicadorCorrer { get; set; } = 2.5f;

	[Export]
	public float SensibilidadMouse { get; set; } = 0.003f;

	private float _rotacionX = 0.0f;
	private float _rotacionY = 0.0f;

	public override void _Ready()
	{
		// Captura y oculta el cursor en el centro de la pantalla al iniciar
		Input.MouseMode = Input.MouseModeEnum.Captured;
		
		// Guarda la rotación inicial de la cámara
		_rotacionX = Rotation.X;
		_rotacionY = Rotation.Y;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		// Rotación con el movimiento del mouse
		if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			_rotacionY -= mouseMotion.Relative.X * SensibilidadMouse;
			_rotacionX -= mouseMotion.Relative.Y * SensibilidadMouse;

			// Limita mirar arriba/abajo a 90 grados para evitar que la cámara dé vueltas invertidas
			_rotacionX = Mathf.Clamp(_rotacionX, Mathf.DegToRad(-89.0f), Mathf.DegToRad(89.0f));

			Rotation = new Vector3(_rotacionX, _rotacionY, 0.0f);
		}

		// Presionar ESC para liberar el mouse (y clic izquierdo para volver a capturarlo)
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.Escape)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		else if (@event is InputEventMouseButton mouseButton && mouseButton.Pressed && mouseButton.ButtonIndex == MouseButton.Left)
		{
			if (Input.MouseMode == Input.MouseModeEnum.Visible)
			{
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}
		}
	}

	public override void _Process(double delta)
	{
		Vector3 direccion = Vector3.Zero;

		// Movimiento adelante / atrás / izquierda / derecha
		if (Input.IsPhysicalKeyPressed(Key.W)) direccion -= Transform.Basis.Z;
		if (Input.IsPhysicalKeyPressed(Key.S)) direccion += Transform.Basis.Z;
		if (Input.IsPhysicalKeyPressed(Key.A)) direccion -= Transform.Basis.X;
		if (Input.IsPhysicalKeyPressed(Key.D)) direccion += Transform.Basis.X;

		// Subir y bajar (E para subir, Q para bajar)
		if (Input.IsPhysicalKeyPressed(Key.E)) direccion += Vector3.Up;
		if (Input.IsPhysicalKeyPressed(Key.Q)) direccion -= Vector3.Up;

		// Normaliza el vector para no ir más rápido al moverse en diagonal
		if (direccion != Vector3.Zero)
		{
			direccion = direccion.Normalized();
		}

		// Acelerar si se mantiene presionado Shift
		float velocidadActual = VelocidadMovimiento;
		if (Input.IsPhysicalKeyPressed(Key.Shift))
		{
			velocidadActual *= MultiplicadorCorrer;
		}

		// Aplicar el movimiento
		Position += direccion * velocidadActual * (float)delta;
	}
}
