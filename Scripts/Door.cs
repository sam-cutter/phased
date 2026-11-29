using Godot;

[GlobalClass]
public partial class Door : Node3D
{
	[Export] public bool StartOpen = false;

	public bool IsOpen { get; private set; }

	public override void _Ready()
	{
		SetOpen(StartOpen);
	}

	public void Open()  => SetOpen(true);
	public void Close() => SetOpen(false);

	public void SetOpen(bool open)
	{
		IsOpen = open;
		Visible = open;
	}
}
