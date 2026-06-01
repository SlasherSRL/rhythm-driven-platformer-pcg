using Godot;
using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

public static class RhythmGenerator
{
    public static void GenerateRhythms(List<Chunk> chunks, GenerationConfig config)
    {
        if (chunks == null || chunks.Count == 0)
            return;

        GD.Print("Called the rhythm generator");
        RandomNumberGenerator rng = new RandomNumberGenerator();
        rng.Randomize();

        int chunkCount = chunks.Count;

   
        int sum = 0;
        for (int i = 0; i < chunkCount; i++)
        {
            if (i == 0 || i == chunkCount - 1)
            {
                chunks[i].RhythmValue = 0; 
                continue;
            }

            chunks[i].RhythmValue = rng.RandiRange(1, config.MaxRhythmValue);
            sum += chunks[i].RhythmValue;
        }

        if (sum == 0)
        {
            sum = 1;
        }

        
        float scale = (float)config.TotalLevelRhythm / sum;
        for (int i = 1; i < chunkCount - 1; i++)
        {
            chunks[i].RhythmValue = Mathf.Clamp(
                Mathf.RoundToInt(chunks[i].RhythmValue * scale),
                1,
                config.MaxRhythmValue
            );
        }

       
        int adjustedSum = 0;
        for (int i = 1; i < chunkCount - 1; i++)
            adjustedSum += chunks[i].RhythmValue;

        int diff = config.TotalLevelRhythm - adjustedSum;
        int index = 1; 
        while (diff != 0)
        {
            if (diff > 0 && chunks[index].RhythmValue < config.MaxRhythmValue)
            {
                chunks[index].RhythmValue++;
                diff--;
            }
            else if (diff < 0 && chunks[index].RhythmValue > 1)
            {
                chunks[index].RhythmValue--;
                diff++;
            }
            index++;
            if (index >= chunkCount - 1) index = 1; 
        }
    }
}
