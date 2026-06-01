using Godot;
using System;

public class ChunkAction
{
	public ChunkActionType Type;

	public int xTiles; //how many tiles in the x direction is consumed
	public int yTiles; //how many tiles in the y direction changed from start to end of action ( can be + or a -)

	public int cost; //rhythm value cost
}
