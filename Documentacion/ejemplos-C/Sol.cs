using Godot;
using System;

public partial class CicloSol : DirectionalLight3D
{
	// Velocidad de rotación en grados por segundo
	[Export]
	public float VelocidadRotacion { get; set; } = 5.0f;

	public override void _Process(double delta)
	{
		// Convierte grados a radianes y aplica la rotación en el eje X
		float radianes = Mathf.DegToRad(VelocidadRotacion * (float)delta);
		RotateX(radianes);
	}
}
