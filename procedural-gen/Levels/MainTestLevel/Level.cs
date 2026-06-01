using Godot;
using System;
using System.Collections.Generic;

public partial class Level : Node2D
{
    // Called when the node enters the scene tree for the first time.
    [Export]
	public int tileSize = 64;
    [Export] 
	public int levelWidthTiles = 160;
    [Export] 
    public int chunkCount = 10;
    [Export] 
    public int chunkWidthTiles = 16;

    public List<Chunk> Chunks = new();

    [Export] public int minHeightTiles = -8;   // ceiling
    [Export] public int maxHeightTiles = 8;    // floor (relative to origin)

    [Export]
    public GenerationConfig GenerationSettings;

    [Export]
    public TileMapLayer tileMap;

    BiomeTileSet CurrentBiome;


    public override void _Ready()
    {
        GenerateChunks();
        RhythmGenerator.GenerateRhythms(Chunks, GenerationSettings);
       
       
        RandomNumberGenerator rng = new();
        rng.Randomize();
        int biome = rng.RandiRange(0, 2);
        switch(biome)
        {
            case 0:
                CurrentBiome = Biomes.Grass();
                break;
            case 1:
                CurrentBiome = Biomes.Snow();
                break;
            case 2:
                CurrentBiome = Biomes.Sand();
                break;
            default:
                break;
        }
        foreach (var chunk in Chunks)
        {
            ChunkPlanner.PlanChunk(chunk, rng);
           // ChunkPlanner.DebugPrintChunkActions(chunk);
        }

        var columns = WorldDataParser.BuildWorldColumns(Chunks);
      

        TilePlacementGenerator.PlaceWorldFromColumns(tileMap, columns, CurrentBiome,maxHeightTiles);
        foreach(var chunk in Chunks)
        {
            TilePlacementGenerator.PlaceAddons(tileMap,chunk, CurrentBiome,minHeightTiles);
        }
        


    }
	public override void _Draw()
	{
		DrawRect(GetWorldRectangle(),new Color(0,1,0,0.08f),true);
        foreach (var chunk in Chunks)
        {
            float x = chunk.StartTileX * tileSize;
            float width = chunk.WidthTiles * tileSize;
            float height = (maxHeightTiles - minHeightTiles) * tileSize;

            Rect2 rect = new Rect2(new Vector2(x, minHeightTiles * tileSize),new Vector2(width, height));
            Color chunkColor = GetChunkColor(chunk.Index);

            // Fill
            DrawRect(rect, chunkColor, true);

            // Border (no alpha, thin line)
            DrawRect(rect, chunkColor.Darkened(0.4f), false, 2);
            Vector2 center = (rect.Position + new Vector2(rect.Size.X / 2, 0));

          //  DrawString(ThemeDB.FallbackFont,center + new Vector2(-20, 8), // slight offset for centering text
          //      chunk.RhythmValue.ToString(),HorizontalAlignment.Left,-1,20,Colors.White
          //  );
            // --- Draw the action path ---
            float currentX = chunk.StartTileX * tileSize;
            float currentY = chunk.EntryHeightTile * tileSize;

            foreach (var action in chunk.actions)
            {
                
                    // Draw a line for this action
                    float nextX = currentX + action.xTiles * tileSize;
                float nextY = currentY + action.yTiles * tileSize;

                if (action.Type == ChunkActionType.Gap)
                {

                }
                else
                {
                    //DrawLine(new Vector2(currentX, currentY), new Vector2(nextX, nextY), Colors.Red, 2);
                }
                // Move to next position
                currentX = nextX;
                currentY = nextY;
            }
        }
    }
    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
       
	}

	public Rect2 GetWorldRectangle()
	{
        float top = minHeightTiles * tileSize;
        float height = (maxHeightTiles - minHeightTiles) * tileSize;

        return new Rect2(new Vector2(0, top), new Vector2(levelWidthTiles * tileSize, height));

    }
    private void GenerateChunks()
    {
        Chunks.Clear();

        for (int i = 0; i < chunkCount; i++)
        {
            int startX = i * chunkWidthTiles;
            Chunk chunk = new Chunk(i, startX, chunkWidthTiles,maxHeightTiles,minHeightTiles);
            if (i == 0 || i == chunkCount - 1)
            {
                chunk.EntryHeightTile = 2;
                chunk.ExitHeightTile = 2;
                chunk.RhythmValue = 0; 
                
            }
            else if (i == chunkCount - 2) 
            {
                int prevExit = Chunks[i - 1].ExitHeightTile;
                chunk.EntryHeightTile = prevExit;
                chunk.ExitHeightTile = 2; 
                                          
            }
            else
            {

                int prevExit = Chunks[i - 1].ExitHeightTile;
                RandomNumberGenerator rng = new RandomNumberGenerator();
                rng.Randomize();
                int delta = rng.RandiRange(minHeightTiles+1, maxHeightTiles-1);
                
                chunk.EntryHeightTile = prevExit;
                GD.Print(delta);
                GD.Print(delta + prevExit);
                chunk.ExitHeightTile = Mathf.Clamp(delta, minHeightTiles+3, maxHeightTiles-1);
            }
                
            Chunks.Add(chunk);
        }
    }
    private Color GetChunkColor(int index)
    {
        var rng = new RandomNumberGenerator();
        rng.Seed = (ulong)(index + 1) * 1234567;

        return new Color(
            rng.RandfRange(0.3f, 1.0f),
            rng.RandfRange(0.3f, 1.0f),
            rng.RandfRange(0.3f, 1.0f),
            0.25f
        );
    }
}
