using Godot;
using System;
using System.Collections.Generic;

public  class Chunk 
{
    public int Index;
    public int StartTileX;
    public int WidthTiles;
    public int maxHeightTile;
    public int minHeightTile;

    public int EntryHeightTile;
    public int ExitHeightTile;

    public int RhythmValue;
    public List<ChunkAction> actions = new();

    public List<ChunkAddon> addons = new();

    
    public Chunk(int index, int startTileX, int widthTiles,int maxHeight,int minHeight)
    {
        Index = index;
        StartTileX = startTileX;
        WidthTiles = widthTiles;
        maxHeightTile = maxHeight;
        minHeightTile = minHeight;
    }
    
   
}
