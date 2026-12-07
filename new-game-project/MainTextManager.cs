using Godot;
using System;

public partial class MainTextManager : BoxContainer
{
	private PlayerState _player;
	public override void _Ready()
	{
		_player = GetNode<GameState>("/root/GameState").Player;
	}
	public void AgeUp()
	{
		speak($"{_player.Name} is now {_player.Age} years old");
	}
	public void speak(string message)
	{
		var label = new Label();
		label.Text = message;
		label.AddThemeColorOverride("font_color", Colors.Black);
		label.AddThemeFontSizeOverride("font_size", 48);

		AddChild(label);
	}
}
