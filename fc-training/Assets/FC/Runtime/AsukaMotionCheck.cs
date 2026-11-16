#if UNITY_EDITOR
using System;
using FC.Core;
using UnityEditor;
using UnityEngine;

namespace FC.UnityClient
{
    // Run against the imported skinned model in Unity's runtime. A simulation-only
    // test cannot detect invalid bone transforms or a frozen rendered pose.
    internal static class AsukaMotionCheck
    {
        [MenuItem("FC/Verify Asuka flight motion")]
        public static void Run()
        {
            var frame = new GameObject("Flight pose verification");
            try
            {
                var character = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("AsukaRig"), frame.transform);
                var rig = new AsukaSkeletonFlight(frame.transform, character.transform);
                var wrist = Array.Find(character.GetComponentsInChildren<Transform>(), t => t.name == "J_Bip_R_Hand");
                var session = new FlightSession();
                var cruise = new FlightInput { Throttle = 1 };
                void Step(FlightInput input)
                {
                    session.Step(input, 1f / 60f);
                    rig.Apply(session.Pose.Body, session.Pose.Flow, 0f, session.Pose.Dynamics);
                    // A comparison in this direction rejects NaN as well as large displacements.
                    if (!(rig.Head.magnitude < 2f && wrist.position.magnitude < 2f && rig.Heel.magnitude < 2f))
                        throw new InvalidOperationException("A flight pose moved a joint outside the pilot frame.");
                }
                for (int i = 0; i < 300; i++) Step(cruise);
                var hand = wrist.position;
                var heel = rig.Heel;
                float handTravel = 0f, heelTravel = 0f;
                for (int i = 0; i < 140; i++)
                {
                    Step(cruise);
                    handTravel = Mathf.Max(handTravel, (wrist.position - hand).magnitude);
                    heelTravel = Mathf.Max(heelTravel, (rig.Heel - heel).magnitude);
                }
                if (handTravel < .015f || heelTravel < .015f)
                    throw new InvalidOperationException("The wrist or skate froze in steady flight.");
                for (int i = 0; i < 45; i++) Step(new FlightInput { YawDelta = 2f });
                hand = wrist.position;
                for (int i = 0; i < 45; i++) Step(new FlightInput { YawDelta = -2f });
                if ((wrist.position - hand).magnitude < .06f)
                    throw new InvalidOperationException("The leading arm did not respond to a bank reversal.");
                Debug.Log("Asuka flight motion check passed.");
            }
            finally { UnityEngine.Object.DestroyImmediate(frame); }
        }
    }
}
#endif
