using Godot;
using System;
using System.Collections.Generic;
using System.Drawing;
using static System.Collections.Specialized.BitVector32;


public static class TilePlacementGenerator 
{
    public static void PlaceWorldFromColumns(TileMapLayer tileMap,List<WorldColumnData> columns,BiomeTileSet biome,int floorTile)
    {
        GD.Print("Called placeworldfromcolumns");
        GD.Print(columns.Count);
       
        for (int x = 0; x < columns.Count; x++)
        {
            WorldColumnData col = columns[x];

            if (col.IsGap)
            {
                continue;
            }
            int h = col.GroundHeight;

            int leftH = GetHeight(columns, x - 1);
            int rightH = GetHeight(columns, x + 1);

            ChunkActionType currentType = col.actionType;
            ChunkActionType previousType = GetType(columns, x - 1);
            ChunkActionType nextType = GetType(columns, x + 1);
            bool leftHigher = h < leftH;
            bool rightHigher = h < rightH;
            bool startOfPlatform = previousType == ChunkActionType.Gap || previousType == ChunkActionType.Invalid || previousType == ChunkActionType.HeightChangeUp;

            bool endOfPlatform = nextType == ChunkActionType.Gap || nextType == ChunkActionType.Invalid || nextType == ChunkActionType.HeightChangeDown;
            bool startOfRamp = false;

            bool test = previousType == ChunkActionType.Gap && columns[x + 1].GroundHeight > h;
            bool test2=false;
            if(x!=0)
            {
                test2 = columns[x - 1].GroundHeight>h && nextType == ChunkActionType.Gap;

            }
            
            if (!startOfRamp&& currentType==ChunkActionType.LongRampUp)
            {
               var vec= tileMap.GetCellAtlasCoords(new Vector2I(x - 1, columns[x-1].GroundHeight));
                var vec2 = tileMap.GetCellAtlasCoords(new Vector2I(x - 1, columns[x - 1].GroundHeight+1));
                if (biome.Get(TileType.LongRampBlockTopper)!=vec|| biome.Get(TileType.LongRampBlockMiddle) != vec2) //if the previous columns top tile isnt the topper, this column is start of ramp
                {
                    if (previousType == ChunkActionType.LongRampDown)
                    {

                    }
                    else
                    {
                        startOfRamp = true;

                    }
                }
            }
            if (!startOfRamp && currentType == ChunkActionType.LongRampDown)
            {
                
                var vec = tileMap.GetCellAtlasCoords(new Vector2I(x - 1, columns[x - 1].GroundHeight));
                if (biome.Get(TileType.LongRampBlockEdge) != vec) //if the previous columns top tile isnt the topper, this column is start of ramp
                {
                    if (previousType == ChunkActionType.LongRampUp)
                    {

                    }
                    else
                    {
                        startOfRamp = true;

                    }
                       
                }
                
            }

            
            int currentHeight = h;
            switch (currentType)
            {
                case ChunkActionType.Gap:
                    continue;

                case ChunkActionType.Invalid:
                    continue;
                case ChunkActionType.Flat:
                    if((startOfPlatform&&endOfPlatform)||test||test2)
                    {
                        if (currentHeight == floorTile - 1)
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlock));
                        }
                        else
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockVerticalTop));
                        }
                            
    }
                    else if (startOfPlatform||leftHigher)
                    {
                        if (currentHeight == floorTile - 1)
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockOneHeightLeft));
                        }
                        else
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockTopLeft));
                        }
                    }
                    else if (endOfPlatform||rightHigher)
                    {
                        if (currentHeight == floorTile - 1)
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockOneHeightRight));
                        }
                        else
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockTopRight));
                        }
                    }
                    else
                    {
                        if (currentHeight == floorTile - 1)
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockOneHeightMiddle));
                        }
                        else
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockTopMiddle));
                        }
                    }
                    currentHeight += 1;
                    break;
                case ChunkActionType.ShortRampUp:
                    tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.ShortRampBlockEdge), (int)TileSetAtlasSource.TransformFlipH);
                    currentHeight += 1;
                    tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.ShortRampBlockMiddle), (int)TileSetAtlasSource.TransformFlipH);
                    currentHeight += 1;
                    break;
                case ChunkActionType.LongRampUp:
                    if(startOfRamp)
                    {
                        
                        tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.LongRampBlockTopper),(int)TileSetAtlasSource.TransformFlipH);
                        currentHeight += 1;
                        tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.LongRampBlockMiddle), (int)TileSetAtlasSource.TransformFlipH);
                        currentHeight += 1;
                    }
                    else
                    {
                        tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.LongRampBlockEdge), (int)TileSetAtlasSource.TransformFlipH);
                        currentHeight += 1;
                    }
                    break;
                case ChunkActionType.ShortRampDown:
                    tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.ShortRampBlockEdge) );
                    currentHeight += 1;
                    tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.ShortRampBlockMiddle));
                    currentHeight += 1;
                    break;
                case ChunkActionType.LongRampDown:
                    if (startOfRamp)
                    {
                        tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.LongRampBlockEdge));
                        currentHeight += 1;
                        
                    }
                    else
                    {
                        tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.LongRampBlockTopper));
                        currentHeight += 1;
                        
                        
                        if (currentHeight == floorTile - 1)
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.GroundBlockOneHeightMiddle));
                        }
                        else
                        {
                            tileMap.SetCell(new Vector2I(x, currentHeight), biome.AtlasSourceId, biome.Get(TileType.LongRampBlockMiddle));
                        }
                        currentHeight += 1;
                    }
                    break;

                default:
                    continue;
            }

           
            for (int j = currentHeight; j <= floorTile - 1; j++)
            {


                if (j == floorTile - 1)
                {
                    if(startOfPlatform&&endOfPlatform)
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockVerticalBottom));
                    }
                    else if (startOfPlatform)
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockBottomLeft));
                    }
                    else if (endOfPlatform)
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockBottomRight));
                    }
                    else
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockBottomMiddle));
                    }
                }
                else
                {

                    if ((startOfPlatform && endOfPlatform) || ((previousType==ChunkActionType.Gap||j < leftH)&& (nextType == ChunkActionType.Gap || j < rightH)))
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockVerticalMiddle));
                    }
                    else if (startOfPlatform||j<leftH)
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockCenterLeft));
                    }
                    else if (endOfPlatform|| j < rightH)
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockCenterRight));
                    }
                    else
                    {
                        tileMap.SetCell(new Vector2I(x, j), biome.AtlasSourceId, biome.Get(TileType.GroundBlockCenterMiddle));
                    }
                }

            }
        }
    }

    private static int GetHeight(List<WorldColumnData> cols, int x)
    {
        if (x < 0 || x >= cols.Count)
            return cols[Math.Clamp(x, 0, cols.Count - 1)].GroundHeight;

        return cols[x].IsGap ? int.MinValue : cols[x].GroundHeight;
    }
    private static ChunkActionType GetType(List<WorldColumnData> cols, int x)
    {
        if (x < 0 || x >= cols.Count)
        {
            return ChunkActionType.Invalid;
        }
            

        return  cols[x].actionType;
    }

    public static void PlaceAddons(TileMapLayer tileMap, Chunk chunk, BiomeTileSet biome,int roofTile)
    {
        int currentX = chunk.StartTileX;
        int currentY = chunk.EntryHeightTile;
        foreach (var action in chunk.actions)
        {
            if(currentX==0)
            {
                continue;
            }
            RandomNumberGenerator rng = new();
            int startOfAction = currentX;
            currentX += action.xTiles;
            currentY += action.yTiles;
            switch (action.Type)
            {

                case ChunkActionType.Flat:
                    if(rng.Randf()<0.7f)
                    {
                        if(action.xTiles>=3)
                        {
                            tileMap.SetCell(new Vector2I(startOfAction+1, currentY-1), 101, new Vector2I(0, 0)); // spike has tileset id 101
                            if(action.xTiles>=4)
                            {
                                tileMap.SetCell(new Vector2I(startOfAction + 2, currentY - 1), 101, new Vector2I(0, 0)); // spike has tileset id 101
                            }
                        }
                    }
                    if (rng.Randf() < 0.2f)
                    {
                        if (action.xTiles >= 3)
                        {
                            tileMap.SetCell(new Vector2I(startOfAction + 1, currentY - 2), biome.AtlasSourceId, biome.Get(TileType.CloudBlockLeft));
                            if (action.xTiles >= 4)
                            {
                                tileMap.SetCell(new Vector2I(startOfAction + 2, currentY - 2), biome.AtlasSourceId, biome.Get(TileType.CloudBlockMiddle));
                                tileMap.SetCell(new Vector2I(startOfAction + 3, currentY - 2), biome.AtlasSourceId, biome.Get(TileType.CloudBlockRight));
                            }
                            else
                            {
                                tileMap.SetCell(new Vector2I(startOfAction + 2, currentY - 2), biome.AtlasSourceId, biome.Get(TileType.CloudBlockRight));
                            }
                                
                        }

                    }
                    
                    continue;

                case ChunkActionType.HeightChangeUp:
                    if (rng.Randf() < 0.5f)
                    {
                        if (Math.Abs(action.yTiles) >= 2)
                        {
                            if (rng.Randf() < 0.5f)
                            {
                                tileMap.SetCell(new Vector2I(startOfAction - 2, currentY), biome.AtlasSourceId, biome.Get(TileType.CloudBlockLeft));
                                tileMap.SetCell(new Vector2I(startOfAction - 1, currentY), biome.AtlasSourceId, biome.Get(TileType.CloudBlockMiddle));
                            }
                            else
                            {
                                tileMap.SetCell(new Vector2I(startOfAction - 1, currentY), biome.AtlasSourceId, biome.Get(TileType.CloudBlockLeft));
                            }


                           
                        }
                    }

                    
                    continue;
                case ChunkActionType.HeightChangeDown:
                    if (rng.Randf() < 0.5f)
                    {
                        if (Math.Abs(action.yTiles) >= 2)
                        {
                            if (rng.Randf() < 0.5f)
                            {
                                tileMap.SetCell(new Vector2I(startOfAction, currentY - action.yTiles), biome.AtlasSourceId, biome.Get(TileType.CloudBlockMiddle));
                                tileMap.SetCell(new Vector2I(startOfAction + 1, currentY - action.yTiles), biome.AtlasSourceId, biome.Get(TileType.CloudBlockRight));

                            }
                            else
                            {
                                tileMap.SetCell(new Vector2I(startOfAction, currentY - action.yTiles), biome.AtlasSourceId, biome.Get(TileType.CloudBlockRight));
                            }
                        } 
                    }
                    continue;
                case ChunkActionType.Gap:
                    if(action.xTiles==1)
                    {
                        if (rng.Randf() < 0.2f)
                        {
                            tileMap.SetCell(new Vector2I(startOfAction , currentY -2), biome.AtlasSourceId, biome.Get(TileType.CloudBlock));
                        }

                    }
                    else
                    {
                        if (rng.Randf() < 0.2f)
                        {
                            //platform
                        }
                        else if (rng.Randf() < 0.2f)
                        {
                            //cloudplatform, cant put both in the same spot
                        }
                    }
                    
                    continue;

                default:
                    continue;
            }

            
        }
    }
   
}
