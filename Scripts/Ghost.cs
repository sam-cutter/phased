using Godot;
using System.Collections.Generic;

public partial class Ghost : CharacterBody3D
{
	[Export] private Torch _torch;
	public LoopManager _loopManager;

	private uint _collisionLayer = 1u;
	
	private List<PlayerSnapshot> _snapshots;
	private int _snapshotIndex;
	private Vector3 _scareStart;
	private Vector3 _scareTarget;

	public void BeginScare(Player player)
	{
		// Approach along the actual replay-to-player direction, staying on the floor.
		_scareStart = GlobalPosition;
		Vector3 toPlayer = player.GlobalPosition - _scareStart;
		toPlayer.Y = 0;
		float distance = toPlayer.Length();
		float travel = Mathf.Clamp(distance - 2.0f, 0, 3.5f);
		_scareTarget = _scareStart + toPlayer.Normalized() * travel;
		UpdateScare(player.ViewCamera, 0);
	}

	public void UpdateScare(Camera3D camera, float elapsed)
	{
		// Give the player a moment to register it, then visibly accelerate closer.
		float progress = Mathf.Clamp((elapsed - 0.10f) / 0.75f, 0, 1);
		float eased = progress * progress * (3 - 2 * progress);
		GlobalPosition = _scareStart.Lerp(_scareTarget, eased);
		Vector3 facingTarget = camera.GlobalPosition;
		facingTarget.Y = GlobalPosition.Y;
		if (GlobalPosition.DistanceSquaredTo(facingTarget) > 0.001f)
			LookAt(facingTarget, Vector3.Up);
		if (_torch.GlobalPosition.DistanceSquaredTo(camera.GlobalPosition) > 0.001f)
			_torch.LookAt(camera.GlobalPosition, Vector3.Up);
	}

	public void StartReplay(List<PlayerSnapshot> snapshots)
	{
		_snapshots = snapshots;
		_snapshotIndex = 0;
		if (_snapshots.Count > 0)
		{
			ApplySnapshot(_snapshots[0]);
		}
	}

	public void ApplySnapshot(PlayerSnapshot snapshot)
	{
		GlobalPosition = snapshot.Position;
		GlobalRotation = new(0, snapshot.Yaw, 0);
		_torch.GlobalRotation = snapshot.TorchRotation.GetEuler();
	}

	public bool CanSee(Player player) {
		Vector3 toPlayer = player.GlobalPosition - _torch.GlobalPosition;

		if (toPlayer.Length() > _torch.Light.SpotRange) return false;

		Vector3 forward = -GlobalTransform.Basis.Z.Normalized();

		if (forward.Dot(toPlayer.Normalized()) < Mathf.Cos(Mathf.DegToRad(_torch.Light.SpotAngle / 2))) return false;

		PhysicsDirectSpaceState3D state = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(_torch.GlobalPosition, player.GlobalPosition, _collisionLayer);

		return state.IntersectRay(query).Count == 0;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_loopManager?._isCaught == true) return;

		if (_snapshots == null || _snapshotIndex >= _snapshots.Count) return;

		ApplySnapshot(_snapshots[_snapshotIndex]);
		_snapshotIndex++;
	}
}
