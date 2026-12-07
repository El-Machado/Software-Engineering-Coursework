using Godot;
public partial class MoneyLabel : Label
{
	// Called when the node enters the scene tree for the first time.
	private PlayerState _player;
	public override void _Ready()
	{
		_player = GetNode<GameState>("/root/GameState").Player;
		_player.OnMoneyChanged += MoneyChanged;
		Text = PlayerState.FormatMoney(_player.Money);
	}

	public override void _ExitTree()
	{
		_player.OnMoneyChanged -= MoneyChanged;
	}
	private void MoneyChanged(int balance, int change, string reason)
	{
		Text = PlayerState.FormatMoney(balance);
	}
	
}
