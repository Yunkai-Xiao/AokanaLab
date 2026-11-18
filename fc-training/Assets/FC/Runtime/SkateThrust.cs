using UnityEngine;
using PoseVector = System.Numerics.Vector4;

namespace FC.UnityClient
{
    // Paired lights follow the real boots and brighten together on a straight launch.
    internal sealed class SkateThrust
    {
        private readonly LineRenderer left, right;

        internal SkateThrust(Transform parent, Material material)
        {
            left = Rail("Left skate light", parent, material);
            right = Rail("Right skate light", parent, material);
        }

        private static LineRenderer Rail(string name, Transform parent, Material material)
        {
            var rail = new GameObject(name).AddComponent<LineRenderer>();
            rail.transform.SetParent(parent, false);
            rail.sharedMaterial = material;
            rail.positionCount = 2;
            rail.startWidth = .012f;
            rail.endWidth = .062f;
            rail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rail.receiveShadows = false;
            rail.enabled = false;
            return rail;
        }

        internal void Draw(AsukaSkeletonFlight rig, Vector3 velocity, PoseVector drive, float burst, Color color)
        {
            float speed = velocity.magnitude;
            float power = Mathf.Max(drive.Y, burst) * Mathf.InverseLerp(2, 8, speed);
            bool lit = rig != null && power > .04f;
            left.enabled = right.enabled = lit;
            if (!lit) return;
            Vector3 airflow = -velocity / speed;
            Beam(left, rig.Heel, airflow, Mathf.Max(burst, power * (.8f - .2f * drive.X)), color);
            Beam(right, rig.RightHeel, airflow, Mathf.Max(burst, power * (.8f + .2f * drive.X)), color);
        }

        private static void Beam(LineRenderer rail, Vector3 heel, Vector3 airflow, float power, Color color)
        {
            color.a = power;
            rail.startColor = color;
            rail.endColor = Color.Lerp(color, new Color(1, 1, 1, power), .58f);
            rail.SetPosition(0, heel + airflow * (.09f + .65f * power));
            rail.SetPosition(1, heel);
        }
    }
}
