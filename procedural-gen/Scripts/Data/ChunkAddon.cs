using Godot;
using System;

public class ChunkAddon 
{
    public ChunkAddonType type;
    public int X;         // Position in chunk //if multiple blocks wide, this represents first tile
    public int Y;          //height in chunk

    public int width;
}
