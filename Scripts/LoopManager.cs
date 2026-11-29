using Godot;
using System.Collections.Generic;

public partial class LoopManager : Node
{
	private const int _maxLoops = 3;
	private static readonly Vector3 _startSpawn = new(0, -0.25f, 0);

	[Export] private double _loopDurationSeconds = 15;
	[Export] private Vector3 _roomBSpawn = new(-15, -0.25f, 20);
	[Export] private Player _player;
	[Export] private PackedScene _ghostScene;

	private readonly List<List<PlayerSnapshot>> _finishedRuns = new();
	private readonly List<Ghost> _ghosts = new();

	private List<PlayerSnapshot> _currentRun;
	private double _elapsedSeconds;
	private float _spawnYaw;
	private Label _countdownLabel;
	private Label _loopLabel;
	public bool _isCaught;
	private double _freezeTimeRemaining;
	private bool _loopLimitReached;
	private CanvasLayer _caughtOverlay;
	private ShaderMaterial _caughtMaterial;
	private Ghost _catchingGhost;
	private double _scareElapsed;
	private AudioManager _audio;

	private void FreezePlayer(Ghost ghost)
	{
		_isCaught = true;
		_freezeTimeRemaining = 3.0;
		_scareElapsed = 0;
		_catchingGhost = ghost;
		_audio.PlayCaught();
		ghost.BeginScare(_player);
		_caughtMaterial.SetShaderParameter("elapsed", 0.0f);
		_caughtOverlay.Visible = true;
	}

	private void CreateCaughtOverlay()
	{
		_caughtOverlay = new CanvasLayer { Layer = 5, Visible = false };
		AddChild(_caughtOverlay);
		_caughtMaterial = new ShaderMaterial
		{
			Shader = GD.Load<Shader>("res://Shaders/caught_overlay.gdshader")
		};
		var tint = new ColorRect
		{
			Material = _caughtMaterial,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		_caughtOverlay.AddChild(tint);
		tint.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

		var warning = new Label
		{
			Text = "YOU WERE SEEN.",
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		warning.AddThemeFontSizeOverride("font_size", 42);
		warning.AddThemeColorOverride("font_color", new Color(0.8f, 0.06f, 0.08f));
		warning.AddThemeColorOverride("font_outline_color", new Color(0.06f, 0, 0, 0.9f));
		warning.AddThemeConstantOverride("outline_size", 6);
		_caughtOverlay.AddChild(warning);
		warning.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		warning.AnchorTop = 0.10f;
		warning.AnchorBottom = 0.24f;
	}

	public override void _Process(double delta)
	{
		if (!_isCaught) return;
		_scareElapsed += delta;
		_caughtMaterial.SetShaderParameter("elapsed", (float)_scareElapsed);
		_catchingGhost.UpdateScare(_player.ViewCamera, (float)_scareElapsed);
		_player.FocusCaughtGhost(_catchingGhost.GlobalPosition, delta);
	}

	private void UpdateCountdown()
	{
		double secondsLeft = System.Math.Max(0, _loopDurationSeconds - _elapsedSeconds);
		_countdownLabel.Text = $"Time: {secondsLeft:F2}";
		_countdownLabel.AddThemeColorOverride("font_color", secondsLeft <= 3 ? Colors.Red : Colors.Green);
	}

	private void UpdateLoopCounter()
	{
		_loopLabel.Text = $"LOOP {_finishedRuns.Count + 1}/{_maxLoops}";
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
			var loseScreen = GD.Load<PackedScene>("res://Scenes/centred_overlay.tscn").Instantiate<CentredOverlay>();
			loseScreen.label = "SYNCED (you shouldn't be)";
			loseScreen.LabelColor = new Color(1.0f, 0.25f, 0.25f);
			AddChild(loseScreen);
			loseScreen.SetOpen(true);
			return;
		}

		_finishedRuns.Add(_currentRun);
		UpdateLoopCounter();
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

	public void RestartCurrentLoop()
	{
		_audio.StopCaught();
		_isCaught = false;
		_caughtOverlay.Visible = false;
		_catchingGhost = null;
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
		_audio = GetNode<AudioManager>("/root/AudioManager");
		_player._loopManager = this;
		CreateCaughtOverlay();

		var loopHud = new CanvasLayer { Layer = 1 };
		AddChild(loopHud);
		_loopLabel = new Label
		{
			Name = "LoopCounter",
			HorizontalAlignment = HorizontalAlignment.Center,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		_loopLabel.AddThemeFontSizeOverride("font_size", 35);
		_loopLabel.AddThemeColorOverride("font_color", Colors.White);
		_loopLabel.AddThemeColorOverride("font_outline_color", Colors.Black);
		_loopLabel.AddThemeConstantOverride("outline_size", 4);
		loopHud.AddChild(_loopLabel);
		_loopLabel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
		_loopLabel.OffsetTop = 30;
		_loopLabel.OffsetBottom = 80;
		UpdateLoopCounter();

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
				FreezePlayer(ghost);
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

	public override void _ExitTree()
	{
		// Scene changes and manual restarts must also end the scare sound.
		if (IsInstanceValid(_audio)) _audio.StopCaught();
	}
}
