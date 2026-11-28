using System.Collections.Generic;
using Godot;

public partial class Player : CharacterBody3D
{
	[Export] private float _speed = 5.0f;
	[Export] private float _acceleration = 40f;
	[Export] private float _deceleration = 30f;

	[Export] private float _horizontalSensitivity = 0.003f;
	[Export] private float _verticalSensitivity = 0.003f;

	[Export] private Camera3D _camera;

	// Publicly accessible, will be read by the loop manager, can't be written to
	public IReadOnlyList<PlayerSnapshot> History => _history;

	// Internally managed history, can be written to
	private readonly List<PlayerSnapshot> _history = [];

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = new(input.X, 0, input.Y);

		// The velocity we would move at if the key presses translated directly into velocity changes
		Vector3 targetVelocity = Transform.Basis * direction * _speed;

		float rate = input.Length() == 0 ? _deceleration : _acceleration;

		// Approach that target velocity at a rate (acceleration rate if keys are being pressed, deceleration rate if keys are not being pressed)
		Velocity = Velocity.MoveToward(targetVelocity, rate * (float)delta);

		MoveAndSlide();

		_history.Add(new PlayerSnapshot(Position, Rotation.Y, _camera.Rotation.X));
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion)
		{
			// If the mouse is not currently captured and is visible, ignore
			if (Input.MouseMode != Input.MouseModeEnum.Captured) return;

			// Rotate the entire `Player` node
			RotateY(-motion.Relative.X * _horizontalSensitivity);

			// Rotate the camera and clamp so that the player can't look too far up or down
			_camera.RotateX(-motion.Relative.Y * _verticalSensitivity);
			_camera.Rotation = new(Mathf.Clamp(_camera.Rotation.X, Mathf.DegToRad(-85), Mathf.DegToRad(85)),0, 0);
		}
		if (@event.IsActionPressed("ui_cancel"))
		{
			// If we want to stop controlling the player, make the mouse visible
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		if (@event is InputEventMouseButton)
		{
			if (Input.MouseMode != Input.MouseModeEnum.Visible) return;

			// If we want to control the player again, make the mouse invisible
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}
	}

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}
}

public readonly struct PlayerSnapshot(Vector3 position, float yaw, float pitch)
{
	// The position of the player
	public readonly Vector3 Position = position;

	// The yaw of the player body
	public readonly float Yaw = yaw;

	// The pitch of the camera
	public readonly float Pitch = pitch;
}