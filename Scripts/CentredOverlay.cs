using Godot;

public partial class CentredOverlay : CanvasLayer
{
	[Export] public bool StartVisible = false;
	[Export] public string label = "";
	
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		Visible = StartVisible;
		GetNode<Label>("CenterContainer/PanelContainer/VBoxContainer/Label").Text = label;
		GetNode<Button>("CenterContainer/PanelContainer/VBoxContainer/Button").Pressed += () =>
		{
			GetTree().Paused = false;
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, "res://Scenes/title_screen.tscn");
		};
		if (StartVisible) SetOpen(true);
	}
	
	public void SetOpen(bool open)
	{
		Visible = open;
		GetTree().Paused = open;
		Input.MouseMode = open ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
		if (open) GetNode<Button>("CenterContainer/PanelContainer/VBoxContainer/Button").GrabFocus();
	}
}
