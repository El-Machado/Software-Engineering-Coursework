using Godot;

public partial class EventPopup : ColorRect
{
    [Export] public MainTextManager TextManager;
    [Export] public RichTextLabel PromptLabel;
    [Export] public VBoxContainer ButtonBox;

    private PlayerState _player;

    public override void _Ready()
    {
        _player = GetNode<GameState>("/root/GameState").Player;
        _player.EventTriggered += OnEventTriggered;
    }

    public override void _ExitTree()
    {
        _player.EventTriggered -= OnEventTriggered;
    }

    private void OnEventTriggered(GameEvent gameEvent)
    {
		Visible = true;
		PromptLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		PromptLabel.CustomMinimumSize = new Vector2(230, 0);
		PromptLabel.Text = gameEvent.Prompt;
		PromptLabel.ResetSize();
        PromptLabel.Text = gameEvent.Prompt;

        foreach (Node child in ButtonBox.GetChildren())
            child.QueueFree();

        foreach (var option in gameEvent.Options)
        {
            var button = new Button
            {
                Text = option.Label,
                CustomMinimumSize = new Vector2(0, 100)
            };
            button.AddThemeFontSizeOverride("font_size", 32);
            button.Pressed += () => Choose(option);
            ButtonBox.AddChild(button);
        }
    }

    private void Choose(EventOption option)
    {
        _player.ApplyOption(option);
        TextManager?.speak(option.ResultText);
        Visible = false;
    }
}