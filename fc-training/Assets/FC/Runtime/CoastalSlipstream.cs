using UnityEngine;
using UnityEngine.Rendering;

namespace FC.UnityClient
{
    internal sealed class CoastalSlipstream
    {
        private struct Wisp
        {
            internal LineRenderer Line;
            internal Vector3 Origin, Axis;
            internal float Age, Lifetime, Length, Opacity;
        }

        private readonly Wisp[] wisps = new Wisp[10];
        private readonly System.Random random = new System.Random(7412);
        private float untilNext;
        private int cursor;

        internal CoastalSlipstream(Transform parent, Material material)
        {
            var root = new GameObject("Coastal air streaks").transform;
            root.SetParent(parent, false);
            var taper = new AnimationCurve(new Keyframe(0f,.1f), new Keyframe(.44f,1f), new Keyframe(1f,.06f));
            for (int i = 0; i < wisps.Length; i++)
            {
                var line = new GameObject("Air streak").AddComponent<LineRenderer>();
                line.transform.SetParent(root, false);
                line.sharedMaterial = material;
                line.shadowCastingMode = ShadowCastingMode.Off;
                line.receiveShadows = false;
                line.widthCurve = taper;
                line.useWorldSpace = true;
                line.positionCount = 3;
                line.enabled = false;
                wisps[i].Line = line;
            }
        }

        private float Range(float a, float b) => Mathf.Lerp(a,b,(float)random.NextDouble());

        internal void Step(Camera view, Vector3 velocity, float amount, float dt)
        {
            if (amount > .03f && (untilNext -= dt) <= 0f)
            {
                ref var w = ref wisps[cursor];
                cursor = (cursor + 1) % wisps.Length;
                // Each filament stays in the air mass. Depth and camera travel create the parallax.
                float x = (cursor % 2 == 0 ? 1f : -1f) * Range(.52f,.90f);
                float y = Range(-.66f,.66f);
                if (cursor % 3 == 0) { float swap = x; x = y; y = swap; }
                w.Origin = view.ViewportToWorldPoint(new Vector3(.5f+x*.5f,.5f+y*.5f,Range(8f,18f)));
                w.Axis = velocity.normalized;
                w.Age = 0f;
                w.Lifetime = Range(.27f,.50f);
                w.Length = Range(.58f,1.6f) * Mathf.Lerp(.8f,1.3f,amount);
                w.Opacity = Range(.35f,.65f);
                w.Line.widthMultiplier = Range(.026f,.052f);
                w.Line.enabled = true;
                untilNext = Range(.78f,1.26f) / Mathf.Lerp(3f,18f,amount);
            }
            for (int i = 0; i < wisps.Length; i++)
            {
                ref var w = ref wisps[i];
                if (!w.Line.enabled) continue;
                w.Age += dt;
                var tip = w.Origin + new Vector3(.58f,.09f,-.26f)*w.Age;
                var screen = view.WorldToViewportPoint(tip);
                if (amount <= .001f || w.Age >= w.Lifetime || screen.z < 1f)
                {
                    w.Line.enabled = false;
                    continue;
                }
                float edge = 2f * Mathf.Max(Mathf.Abs(screen.x-.5f),Mathf.Abs(screen.y-.5f));
                float envelope = Mathf.Sin(Mathf.PI*w.Age/w.Lifetime) * Mathf.InverseLerp(.42f,.72f,edge);
                var tint = new Color(.83f,.95f,1f,amount*w.Opacity*envelope);
                w.Line.startColor = w.Line.endColor = tint;
                var span = w.Axis*w.Length;
                w.Line.SetPosition(0,tip-span);
                w.Line.SetPosition(1,tip-span*.48f+Vector3.up*.013f);
                w.Line.SetPosition(2,tip);
            }
        }
    }
}
