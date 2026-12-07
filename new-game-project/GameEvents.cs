// Represents an option in a game event, including the label, result text, and any financial impact.
public class EventOption
{
	public string Label;
	public string ResultText;
	public int OneOffAmount;
	public int YearlyAmount;

	public EventOption(string label, string resultText, int oneOffAmount = 0, int yearlyAmount = 0)
	{
		Label = label;
		ResultText = resultText;
		OneOffAmount = oneOffAmount;
		YearlyAmount = yearlyAmount;
	}
}
// Represents a game event with a prompt and multiple options for the player to choose from.
public class GameEvent
{
	public string Prompt;
	public EventOption[] Options;
	public GameEvent(string prompt, params EventOption[] options)
	{
		Prompt = prompt;
		Options = options;
	}
}