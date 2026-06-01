using Godot;
using System;

[GlobalClass]
public partial class GenerationConfig : Resource
{
    [Export] public int MaxRhythmValue = 6;
    [Export] public int TotalLevelRhythm = 35;
    //[Export] public int MaxRhythmDelta = 3;
}
