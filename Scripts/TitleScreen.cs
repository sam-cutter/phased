using Godot;

public partial class TitleScreen : Control
{
	[Export] private Button _tutorial1Button;
	[Export] private Button _tutorial2Button;
	[Export] private Button _alanButton;
	[Export] private Button _samButton;
	[Export] private Button _exitButton;

	[Export] private PackedScene _tutorial1Scene;
	[Export] private PackedScene _tutorial2Scene;
	[Export] private PackedScene _alanScene;
	[Export] private PackedScene _samScene;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;

		_tutorial1Button.Pressed += () => GetTree().ChangeSceneToPacked(_tutorial1Scene);
		_tutorial2Button.Pressed += () => GetTree().ChangeSceneToPacked(_tutorial2Scene);
		_alanButton.Pressed += () => GetTree().ChangeSceneToPacked(_alanScene);
		_samButton.Pressed += () => GetTree().ChangeSceneToPacked(_samScene);
		_exitButton.Pressed += () => GetTree().Quit();
	}
}
