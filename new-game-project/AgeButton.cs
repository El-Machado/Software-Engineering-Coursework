using Godot;
using System;
using System.ComponentModel;
public partial class AgeButton : Button
{
	[Export] public Label label;
	[Export] public MainTextManager MainTextManager;
	private PlayerState _player;
	public override void _Ready()
	{
		_player = GetNode<GameState>("/root/GameState").Player;
		_player.OnAgeChanged += AgeChanged;
		Pressed += OnPressed;                  // runs OnPressed when tapped
		label.Text = $"Age {_player.Age}";
}

	private void OnPressed()
	{
		_player.AdvanceYear();
	}

	// Called when the node exits the scene tree to remove the event listener, 
	// not super important but good practice to avoid memory leaks
	public override void _ExitTree()
	{
		_player.OnAgeChanged -= AgeChanged;
	}
	private void AgeChanged(int newAge)
	{
		label.Text = $"Age {newAge}";
		MainTextManager.AgeUp();
	}
}
