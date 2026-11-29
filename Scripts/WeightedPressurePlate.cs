using Godot;
using System;

public partial class WeightedPressurePlate : Area3D
{
	[Export] public Godot.Collections.Array<Door> Doors = new();
	[Export] public MeshInstance3D PlateMesh;
	[Export] public int Duration = 0;
	[Export] public float PressDepth = 0.1f;
	[Export] public Color PressedColor = new Color(0.2f, 0.9f, 0.2f);  // green
	[Export] public Color ReleasedColor = new Color(0.9f, 0.2f, 0.2f); // red

	private StandardMaterial3D _material;

	private int _bodiesOnPlate;
	private double _durationRemaining;
	private float _restY;

	public override void _Ready()
	{
		if (PlateMesh != null)
		{
			_restY = PlateMesh.Position.Y;
			_material = new StandardMaterial3D
			{ 
				AlbedoColor = ReleasedColor,
				EmissionEnabled = true,
				Emission = ReleasedColor,
				EmissionEnergyMultiplier = 1.5f 
			};
			PlateMesh.MaterialOverride = _material;
		}
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
		_durationRemaining = 0;
	}

	public override void _Process(double delta)
	{
		if (_bodiesOnPlate > 0)
		{
			_durationRemaining = Duration;
			GetNode<Label3D>("Label3D").Text = Duration.ToString();	
		}
		else
		{
			_durationRemaining = Math.Max(0.0, _durationRemaining - delta);
			GetNode<Label3D>("Label3D").Text = Math.Ceiling(_durationRemaining).ToString();
			if (_durationRemaining == 0)
			{
				SetDoors(false);
				AnimatePlate(false);
			}
		}
	}

	private void OnBodyEntered(Node3D body)
	{
		if (!(body is Player || body is Ghost)) return;
		_bodiesOnPlate++;
		SetDoors(true);
		AnimatePlate(true);
	}

	private void OnBodyExited(Node3D body)
	{
		if (!(body is Player || body is Ghost)) return;
		_bodiesOnPlate--;
	}

	private void SetDoors(bool open)
	{
		foreach (var door in Doors)
			door?.SetOpen(open);
	}

	private void AnimatePlate(bool down)
	{
		if (PlateMesh == null) return;

		var target = down ? _restY - PressDepth : _restY;
		var color = down ? PressedColor : ReleasedColor;

		var tween = CreateTween().SetParallel();
		tween.TweenProperty(PlateMesh, "position:y", target, 0.15f);
		tween.TweenProperty(_material, "albedo_color", color, 0.15f);
		tween.TweenProperty(_material, "emission", color, 0.15f);
	}
}
