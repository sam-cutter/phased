using Godot;
using System.Collections.Generic;

// TODO: when the loop starts, `_player.ResetForRespawn()` is called
// TODO: when the loop finishes, `currentRun` is moved into `_finishedRuns`

public partial class LoopManager : Node
{
	[Export] private Player _player;

	private List<List<PlayerSnapshot>> _finishedRuns;

	private List<PlayerSnapshot> _currentRun;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public override void _PhysicsProcess(double delta)
    {
        _currentRun.Add(_player.TakeSnapshot());
    }
}
