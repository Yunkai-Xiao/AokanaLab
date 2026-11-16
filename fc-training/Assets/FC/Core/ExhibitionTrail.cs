using System;
using System.Numerics;
using System.Collections.Generic;

namespace FC.Core
{
    // Per-vertex RGBA; both renderers consume quads in exactly the same order.
    public static class ExhibitionTrail
    {
        public delegate void Vertex(Vector3 position, int rgb, byte opacity);

        public static void Draw(IReadOnlyList<Vector3> trail, Vector3 heel, Vector3 eye, int pilot, float seconds, int sampleRate, Vertex emit)
        {
            if (trail.Count < 2) return;
            int color = Pilots.Get(pilot).ContrailRgb;
            int fringe = pilot == 0 ? 0xAD7BFF : pilot == 1 ? 0xFF854B : pilot == 2 ? 0x337FFF : 0xB78BFF;
            var previous = trail[0];
            Vector3 edge = Vector3.Zero, strand = previous;
            float phase = seconds * 2.7f + pilot * 2;
            for (int i = 1; i <= trail.Count; i++)
            {
                Vector3 current = i < trail.Count ? trail[i] : heel;
                Vector3 segment = current - previous;
                if (segment.LengthSquared() < .00001f) continue;
                Vector3 view = eye - current;
                Vector3 normal = Vector3.Cross(segment, view);
                if (normal.LengthSquared() < .00001f) normal = Vector3.UnitY;
                normal = Vector3.Normalize(normal);
                if (Vector3.Dot(normal, edge) < 0) normal = -normal;
                float age = (float)(trail.Count - i) / sampleRate;
                float t = Math.Min(1f, i / 25f) * Math.Min(1f, (8.1f - age) * .6f);
                float width = Math.Clamp(view.Length() * .0028f, .16f, 1.6f)
                    * (.36f + .64f * Math.Min(1, age * 3)) * (.25f + .75f * t);
                Vector3 nextEdge = normal * width;
                float split = Math.Min(1f, age * .9f);
                Vector3 nextStrand = current + nextEdge * (split * (1.75f + .85f * (float)Math.Sin(phase - age * 4.5f)));
                int alpha = (int)(t * 245);
                Strip(previous, current, edge, nextEdge, -1.9f, -.4f, fringe, color, 0, alpha, emit);
                Strip(previous, current, edge, nextEdge, -.4f, .4f, color, color, alpha, alpha, emit);
                Strip(previous, current, edge, nextEdge, .4f, 1.9f, color, fringe, alpha, 0, emit);
                Strip(previous, current, edge, nextEdge, -.13f, .13f, 0xFFFFEF, 0xFFFAFF, alpha, alpha, emit);
                Strip(strand, nextStrand, edge, nextEdge, -.15f, .15f, fringe, fringe, alpha * 3 / 4, alpha * 3 / 4, emit);
                // Brief four-point glints drift just outside the ribbon. Tie emission to race time.
                int sample = (int)Math.Round(seconds * sampleRate) - (trail.Count - i);
                if (sample % 17 == 0 && age > .12f)
                {
                    var offset = nextEdge * ((sample % 5 - 2) * 1.35f);
                    var along = Vector3.Normalize(Vector3.Cross(normal, view)) * width;
                    var center = current + offset;
                    var light = (byte)(alpha * (.55f + .4f * Math.Sin(phase + sample)));
                    Spark(center, along * 1.6f, nextEdge * .22f, color, light, emit);
                    Spark(center, nextEdge, along * .18f, 0xFFF9EC, light, emit);
                }
                previous = current; edge = nextEdge; strand = nextStrand;
            }
        }

        private static void Spark(Vector3 c, Vector3 a, Vector3 b, int rgb, byte alpha, Vertex emit)
        {
            emit(c - a, rgb, 0); emit(c + b, rgb, alpha); emit(c + a, rgb, 0); emit(c - b, rgb, alpha);
        }

        private static void Strip(Vector3 a, Vector3 b, Vector3 ea, Vector3 eb, float left, float right,
            int lColor, int rColor, int lo, int hi, Vertex emit)
        {
            emit(a + ea * left, lColor, (byte)lo); emit(b + eb * left, lColor, (byte)lo);
            emit(b + eb * right, rColor, (byte)hi); emit(a + ea * right, rColor, (byte)hi);
        }
    }
}
