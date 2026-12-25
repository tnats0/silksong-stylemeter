using System.Collections.Generic;

namespace Stylemeter.Core
{
    internal sealed partial class StyleEngine
    {
        private const float IslandAmbushWindow = 2f;
        private const int DeepPearlRechargeHitTarget = 7;
        private readonly HashSet<string> sorrowRegionsThisCombo = new HashSet<string>();
        private int deepPearlRechargeRemaining;
        private float islandAmbushUntil = Never;
        private bool islandAmbushPending;
        private bool islandAmbushGiven;
        private bool scoredOnIsland;
        private bool scoredUndersea;
        private bool islandCircuitGiven;
        private bool shoreToShadowGiven;

        public void OnDeepPearlUsed(float now, int hitsLeft)
        {
            Now = now;
            deepPearlRechargeRemaining = hitsLeft == DeepPearlRechargeHitTarget ? hitsLeft : 0;
        }

        public void OnDeepPearlRechargeHit(float now, int before, int after, bool vsBoss)
        {
            Now = now;
            if (deepPearlRechargeRemaining <= 0)
                return;

            if (before != deepPearlRechargeRemaining || after != before - 1)
            {
                ResetDeepPearlRecharge();
                return;
            }

            deepPearlRechargeRemaining = after;
            if (after == 0)
                Give(Bonuses.SevenfoldShell, Begin(null, vsBoss));
        }

        private void ResetDeepPearlRecharge() => deepPearlRechargeRemaining = 0;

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
