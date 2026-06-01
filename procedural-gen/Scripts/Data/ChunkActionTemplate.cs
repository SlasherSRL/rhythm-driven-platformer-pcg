using Godot;
using System;

public class ChunkActionTemplate
{
    public ChunkActionType Type;
    public ActionIntensity intensity;
    public ActionCategory category;
    public Vector2I xRange; // min/max horizontal size
    public Vector2I yRange; // min/max vertical delta

    public int baseCost;     // rhythm cost for using this action


    public ChunkActionTemplate(ChunkActionType type, Vector2I xRange, Vector2I yRange, int baseCost, int costPerX = 0, int costPerY = 0)
    {
        Type = type;

        this.xRange = xRange;
        this.yRange = yRange;
        this.baseCost = baseCost;
   
    }

    public ChunkAction CreateAction(RandomNumberGenerator rng)
    {
        int x = rng.RandiRange(xRange.X, xRange.Y);
        int y = rng.RandiRange(yRange.X, yRange.Y);


        return new ChunkAction
        {
            Type = Type,
            xTiles = x,
            yTiles = y,
            cost = baseCost
        };
    }
}

public enum ActionCategory
{
    Horizontal, // consumes xTiles
    Vertical    // xTiles == 0, height-only
}