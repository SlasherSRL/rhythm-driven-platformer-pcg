using Godot;
using System;

public enum ActionIntensity
{
    Rest,
    Low,
    Medium,
    High
        
}
public static class ActionIntensityHelper
{
    public static ActionIntensity FromRhythm(int rhythm)
    {
        if (rhythm <= 0)
        {
            return ActionIntensity.Rest;
        }
        if (rhythm <= 2)
        {
            return ActionIntensity.Low;
        }
        if (rhythm <= 4)
        {
            return ActionIntensity.Medium;
        }
        return ActionIntensity.High;
    }
}

