using System;
using UnityEngine;
using Verse;

namespace FreshQuests
{
    /// <summary>The trader's question mark, with the same pulse but in cyan, for people a quest wants the player to talk to.</summary>
    [StaticConstructorOnStartup]
    public static class QuestMark
    {
        /// <summary>
        /// Turns the yellow of the game's question mark into cyan. It multiplies the picture's colors, which have
        /// little blue, so blue is above 1. The outline stays dark, which keeps the mark as thin as the trader's.
        /// </summary>
        private static readonly Color Tint = new(0f, 1.04f, 4.5f);

        private static readonly MaterialPropertyBlock Properties = new();

        /// <summary>Draws the mark above someone on the map that's being shown. Call it every frame.</summary>
        public static void Draw(Pawn pawn)
        {
            if (!pawn.Spawned || pawn.Position.Fogged(pawn.Map))
            {
                return;
            }
            // The position, size, and pulse match OverlayDrawer's question mark.
            Vector3 position = pawn.DrawPos;
            position.x += pawn.def.size.x - 0.52f;
            position.y = AltitudeLayer.MetaOverlays.AltitudeFor() + 0.22f;
            position.z += pawn.def.size.z - 0.45f;
            double wave = Math.Sin((Time.realtimeSinceStartup + 397f * (pawn.thingIDNumber % 571)) * 4f);
            float alpha = 0.3f + ((float)wave + 1f) * 0.5f * 0.7f;
            // Set here because the game's shared materials limit colors to 1.
            Properties.SetColor(ShaderPropertyIDs.Color, new Color(Tint.r, Tint.g, Tint.b, alpha));
            Material material = MaterialPool.MatFrom("UI/Overlays/QuestionMark", ShaderDatabase.MetaOverlay);
            Graphics.DrawMesh(MeshPool.plane05, Matrix4x4.Translate(position), material, 0, null, 0, Properties);
        }
    }
}
