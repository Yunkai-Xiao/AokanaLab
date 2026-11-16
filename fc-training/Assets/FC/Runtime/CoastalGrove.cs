using FC.Core;
using UnityEngine;

namespace FC.UnityClient
{
    internal sealed class CoastalGrove : MonoBehaviour
    {
        private Mesh grove;
        private Material foliage;

        internal void Populate()
        {
            int count = Coast.TreeBases.Count;
            var roots = new Vector3[count * 4];
            var offsets = new Vector2[roots.Length];
            var uv = new Vector2[roots.Length];
            var triangles = new int[count * 6];
            var bounds = new Bounds();
            for (int i = 0; i < count; i++)
            {
                var p = Coast.TreeBases[i];
                var root = new Vector3(p.X, p.Y, p.Z);
                float h = Coast.TreeHeights[i];
                root.y -= h * .025f;
                bounds.Encapsulate(new Bounds(root, Vector3.one * h * 2.3f));
                int start = i * 4;
                for (int corner = 0; corner < 4; corner++)
                {
                    bool right = corner >= 2, upper = corner == 1 || corner == 2;
                    roots[start + corner] = root;
                    offsets[start + corner] = new Vector2((right ? .51f : -.51f) * h, upper ? h : 0);
                    float u = (i % 2) * .5f + (right ? .4992f : .0008f);
                    float v = (i % 4 < 2 ? .5f : 0) + (upper ? .4992f : .0008f);
                    uv[start + corner] = new Vector2(u, v);
                }
                int t = i * 6;
                triangles[t] = triangles[t + 3] = start;
                triangles[t + 1] = start + 1;
                triangles[t + 2] = triangles[t + 4] = start + 2;
                triangles[t + 5] = start + 3;
            }
            grove = new Mesh { name = "Coastal treeline", vertices = roots, uv = uv, uv2 = offsets, triangles = triangles, bounds = bounds };
            foliage = new Material(Resources.Load<Shader>("CoastalFoliage")) { mainTexture = Resources.Load<Texture2D>("CoastalTrees") };
            gameObject.AddComponent<MeshFilter>().sharedMesh = grove;
            gameObject.AddComponent<MeshRenderer>().sharedMaterial = foliage;
        }

        private void OnDestroy() { Destroy(grove); Destroy(foliage); }
    }
}
