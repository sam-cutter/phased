using Godot;
using System;

public partial class CentredOverlay : CanvasLayer
{
	[Export] public bool StartVisible = false;
	[Export] public string label = "";
	
	public bool IsVisible {get; private set;}
	
	public override void _Ready()
	{
		SetVisible(StartVisible);
		GetNode<Label>("CenterContainer/PanelContainer/VBoxContainer/Label").Text = label;
	}
	
	public void SetVisible(bool open)
	{
		IsVisible = open;
		Visible = open;
	}
}
