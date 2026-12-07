using System;
using System.Collections.Generic;

public static class EventLibrary
{
	public static List<GameEvent> Events = new()
	{ //Used claude to generate some events, they lowk make no sense
	//I will need to add more and edit them to fit the game better
		new GameEvent("You received a car as a birthday gift, but you don't want it.",
            new EventOption("Sell it", "You sold the car for £4,000.", oneOffAmount: 4000),
            new EventOption("Rent it out", "You rent the car out for £900 a year.", yearlyAmount: 900),
            new EventOption("Refuse it", "You turned the car down.")),

        new GameEvent("A friend offers you a side job.",
            new EventOption("Accept it", "You took the side job: +£3,000 a year.", yearlyAmount: 3000),
            new EventOption("Ask for cash upfront", "You took £1,000 cash instead.", oneOffAmount: 1000),
            new EventOption("Decline", "You said no thanks.")),

        new GameEvent("You break your leg.",
            new EventOption("Private treatment", "You paid £2,000 for private treatment.", oneOffAmount: -2000),
            new EventOption("Physio plan", "You started a physio plan: -£300 a year.", yearlyAmount: -300),
            new EventOption("Tough it out", "You powered through it.")),

        new GameEvent("You find a wallet containing £500.",
            new EventOption("Keep it", "You kept the £500.", oneOffAmount: 500),
            new EventOption("Hand it in", "The owner gave you a £100 reward.", oneOffAmount: 100),
            new EventOption("Ignore it", "You walked past it.")),

        new GameEvent("A coworker pitches you a business investment.",
            new EventOption("Invest £2,000", "You invested £2,000 and now earn £400 a year.", oneOffAmount: -2000, yearlyAmount: 400),
            new EventOption("Join the gym instead", "You joined a gym: -£400 a year.", yearlyAmount: -400),
            new EventOption("Pass", "You kept your money."))
    };
	public static GameEvent GetRandom() => Events[Random.Shared.Next(Events.Count)];
}