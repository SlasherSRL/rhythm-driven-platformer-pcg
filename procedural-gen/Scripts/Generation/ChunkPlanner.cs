using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public static class ChunkPlanner
{
    public static void PlanChunk(Chunk chunk, RandomNumberGenerator rng)
    {
        chunk.actions.Clear();
        int remainingTiles = chunk.WidthTiles;
        int remainingBudget = chunk.RhythmValue;
        int currentHeight = chunk.EntryHeightTile;
        int targetHeight = chunk.ExitHeightTile;
        int ceilingTile = chunk.minHeightTile + 1;
        int floorTile = chunk.maxHeightTile - 1;

        ActionIntensity intensity = ActionIntensityHelper.FromRhythm(chunk.RhythmValue);
        //GD.Print($"--- Planning Chunk {chunk.Index}: Target intensity = {intensity}, Entry={currentHeight}, Exit={targetHeight}, Width={remainingTiles} ---");

        
        while (remainingTiles > 0)
        {
            int remainingHeightDelta = targetHeight - currentHeight;

           // GD.Print($"\nRemainingTiles={remainingTiles}, RemainingBudget={remainingBudget}, CurrentHeight={currentHeight}, RemainingHeightDelta={remainingHeightDelta}");
            // Get all allowed candidates
            List<ChunkActionTemplate> candidates = new();
           
            
            
           
            candidates.AddRange(GetAllowedTemplates(intensity, ActionCategory.Horizontal));
            candidates.AddRange(GetAllowedTemplates(intensity, ActionCategory.Vertical));
           // GD.Print($"Initial candidates: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
            List<ChunkActionTemplate> initialCandidates = new(candidates);
            candidates = candidates.Where(t => t.baseCost <= remainingBudget).ToList();
           // GD.Print($"After budget filter: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
            List<ChunkActionTemplate> afterBudget = new(candidates);

            // Remove candidates wider than remaining tiles
            candidates = candidates.Where(t => t.xRange.X <= remainingTiles).ToList();
            //GD.Print($"After width filter: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
            List<ChunkActionTemplate> afterWidth = new(candidates);
            candidates = candidates.Where(t =>
                currentHeight + t.yRange.X >= ceilingTile &&
                currentHeight + t.yRange.Y <= floorTile
            ).ToList();
           // GD.Print($"After height filter: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
            List<ChunkActionTemplate> afterHeight = new(candidates);

            if (remainingHeightDelta == 0)
            {
                candidates = candidates.Where(t => t.category != ActionCategory.Vertical).ToList();
               // GD.Print($"After remainingHeightDelta==0 filter: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
            }

            //whats the last action
            ChunkAction? lastAction = chunk.actions.Count > 0 ? chunk.actions[^1] : null;

            bool isFirstAction = chunk.actions.Count == 0;

            //more constraints
            candidates = candidates.Where(t =>
                IsActionAllowed(
                    t,
                    remainingHeightDelta,
                    lastAction,
                    isFirstAction,
                    intensity
                )
            ).ToList();
           // GD.Print($"After IsActionAllowed filter: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
            List<ChunkActionTemplate> afterAllowed = new(candidates);
            candidates = candidates.Where(t =>
            {
                int worstY = remainingHeightDelta < 0
                    ? t.yRange.Y
                    : t.yRange.X;

                int estimatedHeight = currentHeight + worstY;
                int tilesAfter = remainingTiles - t.xRange.Y;
                int deltaAfter = targetHeight - estimatedHeight;
                bool recoverable = CanRecoverHeight(deltaAfter, tilesAfter, intensity);
                if (!recoverable)
                {
                    //GD.Print($"Eliminating {t.Type} due to unrecoverable height. EstimatedHeight={estimatedHeight}, DeltaAfter={deltaAfter}, TilesAfter={tilesAfter}");
                }
                return recoverable;

            }).ToList();
           // GD.Print($"After CanRecoverHeight filter: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");

            if (candidates.Count == 0)
            {
                GD.Print("No candidates left, fallback to Flat");
                GD.Print($"FALLBACK at height {currentHeight} → exit {targetHeight} (Δ={remainingHeightDelta})");

                GD.Print($"RemainingTiles={remainingTiles}, RemainingBudget={remainingBudget}, CurrentHeight={currentHeight}, RemainingHeightDelta={remainingHeightDelta}");
                    GD.Print($"Initial candidates: {string.Join(", ", initialCandidates.Select(c => c.Type.ToString()))}");
                    GD.Print($"After budget filter: {string.Join(", ", afterBudget.Select(c => c.Type.ToString()))}");
                    GD.Print($"After width filter: {string.Join(", ", afterWidth.Select(c => c.Type.ToString()))}");
                    GD.Print($"After height filter: {string.Join(", ", afterHeight.Select(c => c.Type.ToString()))}");
                    GD.Print($"After IsActionAllowed: {string.Join(", ", afterAllowed.Select(c => c.Type.ToString()))}");
                    GD.Print($"After CanRecoverHeight: {string.Join(", ", candidates.Select(c => c.Type.ToString()))}");
               
                chunk.actions.Add(new ChunkAction
                {
                    Type = ChunkActionType.Flat,
                    xTiles = remainingTiles,
                    yTiles = 0,
                    cost = 0
                });
                break;
            }
            
            //weigh each action
            List<float> weights = new();
            float totalWeight = 0f;
            foreach (var t in candidates)
            {
                float w = ComputeWeight(
                    t,
                    currentHeight,
                    targetHeight,
                    remainingTiles,
                    remainingBudget
                );
                weights.Add(w);
                totalWeight += w;
            }


            float roll = rng.Randf() * totalWeight;
            float accum = 0f;
            ChunkActionTemplate chosen = candidates[0]; 
            for (int i = 0; i < candidates.Count; i++)
            {
                accum += weights[i];
                if (roll <= accum)
                {
                    chosen = candidates[i];
                    break;
                }
            }
            ChunkAction action = chosen.CreateAction(rng);

            

            // Clamp xTiles to remaining
            if (action.xTiles > remainingTiles)
            {
                action.xTiles = remainingTiles;
            }
               
            
            // Clamp yTiles so we don’t overshoot
            int projectedHeight = currentHeight + action.yTiles;
            if ((remainingHeightDelta < 0 && projectedHeight < targetHeight) ||
                (remainingHeightDelta > 0 && projectedHeight > targetHeight))
            {
                action.yTiles = remainingHeightDelta;
            }

            

            // Add action and update state
            chunk.actions.Add(action);
            remainingTiles -= action.xTiles;
            remainingBudget -= action.cost;
            currentHeight += action.yTiles;

           // GD.Print($"Chosen action: {action.Type}, xTiles={action.xTiles}, yTiles={action.yTiles}, NewCurrentHeight={currentHeight}, RemainingTiles={remainingTiles}, Budget={remainingBudget}");
        }

       // GD.Print($"--- Finished Chunk {chunk.Index} ---\n");
    }
    private static List<ChunkActionTemplate> GetAllowedTemplates(ActionIntensity intensity,ActionCategory category)
    {
        // Always allow Rest actions
        List<ChunkActionTemplate> allowed = ChunkActionLibrary.GetTemplates(ActionIntensity.Rest,category);

        // Add all templates <= current intensity
        if (intensity >= ActionIntensity.Low)
        {
            allowed.AddRange(ChunkActionLibrary.GetTemplates(ActionIntensity.Low, category));
        }
        if (intensity >= ActionIntensity.Medium)
        {
            allowed.AddRange(ChunkActionLibrary.GetTemplates(ActionIntensity.Medium, category));
        }
        if (intensity >= ActionIntensity.High)
        {
            allowed.AddRange(ChunkActionLibrary.GetTemplates(ActionIntensity.High, category));
        }
        return allowed;
    }
    static float ComputeWeight(ChunkActionTemplate t,int currentHeight,int targetHeight, int remainingTiles,int remainingBudget)
    {
        float weight = 1f;
        int remainingHeightDelta = targetHeight - currentHeight;

        if (ChangesHeight(t))
        {
            // Estimate vertical movement (midpoint of range)
            int yEstimate = (t.yRange.X + t.yRange.Y) / 2;
            int afterDelta = Math.Abs(targetHeight - (currentHeight + yEstimate));

            int beforeDelta = Math.Abs(remainingHeightDelta);

            if (afterDelta < beforeDelta)
            {
                weight += 4f; // strong incentive
            }
            else
            {
                weight *= 0.4f; // discourage wrong direction
            }
        }

        //favor spending budget if reached correct height
        if (remainingHeightDelta == 0 &&remainingBudget > 0 &&t.baseCost > 0 &&t.category == ActionCategory.Horizontal)
        {
            
            weight += 3f;
        }

       //try spend budget if you have remaining
        if (t.baseCost > 0 && remainingBudget > 0)
        {
            float pressure = (float)remainingBudget / Math.Max(1, remainingTiles);
            weight += pressure * 2f;
        }

        //if end of chunk and need to move up or down, HIGH PRIO
        if (remainingTiles <= 3 && remainingHeightDelta != 0 && t.category == ActionCategory.Vertical)
        {
            weight += 6f;
        }





        return Math.Max(weight, 0.05f);
    }
    static bool CanRecoverHeight(int heightDelta,int tilesLeft, ActionIntensity intensity)
    {
        if (heightDelta == 0)
        {
            return true;
        }
        int maxPerTile = intensity switch
        {
            ActionIntensity.High => 1,
            ActionIntensity.Medium => 1,
            _ => 1
        };

        int maxRecoverable = tilesLeft * maxPerTile;
        return Math.Abs(heightDelta) <= maxRecoverable;
    }
    static ActionCategory GetCategory(ChunkActionType type)
    {
        return type switch
        {
            ChunkActionType.HeightChangeUp => ActionCategory.Vertical,
            ChunkActionType.HeightChangeDown => ActionCategory.Vertical,
            _ => ActionCategory.Horizontal
        };
    }
    static bool IsActionAllowed(ChunkActionTemplate t,int remainingHeightDelta,ChunkAction lastAction,bool isFirstAction,ActionIntensity intensity)
    {
        if (isFirstAction)
        {
            if (t.Type == ChunkActionType.Gap)
                return false;
        }

        if (lastAction != null)
        {
            var lastCategory = GetCategory(lastAction.Type);

            // ---- Gap rules ----
            if (lastAction.Type == ChunkActionType.Gap)
            {
                // No gap after gap
                if (t.Type == ChunkActionType.Gap)
                {
                    return false;
                }
                // No height change after gap
                if (t.category == ActionCategory.Vertical)
                {
                    return false;
                }
            }

            // ---- Vertical chaining ----
            if (lastCategory == ActionCategory.Vertical)
            {
                // No vertical after vertical
                if (t.category == ActionCategory.Vertical)
                {
                    return false;
                }
                // No long gaps after height change
                if (t.Type == ChunkActionType.Gap && intensity >= ActionIntensity.Medium)
                {
                    return false;
                }
            }
        }
        if(remainingHeightDelta==0&& ChangesHeight(t))
        {
            return false;
        }

        // Height direction sanity
        if ((t.Type == ChunkActionType.ShortRampUp||t.Type==ChunkActionType.LongRampUp) && remainingHeightDelta >= 0)
        {
            return false;
        }


        if ((t.Type == ChunkActionType.ShortRampDown|| t.Type==ChunkActionType.LongRampDown) && remainingHeightDelta <= 0)
        {
            return false;
        }
        if (t.Type == ChunkActionType.HeightChangeUp && remainingHeightDelta >= 0)
        {
            return false;
        }
        if (t.Type == ChunkActionType.HeightChangeDown && remainingHeightDelta <= 0)
        {
            return false;
        }
        return true;
    }
    static bool ChangesHeight(ChunkActionTemplate t)
    {
        return t.yRange.X != 0 || t.yRange.Y != 0;
    }

    public static void DebugPrintChunkActions(Chunk chunk)
    {
        int currentHeight = chunk.EntryHeightTile;
        GD.Print($"--- Chunk {chunk.Index} --- EntryHeight={chunk.EntryHeightTile}, ExitHeight={chunk.ExitHeightTile}, Rhythm={chunk.RhythmValue}");
        foreach (var action in chunk.actions)
        {
            GD.Print($"Action: {action.Type}, xTiles={action.xTiles}, yTiles={action.yTiles}, cost={action.cost}, currentHeight={currentHeight}");
            currentHeight += action.yTiles;
        }
        GD.Print("-------------------------");
    }
}
