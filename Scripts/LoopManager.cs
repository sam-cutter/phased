using Godot;
using System.Collections.Generic;

public partial class LoopManager : Node
{
	private const double _loopDurationSeconds = 15;
	private static readonly Vector3 _startSpawn = new(0, 0, 0);
	private static readonly Vector3 _roomBSpawn = new(-15, 0, 20);	// temporary test

	[Export] private Player _player;
	[Export] private PackedScene _ghostScene;

	private readonly List<List<PlayerSnapshot>> _finishedRuns = new();
	private readonly List<Ghost> _ghosts = new();

	private List<PlayerSnapshot> _currentRun;
	private double _elapsedSeconds;
	private float _spawnYaw;
	private Label _countdownLabel;

	private void UpdateCountdown()
	{
		double secondsLeft = System.Math.Max(0, _loopDurationSeconds - _elapsedSeconds);
		_countdownLabel.Text = $"Time: {secondsLeft:F2}";
		_countdownLabel.AddThemeColorOverride("font_color", secondsLeft <= 3 ? Colors.Red : Colors.Green);
	}

	// Saves the completed run and starts a new snapshot list for the next loop.
	public void FinishLoop()
	{
		_finishedRuns.Add(_currentRun);
		_currentRun = new List<PlayerSnapshot>();
		_elapsedSeconds = 0;
		UpdateCountdown();
		_player.ResetForRespawn(_roomBSpawn, _spawnYaw);
		Ghost ghost = _ghostScene.Instantiate<Ghost>();
		GetParent().AddChild(ghost);
		_ghosts.Add(ghost);

		for (int i = 0; i < _ghosts.Count; i++)
		{
			_ghosts[i].StartReplay(_finishedRuns[i]);
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_countdownLabel = new Label
		{
			Position = new Vector2(30, 30),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		_countdownLabel.AddThemeFontSizeOverride("font_size", 35);
		AddChild(_countdownLabel);
		UpdateCountdown();

		_currentRun = new List<PlayerSnapshot>();
		_spawnYaw = _player.Rotation.Y;
		_player.ResetForRespawn(_startSpawn, _spawnYaw);
	}

	// Called every frame. 'delta' is the elapsed time in seconds since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (_player.InputLocked) return;
		
		if (Input.IsActionJustPressed("restart"))
		{
			GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
			return;
		}

		foreach (Ghost ghost in _ghosts)
		{
			GD.Print(ghost.CanSee(_player));
		}

		_currentRun.Add(_player.TakeSnapshot());
		_elapsedSeconds += delta;
		UpdateCountdown();
		if (_elapsedSeconds >= _loopDurationSeconds || Input.IsActionJustPressed("fast_forward"))
		{
			FinishLoop();
		}
	}
}
