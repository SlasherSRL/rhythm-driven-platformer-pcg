using Godot;
using System;

public enum TileType 
{
	GroundBlock,
	GroundBlockBottomMiddle,
	GroundBlockBottomLeft,
	GroundBlockBottomRight,
	GroundBlockCenterMiddle,
	GroundBlockCenterLeft,
	GroundBlockCenterRight,
	GroundBlockTopMiddle,
	GroundBlockTopLeft,
	GroundBlockTopRight,
	CloudBlock,
	CloudBlockLeft,
	CloudBlockMiddle,
	CloudBlockRight,
	GroundBlockOneHeightLeft,
	GroundBlockOneHeightMiddle,
	GroundBlockOneHeightRight,
	OverhangBlockLeft,
	OverhangBlockRight,
	ShortRampBlockEdge,
	ShortRampBlockMiddle,
	LongRampBlockMiddle,
	LongRampBlockTopper, //goes on top of blocks with dirt on them like longrampblockmiddle
	LongRampBlockEdge, //can start a long ramp and can end a long ramp 
	GroundBlockVerticalBottom,
	GroundBlockVerticalMiddle,
	GroundBlockVerticalTop,

}
