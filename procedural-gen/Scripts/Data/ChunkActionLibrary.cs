using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public static class ChunkActionLibrary 
{
    private static readonly List<ChunkActionTemplate> Templates = new()
    {
        // REST
        new ChunkActionTemplate(
            ChunkActionType.Flat,
            new Vector2I(1, 4),
            new Vector2I(0, 0),
            baseCost: 0
        ) //flat sections
        {
            intensity = ActionIntensity.Rest,
            category = ActionCategory.Horizontal
        },
        new ChunkActionTemplate(
            ChunkActionType.ShortRampUp,
            new Vector2I(1, 1),
            new Vector2I(-1, -1),
            baseCost: 0
        )// short ramps
        {
            intensity = ActionIntensity.Rest,
            category = ActionCategory.Horizontal
        },


        new ChunkActionTemplate(
            ChunkActionType.LongRampUp,
            new Vector2I(2, 2),
            new Vector2I(-1, -1),
            baseCost: 0
        ) //long ramps
        {
            intensity = ActionIntensity.Rest,
            category = ActionCategory.Horizontal
        },
        new ChunkActionTemplate(
            ChunkActionType.ShortRampDown,
            new Vector2I(1, 1),       // xTiles
            new Vector2I(1, 1),       // yTiles positive = down
            baseCost: 0
        )
        {
            intensity = ActionIntensity.Rest,
            category = ActionCategory.Horizontal
        },
        
        // Long ramp down
        new ChunkActionTemplate(
            ChunkActionType.LongRampDown,
            new Vector2I(2, 2),
            new Vector2I(1, 1),
            baseCost: 0
        )
        {
            intensity = ActionIntensity.Rest,
            category = ActionCategory.Horizontal
        },
        new ChunkActionTemplate(
            ChunkActionType.HeightChangeDown,
            new Vector2I(0, 0),
            new Vector2I(1, 2),
            baseCost: 0
        ) //Drop downs
        {
            intensity = ActionIntensity.Rest,

            category = ActionCategory.Vertical
        },
        new ChunkActionTemplate(
            ChunkActionType.HeightChangeDown,
            new Vector2I(0, 0),
            new Vector2I(2, 3),
            baseCost: 0
        ) //Drop downs
        {
            intensity = ActionIntensity.Rest,

            category = ActionCategory.Vertical
        },

        // LOW
        new ChunkActionTemplate(
            ChunkActionType.Gap,
            new Vector2I(1, 2), //empty tiles only,
            new Vector2I(0, 0),
            baseCost: 1
        ) //short flat gaps
        {
            intensity = ActionIntensity.Low,
            category = ActionCategory.Horizontal
        },

         new ChunkActionTemplate(
            ChunkActionType.HeightChangeUp,
            new Vector2I(0, 0),
            new Vector2I(-3, -2),
            baseCost: 1
        ) 
        {
            intensity = ActionIntensity.Low,

            category = ActionCategory.Vertical
        },
          new ChunkActionTemplate(
            ChunkActionType.HeightChangeDown,
            new Vector2I(0, 0),
            new Vector2I(4, 6),
            baseCost: 1
        ) //Drop downs
        {
            intensity = ActionIntensity.Low,

            category = ActionCategory.Vertical
        },

        // MEDIUM
        new ChunkActionTemplate(
            ChunkActionType.Gap,
            new Vector2I(3, 4),
            new Vector2I(0, 0),
            baseCost: 2
        ) // medium sized gaps
        {
            intensity = ActionIntensity.Medium,
            category = ActionCategory.Horizontal
        },

       
        new ChunkActionTemplate(
            ChunkActionType.Gap,
            new Vector2I(3, 4),
            new Vector2I(-2, -1),
            baseCost: 3
        ) // large gaps
        {
            intensity = ActionIntensity.High,
            category = ActionCategory.Horizontal
        },
        new ChunkActionTemplate(
            ChunkActionType.Gap,
            new Vector2I(5, 6),
            new Vector2I(0, 0),
            baseCost: 3
        ) // large gaps
        {
            intensity = ActionIntensity.High,
            category = ActionCategory.Horizontal
        },
        new ChunkActionTemplate(
            ChunkActionType.Gap,
            new Vector2I(5, 6),
            new Vector2I(1, 3),
            baseCost: 4
        ) // large gaps
        {
            intensity = ActionIntensity.High,
            category = ActionCategory.Horizontal
        },
        new ChunkActionTemplate(
            ChunkActionType.Gap,
            new Vector2I(6, 7),
            new Vector2I(4, 6),
            baseCost: 5
        ) // large gaps
        {
            intensity = ActionIntensity.High,
            category = ActionCategory.Horizontal
        },
    };
    public static List<ChunkActionTemplate> GetTemplates(ActionIntensity intensity,ActionCategory category)
    {
        return Templates
            .Where(t => t.intensity <= intensity && t.category == category)
            .ToList();
    }
    
}
