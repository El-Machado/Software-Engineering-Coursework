using Godot;
using System;
using System.Collections.Generic;
// Used to represent sources of income/expenses
// and a way to add more sources to the player state
public class CashFlow
{
	public string Name;
	public int YearlyAmount;

	public CashFlow(string name, int yearlyAmount) //can perhaps add tags for different types of expenses or income sources
	{											   //like cars, houses, jobs, etc. to make it easier to categorize and manage them
		Name = name;
		YearlyAmount = yearlyAmount;
	}
}

// Represents the state of the player, including their name, age, money, and income sources.
public class PlayerState
{
	public string Name {get; set; } = "";
	public int Age {get; private set; }
	public int Money {get; private set; }
	public bool AllowDebt {get; set; } = true;
	public int YearsInDebt {get; private set; } = 0;

	public List<CashFlow> CashFlows {get;} = new();

	//balance after change, the change itself and why it happened
	public event Action<int, int, string> OnMoneyChanged;
	public event Action<int> OnAgeChanged;
	public event Action<GameEvent> EventTriggered;
	public double EventChance {get; set;} = 0.5; // 50% chance of an event each year for now, can be adjusted later for difficulty or player choices
	public PlayerState(int startingMoney = 0)
	{
		Money = startingMoney;
	}
//Methods to manage the player's money, age, and income sources.
	public bool CanAfford(int amount) => AllowDebt || Money >= amount;

	public void Earn(int amount, string reason)
	{
		Money += amount;
		OnMoneyChanged?.Invoke(Money, amount, reason);
	}
	public bool TrySpend(int amount, string reason)
	{
		if (!CanAfford(amount))
			return false;

		Money -= amount;
		OnMoneyChanged?.Invoke(Money, -amount, reason);
		return true;
	}
	public void AdvanceYear()
	{
		if (YearsInDebt >= 5)
		{
			// Game over logic can be implemented here
			GD.Print("Game Over: You have been in debt for 5 years.");
			return;
		}
		Age++;
		OnAgeChanged?.Invoke(Age);
		foreach (var cashFlow in CashFlows)
		{
			if (cashFlow.YearlyAmount < 0){
				Earn(cashFlow.YearlyAmount, $"Expense from {cashFlow.Name}");}
			else{
				Earn(cashFlow.YearlyAmount, $"Income from {cashFlow.Name}");}
		}
		if (Money < 0)
		{
			YearsInDebt++;
		}
		else
		{
			YearsInDebt = 0;
		}
		// Check for random events
		if (Random.Shared.NextDouble() < EventChance) 
		{
			EventTriggered?.Invoke(EventLibrary.GetRandom());
		}
	}
	public void ApplyOption(EventOption option)
	{
		if (option.OneOffAmount != 0)
			Earn(option.OneOffAmount, option.Label);

		if (option.YearlyAmount != 0)
			CashFlows.Add(new CashFlow(option.Label, option.YearlyAmount));
	}
	public static string FormatMoney(int amount)
	{
		string sign = amount < 0 ? "-" : "";
		return $"{sign}£{Math.Abs(amount):N0}";	}
}



