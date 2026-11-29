using Godot;

public partial class Level : Node3D
{
public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}
}
