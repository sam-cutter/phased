using Godot;

public partial class CentredOverlay : CanvasLayer
{
	[Export] public bool StartVisible = false;
	[Export] public string label = "";
	[Export] public Color LabelColor = Colors.White;
	
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		Visible = StartVisible;
		var message = GetNode<Label>("CenterContainer/PanelContainer/VBoxContainer/Label");
		message.Text = label;
		message.AddThemeColorOverride("font_color", LabelColor);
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
