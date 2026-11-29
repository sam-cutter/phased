using Godot;

public partial class TitleScreen : Control
{
	[Export] private Button _tutorialButton;
	[Export] private Button _level2Button;
	[Export] private Button _alanButton;
	[Export] private Button _exitButton;

	[Export] private PackedScene _tutorialScene;
	[Export] private PackedScene _level2Scene;
	[Export] private PackedScene _alan;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;

		_tutorialButton.Pressed += () => GetTree().ChangeSceneToPacked(_tutorialScene);
		_level2Button.Pressed += () => GetTree().ChangeSceneToPacked(_level2Scene);
		_alanButton.Pressed += () => GetTree().ChangeSceneToPacked(_alan);
		_exitButton.Pressed += () => GetTree().Quit();
	}
}
