using Godot;

public partial class Goal : Area3D
{
	[Export] public CentredOverlay Overlay;

	private bool _reached;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (_reached || body is not Player player) return;
		_reached = true;

		player.LockInput();
		Overlay?.SetVisible(true);
	}
}
