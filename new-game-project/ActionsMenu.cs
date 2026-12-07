using Godot;
using GodotPlugins.Game;
using System;
using System.ComponentModel;

public partial class ActionsMenu : MenuButton
{
	[Export] public MainTextManager MainTextManager;
	private PlayerState _player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player = GetNode<GameState>("/root/GameState").Player;
		GetPopup().IdPressed += OnItemPressed;
		var popup = GetPopup();
		popup.AddThemeFontSizeOverride("font_size", 50);

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public void OnItemPressed(long id)
	{
		switch (id)
		{
			case 0: 
				_player.Earn(500, "Begging");
				MainTextManager.speak("you begged for £500");
				break;
			case 1: 
				if (_player.TrySpend(1000, "Investment"))
				{
					_player.CashFlows.Add(new CashFlow("Investment", 200));
					MainTextManager.speak("you invested £1000");
					
				}
				else
				{
					MainTextManager.speak("You can't afford to invest £1000");
				}
				break;
			default:
			{
				break;
			}

		}
	}
}
