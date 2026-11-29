using Godot;

public partial class TitleScreen : Control
{
	[Export] private Button _tutorialButton;
	[Export] private Button _hauntedHouseButton;
	[Export] private Button _exitButton;

	[Export] private PackedScene _tutorialScene;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;

		_tutorialButton.Pressed += () => GetTree().ChangeSceneToPacked(_tutorialScene);
		_exitButton.Pressed += () => GetTree().Quit();
	}
}
