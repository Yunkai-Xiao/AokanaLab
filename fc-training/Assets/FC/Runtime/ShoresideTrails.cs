using System.Collections.Generic;
using FC.Core;
using UnityEngine;

namespace FC.UnityClient
{
    internal sealed class ShoresideTrails : MonoBehaviour
    {
        private readonly List<Vector3> points = new List<Vector3>(11000);
        private readonly List<Color32> colors = new List<Color32>(11000);
        private readonly List<int> indices = new List<int>(16500);
        private ExhibitionTrail.Vertex emit;
        private Mesh mesh;
        private Material material;

        private void Awake()
        {
            emit = AddVertex;
            mesh = new Mesh { name = "Shoreside contrails" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            material = new Material(Resources.Load<Shader>("ExhibitionTrail"));
            gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        internal void Trace(FlightSession flight, int pilot)
        {
            points.Clear(); colors.Clear();
            float elapsed = 600 - flight.MatchSecondsLeft;
            ExhibitionTrail.Draw(flight.PartnerTrail, flight.PartnerHeel, ShoreView.Eye, (pilot+1)%Pilots.Count, elapsed, 24, emit);
            ExhibitionTrail.Draw(flight.HeelTrail, flight.HeelTrailTip, ShoreView.Eye, pilot, elapsed, 30, emit);
            int count = points.Count / 4 * 6;
            for (int i = indices.Count / 6 * 4; i < points.Count; i += 4)
            {
                indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
                indices.Add(i); indices.Add(i + 2); indices.Add(i + 3);
            }
            mesh.Clear();
            mesh.SetVertices(points); mesh.SetColors(colors);
            mesh.SetTriangles(indices, 0, count, 0, true);
        }

        private void AddVertex(System.Numerics.Vector3 point, int rgb, byte opacity)
        {
            points.Add(new Vector3(point.X, point.Y, point.Z));
            colors.Add(new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, opacity));
        }

        private void OnDestroy()
        {
            Destroy(mesh); Destroy(material);
        }
    }
}
