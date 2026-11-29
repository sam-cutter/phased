using Godot;
using System.Collections.Generic;

public partial class Ghost : CharacterBody3D
{
	[Export] private Node3D _torch;
	private List<PlayerSnapshot> _snapshots;
	private int _snapshotIndex;

	public void StartReplay(List<PlayerSnapshot> snapshots)
	{
		_snapshots = snapshots;
		_snapshotIndex = 0;
	}

	public void ApplySnapshot(PlayerSnapshot snapshot)
	{
		GlobalPosition = snapshot.Position;
		GlobalRotation = new(0, snapshot.Yaw, 0);
		_torch.GlobalRotation = snapshot.TorchRotation.GetEuler();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_snapshots == null || _snapshotIndex >= _snapshots.Count) return;

		ApplySnapshot(_snapshots[_snapshotIndex]);
		_snapshotIndex++;
	}
}
