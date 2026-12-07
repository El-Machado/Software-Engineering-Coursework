using Godot;
using System;

public partial class GameState : Node
{
	public PlayerState Player { get; private set; } = new PlayerState();
	public void NewGame()
	{
		Player = new PlayerState();
	}
}

