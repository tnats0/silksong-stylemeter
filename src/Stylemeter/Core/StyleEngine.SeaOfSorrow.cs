using System.Collections.Generic;

namespace Stylemeter.Core
{
    internal sealed partial class StyleEngine
    {
        private const float IslandAmbushWindow = 2f;
        private readonly HashSet<string> sorrowRegionsThisCombo = new HashSet<string>();
        private float islandAmbushUntil = Never;
        private bool islandAmbushPending;
        private bool islandAmbushGiven;
        private bool scoredOnIsland;
        private bool scoredUndersea;
        private bool islandCircuitGiven;
        private bool shoreToShadowGiven;

        private void OnAreaChanged(float now, string mapZone)
        {
            Now = now;
            islandAmbushPending = IsSorrowIsland(mapZone);
            islandAmbushGiven = false;
            islandAmbushUntil = islandAmbushPending ? now + IslandAmbushWindow : Never;
        }

        private void RecordSorrowRegion(Scoring scoring)
        {
            if (!Meter.InCombo)
                return;

            var zone = Hero.MapZone;
            if (!IsSorrowRegion(zone))
                return;

            sorrowRegionsThisCombo.Add(zone);
            if (sorrowRegionsThisCombo.Count >= 3 && !islandCircuitGiven)
            {
                islandCircuitGiven = true;
                Give(Bonuses.IslandCircuit, scoring);
            }

            if (IsSorrowIsland(zone))
                scoredOnIsland = true;
            if (zone == "UNDERSEA")
                scoredUndersea = true;
            if (scoredOnIsland && scoredUndersea && !shoreToShadowGiven)
            {
                shoreToShadowGiven = true;
                Give(Bonuses.ShoreToShadow, scoring);
            }
        }

        private void CheckIslandAmbush(Scoring scoring)
        {
            if (!islandAmbushPending || islandAmbushGiven || Now > islandAmbushUntil)
                return;

            islandAmbushGiven = true;
            Give(Bonuses.IslandAmbush, scoring);
        }

        private void ResetSorrowCombo()
        {
            sorrowRegionsThisCombo.Clear();
            scoredOnIsland = false;
            scoredUndersea = false;
            islandCircuitGiven = false;
            shoreToShadowGiven = false;
        }

        private static bool IsSorrowRegion(string mapZone) =>
            IsSorrowIsland(mapZone) || mapZone == "SURFACE" || mapZone == "FRONT_GATE" || mapZone == "UNDERSEA";

        private static bool IsSorrowIsland(string mapZone) =>
            mapZone == "PHARLOOM_BAY" || mapZone == "CORAL_CAVERNS" || mapZone == "KELP_FOREST"
            || mapZone == "BAY_FORT";
    }
}
