using Godot;
using System;

public partial class Camera2d : Camera2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        Level level = GetTree().CurrentScene as Level;
        if (level == null)
        {

            GD.PushError("Camera could not find Level node");
            return;

        }
        LimitLeft = 0;
        LimitRight = (int)(level.levelWidthTiles * level.tileSize);

        LimitTop = level.minHeightTiles * level.tileSize;
        LimitBottom = level.maxHeightTiles * level.tileSize;

    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
