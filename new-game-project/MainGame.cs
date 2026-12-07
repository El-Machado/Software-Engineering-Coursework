using Godot;

public partial class MainGame : Control
{
	//Changed to int from float to avoid floating point errors in money calculations
	[Export] public int startingSalary;
	[Export] public int startingMoney;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var player = GetNode<GameState>("/root/GameState").Player;
		player.Earn(startingMoney, "Starting Money");
		player.CashFlows.Add(new CashFlow("Salary", startingSalary));
	}
}
