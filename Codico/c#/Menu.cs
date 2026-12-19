
using Godot;

public partial class Menu : Control
{
	private Button Play;
	private Button Options;
	private Button Exit;

	public override void _Ready()
	{
		Play = GetNode<Button>("CenterContainer/VBoxContainer/Play");
		Options = GetNode<Button>("CenterContainer/VBoxContainer/Options");
		Exit = GetNode<Button>("CenterContainer/VBoxContainer/Exit");

		Play.Pressed += OnPlayPressed;
		Options.Pressed += OnOptionsPressed;
		Exit.Pressed += OnExitPressed;
	}

	private void OnPlayPressed()
	{
		GetTree().ChangeSceneToFile("res://escenas/game.tscn");
	}

	private void OnOptionsPressed()
	{
		GD.Print("Abriendo opciones...");
	}

	private void OnExitPressed()
	{
		GetTree().Quit();
	}
}
