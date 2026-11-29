using Godot;
using System.Collections.Generic;

public partial class LoopManager : Node
{
	private const double _loopDurationSeconds = 15;
	private const int _maxLoops = 3;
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
	public bool _isCaught;
	private double _freezeTimeRemaining;
	private bool _loopLimitReached;

	private void FreezePlayer()
	{
		_isCaught = true;
		_freezeTimeRemaining = 3.0;
	}

	private void UpdateCountdown()
	{
		double secondsLeft = System.Math.Max(0, _loopDurationSeconds - _elapsedSeconds);
		_countdownLabel.Text = $"Time: {secondsLeft:F2}";
		_countdownLabel.AddThemeColorOverride("font_color", secondsLeft <= 3 ? Colors.Red : Colors.Green);
	}

	// Saves the completed run and starts a new snapshot list for the next loop.
	public void FinishLoop()
	{
		if (_loopLimitReached || _player.InputLocked) return;

		int currentLoop = _finishedRuns.Count + 1;
		if (currentLoop >= _maxLoops)
		{
			_loopLimitReached = true;
			_elapsedSeconds = _loopDurationSeconds;
			UpdateCountdown();
			_player.LockInput();
			_player.Velocity = Vector3.Zero;
			_player.SetPhysicsProcess(false);
			foreach (Ghost aghost in _ghosts)
			{
				aghost.SetPhysicsProcess(false);
			}
			// Lose screen?
			GD.Print("you lose");
			return;
		}

		_finishedRuns.Add(_currentRun);
		_currentRun = new List<PlayerSnapshot>();
		_elapsedSeconds = 0;
		UpdateCountdown();
		_player.ResetForRespawn(_roomBSpawn, _spawnYaw);
		Ghost ghost = _ghostScene.Instantiate<Ghost>();
		ghost._loopManager = this;
		GetParent().AddChild(ghost);
		_ghosts.Add(ghost);

		for (int i = 0; i < _ghosts.Count; i++)
		{
			_ghosts[i].StartReplay(_finishedRuns[i]);
		}
	}

	private void RestartCurrentLoop()
	{
		_currentRun.Clear();
		_elapsedSeconds = 0;
		UpdateCountdown();
		Vector3 spawn = _finishedRuns.Count == 0 ? _startSpawn : _roomBSpawn;
		_player.ResetForRespawn(spawn, _spawnYaw);
		for (int i = 0; i < _ghosts.Count; i++)
		{
			_ghosts[i].StartReplay(_finishedRuns[i]);
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player._loopManager = this;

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
		if (Input.IsActionJustPressed("restart"))
		{
			GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
			return;
		}

		if (_loopLimitReached) return;

		if (_isCaught)
		{
			_freezeTimeRemaining -= delta;
			if (_freezeTimeRemaining <= 0)
			{
				_isCaught = false;
				RestartCurrentLoop();
			}
			return;
		}

		if (_player.InputLocked) return;

		foreach (Ghost ghost in _ghosts)
		{
			// GD.Print(ghost.CanSee(_player));

			if (ghost.CanSee(_player))
			{
				FreezePlayer();
				return;
			}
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
