using Godot;
using Godot.Collections;
using System;

public  class BiomeTileSet
{
    public String Name;
    public int AtlasSourceId;
    private Dictionary<TileType, Vector2I> tiles= new();

    public void Add(TileType type, int x, int y)
    {
        
        tiles[type] = new Vector2I(x, y);
    }

    public Vector2I Get(TileType type)
    {
        if (!tiles.TryGetValue(type, out var coord))
        {
            GD.PushError($"Biome {Name} missing tile for {type}");
            return Vector2I.Zero;
        }
        return coord;
    }

    public bool Has(TileType type)
    {
        return tiles.ContainsKey(type);
    }
}
