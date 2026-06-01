using Godot;
using System;

public  class Biomes
{
	public static BiomeTileSet Grass()
	{
		var biome = new BiomeTileSet
        {
            Name = "Grass",
            AtlasSourceId = 0
        };

        biome.Add(TileType.GroundBlock,3,0);

        biome.Add(TileType.GroundBlockBottomLeft, 4, 0);
        biome.Add(TileType.GroundBlockBottomMiddle, 5, 0);
        biome.Add(TileType.GroundBlockBottomRight, 6, 0);

        biome.Add(TileType.GroundBlockCenterLeft, 7, 0);
        biome.Add(TileType.GroundBlockCenterMiddle, 0, 1);
        biome.Add(TileType.GroundBlockCenterRight, 1, 1);

        biome.Add(TileType.GroundBlockTopLeft, 2, 1);
        biome.Add(TileType.GroundBlockTopMiddle, 3, 1);
        biome.Add(TileType.GroundBlockTopRight, 4, 1);

        biome.Add(TileType.CloudBlock, 5, 1);

        biome.Add(TileType.GroundBlockVerticalTop, 6, 1);
        biome.Add(TileType.GroundBlockVerticalMiddle, 6, 2);
        biome.Add(TileType.GroundBlockVerticalBottom, 6, 3);
    
        biome.Add(TileType.OverhangBlockLeft, 7, 1);
        biome.Add(TileType.OverhangBlockRight, 8, 1);

        biome.Add(TileType.LongRampBlockEdge, 1, 4);
        biome.Add(TileType.LongRampBlockMiddle, 0, 4);
        biome.Add(TileType.LongRampBlockTopper, 2, 4);

        biome.Add(TileType.GroundBlockOneHeightLeft, 5, 4);
        biome.Add(TileType.GroundBlockOneHeightMiddle, 6, 4);
        biome.Add(TileType.GroundBlockOneHeightRight, 7, 4);

        biome.Add(TileType.CloudBlockLeft, 3, 5);
        biome.Add(TileType.CloudBlockMiddle, 4, 5);
        biome.Add(TileType.CloudBlockRight, 5, 5);

        biome.Add(TileType.ShortRampBlockEdge, 4, 4);
        biome.Add(TileType.ShortRampBlockMiddle, 3, 4);

        

        

       

        

       
        return biome;
	}
    public static BiomeTileSet Snow()
    {
        var biome = new BiomeTileSet
        {
            Name = "Snow",
            AtlasSourceId = 1
        };

        biome.Add(TileType.GroundBlock, 3, 0);

        biome.Add(TileType.GroundBlockBottomLeft, 4, 0);
        biome.Add(TileType.GroundBlockBottomMiddle, 5, 0);
        biome.Add(TileType.GroundBlockBottomRight, 6, 0);

        biome.Add(TileType.GroundBlockCenterLeft, 7, 0);
        biome.Add(TileType.GroundBlockCenterMiddle, 0, 1);
        biome.Add(TileType.GroundBlockCenterRight, 1, 1);

        biome.Add(TileType.GroundBlockTopLeft, 2, 1);
        biome.Add(TileType.GroundBlockTopMiddle, 3, 1);
        biome.Add(TileType.GroundBlockTopRight, 4, 1);

        biome.Add(TileType.CloudBlock, 5, 1);

        biome.Add(TileType.GroundBlockVerticalTop, 6, 1);
        biome.Add(TileType.GroundBlockVerticalMiddle, 6, 2);
        biome.Add(TileType.GroundBlockVerticalBottom, 6, 3);

        biome.Add(TileType.OverhangBlockLeft, 7, 1);
        biome.Add(TileType.OverhangBlockRight, 8, 1);

        biome.Add(TileType.LongRampBlockEdge, 1, 4);
        biome.Add(TileType.LongRampBlockMiddle, 0, 4);
        biome.Add(TileType.LongRampBlockTopper, 2, 4);

        biome.Add(TileType.GroundBlockOneHeightLeft, 5, 4);
        biome.Add(TileType.GroundBlockOneHeightMiddle, 6, 4);
        biome.Add(TileType.GroundBlockOneHeightRight, 7, 4);

        biome.Add(TileType.CloudBlockLeft, 3, 5);
        biome.Add(TileType.CloudBlockMiddle, 4, 5);
        biome.Add(TileType.CloudBlockRight, 5, 5);

        biome.Add(TileType.ShortRampBlockEdge, 4, 4);
        biome.Add(TileType.ShortRampBlockMiddle, 3, 4);










        return biome;
    }
    public static BiomeTileSet Sand()
    {
        var biome = new BiomeTileSet
        {
            Name = "Sand",
            AtlasSourceId = 2
        };

        biome.Add(TileType.GroundBlock, 3, 0);

        biome.Add(TileType.GroundBlockBottomLeft, 4, 0);
        biome.Add(TileType.GroundBlockBottomMiddle, 5, 0);
        biome.Add(TileType.GroundBlockBottomRight, 6, 0);

        biome.Add(TileType.GroundBlockCenterLeft, 7, 0);
        biome.Add(TileType.GroundBlockCenterMiddle, 0, 1);
        biome.Add(TileType.GroundBlockCenterRight, 1, 1);

        biome.Add(TileType.GroundBlockTopLeft, 2, 1);
        biome.Add(TileType.GroundBlockTopMiddle, 3, 1);
        biome.Add(TileType.GroundBlockTopRight, 4, 1);

        biome.Add(TileType.CloudBlock, 5, 1);

        biome.Add(TileType.GroundBlockVerticalTop, 6, 1);
        biome.Add(TileType.GroundBlockVerticalMiddle, 6, 2);
        biome.Add(TileType.GroundBlockVerticalBottom, 6, 3);

        biome.Add(TileType.OverhangBlockLeft, 7, 1);
        biome.Add(TileType.OverhangBlockRight, 8, 1);

        biome.Add(TileType.LongRampBlockEdge, 1, 4);
        biome.Add(TileType.LongRampBlockMiddle, 0, 4);
        biome.Add(TileType.LongRampBlockTopper, 2, 4);

        biome.Add(TileType.GroundBlockOneHeightLeft, 5, 4);
        biome.Add(TileType.GroundBlockOneHeightMiddle, 6, 4);
        biome.Add(TileType.GroundBlockOneHeightRight, 7, 4);

        biome.Add(TileType.CloudBlockLeft, 3, 5);
        biome.Add(TileType.CloudBlockMiddle, 4, 5);
        biome.Add(TileType.CloudBlockRight, 5, 5);

        biome.Add(TileType.ShortRampBlockEdge, 4, 4);
        biome.Add(TileType.ShortRampBlockMiddle, 3, 4);










        return biome;
    }
}
