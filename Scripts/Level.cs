using System.Collections.Generic;
using Godot;

public partial class Level : Node3D
{
	[Export] private Godot.Collections.Array<Vector2> SpawnCoordinates;

	public Vector3 GetIthSpawn(int i)
	{
		(float x, float y) = SpawnCoordinates[i];

		return new(x, -0.25f, y);
	}

	public int MaxLoops => SpawnCoordinates.Count;

	[Export] public double LoopDurationSeconds;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}
}
