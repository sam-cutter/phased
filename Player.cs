using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[Export]
	private float _speed = 5.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector("move_left", "move_right", "move_back", "move_forward");
		Vector3 direction = new(input.X, 0, -input.Y);
		Velocity = direction * _speed;
		MoveAndSlide();
	}
}
