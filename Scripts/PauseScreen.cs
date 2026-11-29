using Godot;

public partial class PauseScreen : CanvasLayer
{
	[Export] private Button _resumeButton;
	[Export] private Button _restartButton;
	[Export] private Button _titleScreenButton;

	[Export(PropertyHint.File, "*.tscn")] private string _titleScreenPath = "res://Scenes/title_screen.tscn";

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		SetPaused(false);
		_resumeButton.Pressed += () => SetPaused(false);
		_restartButton.Pressed += () =>
		{
			SetPaused(false);
			GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
		};
		_titleScreenButton.Pressed += () =>
		{
			SetPaused(false);
			Input.MouseMode = Input.MouseModeEnum.Visible;
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, _titleScreenPath);
		};
	}

	public void SetPaused(bool paused)
	{
		GetTree().Paused = paused;
		Visible = paused;
		Input.MouseMode = paused ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
		if (paused) _resumeButton.GrabFocus();
		else GetViewport().GuiReleaseFocus();
	}

	public override void _Input(InputEvent @event)
	{
		// Another screen, such as success, owns the paused state.
		if (GetTree().Paused && !Visible) return;

		if (@event.IsActionPressed("ui_cancel"))
		{
			GetViewport().SetInputAsHandled();
			SetPaused(!GetTree().Paused);
		}
	}
}
