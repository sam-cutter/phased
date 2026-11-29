using Godot;

public partial class Torch : Node3D
{
	[Export] public SpotLight3D Light {get; private set; }
}
