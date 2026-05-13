using Godot;
using System;

public partial class Main : Node2D
{

	[Export]
	public PackedScene ShapeScene { get; set; }


	private Node2D _spawnpoint;
	public override void _Ready()
	{
		_spawnpoint = GetNode<Node2D>("Spawnpoint");
	}


	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			SpawnShape();
		}
	}

	private void SpawnShape()
	{
		if (ShapeScene == null)
		{
			GD.Print("Error: No scene assigned to ShapeScene in the Inspector!");
			return;
		}

		RigidBody2D newShape = ShapeScene.Instantiate<RigidBody2D>();
		newShape.GlobalPosition = _spawnpoint.GlobalPosition;
		AddChild(newShape);
		GD.Print("Spawned a shape!");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
