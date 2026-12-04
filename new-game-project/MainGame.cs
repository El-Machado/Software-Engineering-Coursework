using Godot;
using System;

public partial class MainGame : Control
{
	public float salary = 0;
	public int age = 0;
	public float money = 0;
	[Export] public float startingSalary;
	[Export] public float startingMoney;
	[Export] public Label moneyLabel;
	public string PlayerName;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		salary = startingSalary;
		money = startingMoney;
		moneyLabel.Text = "£" + money;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public void moneyUp(float cash)
	{
		money += cash;
		moneyLabel.Text = "£" + money;
	}
	public void recieveSalary(float portion)
	{
		money += salary * portion;
		moneyLabel.Text = "£" + money;

	}
}
