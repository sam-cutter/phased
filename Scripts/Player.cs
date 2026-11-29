using Godot;

public partial class Player : CharacterBody3D
{
	[Export] private float _speed = 5.0f;
	[Export] private float _acceleration = 40f;
	[Export] private float _deceleration = 30f;

	[Export] private float _horizontalSensitivity = 0.003f;
	[Export] private float _verticalSensitivity = 0.003f;

	[Export] private Camera3D _camera;

	[Export] private Node3D _torch;
	[Export] private float _torchAimDistance = 10f;

	[Export] private float _bobFrequency = 3.5f;
	[Export] private float _bobAmplitude = 0.03f;
	private double _bobTime = 0;
	public LoopManager _loopManager;
	public Camera3D ViewCamera => _camera;

	public void FocusCaughtGhost(Vector3 ghostPosition, double delta)
	{
		Vector3 target = ghostPosition + Vector3.Up * 0.5f;
		Vector3 direction = target - _camera.GlobalPosition;
		if (direction.LengthSquared() < 0.001f) return;
		// Turn toward the real ghost instead of relocating it in front of the lens.
		if (Mathf.Abs(direction.Normalized().Dot(Vector3.Up)) < 0.999f)
		{
			Quaternion facing = Basis.LookingAt(direction, Vector3.Up).GetRotationQuaternion();
			Quaternion current = _camera.GlobalBasis.GetRotationQuaternion();
			_camera.GlobalBasis = new Basis(current.Slerp(facing, 1 - Mathf.Exp(-8 * (float)delta)));
		}
		if (_torch.GlobalPosition.DistanceSquaredTo(target) > 0.001f)
			_torch.LookAt(target, Vector3.Up);
	}

	public void ResetForRespawn(Vector3 position, float yaw)
	{
		Velocity = Vector3.Zero;
		GlobalPosition = position;
		GlobalRotation = new(0, yaw, 0);
		_camera.Rotation = new(0, 0, 0);
	}

	public PlayerSnapshot TakeSnapshot() => new(GlobalPosition, GlobalRotation.Y, _camera.Rotation.X, _torch.GlobalTransform.Basis.GetRotationQuaternion());

	public bool InputLocked { get; private set; }
	public void LockInput()
	{
		InputLocked = true;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_loopManager?._isCaught == true) return;

		Vector2 input = InputLocked ? Vector2.Zero : Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = new(input.X, 0, input.Y);

		// The velocity we would move at if the key presses translated directly into velocity changes
		Vector3 targetVelocity = GlobalTransform.Basis * direction * _speed;

		float rate = input.Length() == 0 ? _deceleration : _acceleration;

		// Approach that target velocity at a rate (acceleration rate if keys are being pressed, deceleration rate if keys are not being pressed)
		Velocity = Velocity.MoveToward(targetVelocity, rate * (float)delta);

		MoveAndSlide();

		_torch.LookAt(_camera.GlobalPosition - _camera.GlobalTransform.Basis.Z * _torchAimDistance);

		_bobTime += delta * Velocity.Length();
		float bobHorizontalDisplacement = (float)Mathf.Sin(_bobTime * _bobFrequency / 2) * (_bobAmplitude * Velocity.Length() / _speed);
		float bobVerticalDisplacement = (float)Mathf.Sin(_bobTime * _bobFrequency) * (_bobAmplitude * Velocity.Length() / _speed);

		_camera.Position = new Vector3(bobHorizontalDisplacement, 0.7f + bobVerticalDisplacement, 0);
	}

	public override void _Input(InputEvent @event)
	{
		if (_loopManager?._isCaught == true) return;

		if (InputLocked) return;
		if (@event is InputEventMouseMotion motion)
		{
			// Rotate the entire `Player` node
			RotateY(-motion.Relative.X * _horizontalSensitivity);

			// Rotate the camera and clamp so that the player can't look too far up or down
			_camera.RotateX(-motion.Relative.Y * _verticalSensitivity);
			_camera.Rotation = new(Mathf.Clamp(_camera.Rotation.X, Mathf.DegToRad(-85), Mathf.DegToRad(85)), 0, 0);
		}
	}
}

public readonly struct PlayerSnapshot(Vector3 position, float yaw, float pitch, Quaternion torchRotation)
{
	// The position of the player
	public readonly Vector3 Position = position;

	// The yaw of the player body
	public readonly float Yaw = yaw;

	// The pitch of the camera
	public readonly float Pitch = pitch;

	// The global angle of the torch
	public readonly Quaternion TorchRotation = torchRotation;
}
