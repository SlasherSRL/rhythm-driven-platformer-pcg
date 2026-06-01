using Godot;
using System;
using System.Collections.Generic;

public class WorldColumnData
{
    public int X;
    public int GroundHeight;
    public bool IsGap;
    public ChunkActionType actionType;
}
public static class WorldDataParser
{
    public static List<WorldColumnData> BuildWorldColumns(List<Chunk> chunks)
    {
        List<WorldColumnData> columns = new();
        foreach (var chunk in chunks)
        {
            int currentX = chunk.StartTileX;
            int currentHeight = chunk.EntryHeightTile;

            foreach (var action in chunk.actions)
            {
               
                switch (action.Type)
                {
                    case ChunkActionType.Flat:
                        for (int i = 0; i < action.xTiles; i++)
                        {
                            columns.Add(new WorldColumnData
                            {
                                X = currentX,
                                GroundHeight = currentHeight,
                                IsGap = false,
                                actionType = action.Type

                            });

                            currentX++;
                        }
                        break;

                    case ChunkActionType.Gap:
                        for (int i = 0; i < action.xTiles; i++)
                        {
                            columns.Add(new WorldColumnData
                            {
                                X = currentX,
                                GroundHeight = currentHeight + action.yTiles,
                                IsGap = true,
                                actionType = action.Type
                            });

                            currentX++;
                        }

                        currentHeight += action.yTiles;
                        break;

                    case ChunkActionType.HeightChangeUp:
                        currentHeight += action.yTiles;
                        break;  
                    case ChunkActionType.HeightChangeDown:
                        currentHeight += action.yTiles;
                        break;

                    case ChunkActionType.ShortRampUp:
                        currentHeight += action.yTiles;
                        for (int i = 0; i < action.xTiles; i++)
                        {
                            

                            columns.Add(new WorldColumnData
                            {
                                X = currentX,
                                GroundHeight = currentHeight,
                                IsGap = false,
                                actionType = action.Type
                            });

                            currentX++;
                        }
                        
                        break;
                    case ChunkActionType.ShortRampDown:
                        
                        for (int i = 0; i < action.xTiles; i++)
                        {


                            columns.Add(new WorldColumnData
                            {
                                X = currentX,
                                GroundHeight = currentHeight,
                                IsGap = false,
                                actionType = action.Type
                            });

                            currentX++;
                        }
                        currentHeight += action.yTiles;
                        break;
                    case ChunkActionType.LongRampUp:
                        currentHeight += action.yTiles;
                        for (int i = 0; i < action.xTiles; i++)
                        {


                            columns.Add(new WorldColumnData
                            {
                                X = currentX,
                                GroundHeight = currentHeight,
                                IsGap = false,
                                actionType = action.Type
                            });

                            currentX++;
                        }

                        break;
                    case ChunkActionType.LongRampDown:

                        for (int i = 0; i < action.xTiles; i++)
                        {


                            columns.Add(new WorldColumnData
                            {
                                X = currentX,
                                GroundHeight = currentHeight,
                                IsGap = false,
                                actionType = action.Type
                            });

                            currentX++;
                        }
                        currentHeight += action.yTiles;
                        break;
                }
            }
        }


        return columns;
    }
}
