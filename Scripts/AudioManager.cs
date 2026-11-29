using Godot;

// Keep one background track playing across menus, levels and restarts.
public partial class AudioManager : Node
{
	[Export] private float _musicVolumeDb = -18.0f;
	[Export] private float _caughtVolumeDb = -3.0f;
	private AudioStreamPlayer _music;
	private AudioStreamPlayer _caught;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		var ambience = GD.Load<AudioStreamWav>("res://Audio/creepy_ambience.wav");
		ambience.LoopBegin = 0;
		ambience.LoopEnd = Mathf.RoundToInt((float)ambience.GetLength() * ambience.MixRate);
		ambience.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
		_music = new AudioStreamPlayer
		{
			Name = "BackgroundMusic", Stream = ambience, VolumeDb = _musicVolumeDb
		};
		_caught = new AudioStreamPlayer
		{
			Name = "CaughtSting",
			Stream = GD.Load<AudioStream>("res://Audio/caught_sting.wav"),
			VolumeDb = _caughtVolumeDb,
			ProcessMode = ProcessModeEnum.Pausable
		};
		AddChild(_music);
		AddChild(_caught);
		_caught.Finished += StopCaught;
		_music.Play();
	}

	public void PlayCaught()
	{
		_music.VolumeDb = _musicVolumeDb - 10.0f;
		_caught.Play();
	}

	public void StopCaught()
	{
		_caught.Stop();
		_music.VolumeDb = _musicVolumeDb;
	}
}
