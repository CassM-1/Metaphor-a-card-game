using Godot;
using System;

public partial class killbutton : Button
{
	
	void pressed()
	{
	GD.Print("button pressed");
	GetTree().Quit();
	}
}
