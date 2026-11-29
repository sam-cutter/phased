using Godot;

public partial class PauseScreen : CanvasLayer
{
	[Export] private Button _resumeButton;
	[Export] private Button _restartButton;
	[Export] private Button _titleScreenButton;

	[Export] private PackedScene _titleScreen;

	[Export] private LoopManager _loopManager;

	public override void _Ready()
	{
		_resumeButton.Pressed += () => SetPaused(false);
		_restartButton.Pressed += () => _loopManager.RestartCurrentLoop();
		_titleScreenButton.Pressed += () => GetTree().ChangeSceneToPacked(_titleScreen);
	}

	public void SetPaused(bool paused)
	{
		GetTree().Paused = paused;
		Visible = paused;
		Input.MouseMode = paused ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
		{
			GetViewport().SetInputAsHandled();
			SetPaused(true);
		}
	}
}
