using Godot;
using GodotPlugins.Game;
using System;
using System.ComponentModel;

public partial class ActionsMenu : MenuButton
{
	[Export] public MainGame MainGame;
	[Export] public MainTextManager MainTextManager;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetPopup().IdPressed += OnItemPressed;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public void OnItemPressed(long id)
	{
		switch (id)
		{
			case 0: MainGame.moneyUp(500); MainTextManager.speak("you begged and got £500"); break;
			case 1: MainGame.moneyUp(-1000); MainGame.salary += 200; MainTextManager.speak("you invested £1000"); break;
		}
	}
}
