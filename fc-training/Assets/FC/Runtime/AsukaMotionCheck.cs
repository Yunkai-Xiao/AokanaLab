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
                var bones = character.GetComponentsInChildren<Transform>();
                Transform Joint(string suffix) => Array.Find(bones, t => t.name == "J_Bip_" + suffix);
                var wrist = Joint("R_Hand");
                var session = new FlightSession();
                var cruise = new FlightInput { Throttle = 1 };
                void Step(FlightInput input)
                {
                    session.Step(input, 1f / 60f);
                    rig.Apply(session.Pose.Body, session.Pose.Flow, 0f, session.Pose.Dynamics, session.Pose.Propulsion, session.Pose.Turn);
                    // A comparison in this direction rejects NaN as well as large displacements.
                    if (!(rig.Head.magnitude < 2f && wrist.position.magnitude < 2f && rig.Heel.magnitude < 2f))
                        throw new InvalidOperationException("A flight pose moved a joint outside the pilot frame.");
                }
                void CheckStreamline()
                {
                    foreach (string side in new[] { "L_", "R_" })
                    {
                        var shoulder = Joint(side+"UpperArm").position;
                        var hip = Joint(side+"UpperLeg").position;
                        var knee = Joint(side+"LowerLeg").position;
                        var foot = Joint(side+"Foot").position;
                        var handPosition = Joint(side+"Hand").position;
                        if (!(Vector3.Distance(handPosition,hip) < .29f &&
                            Vector3.Dot((handPosition-shoulder).normalized,(hip-shoulder).normalized) > .88f))
                            throw new InvalidOperationException("The hand left the outer thigh during ordinary flight.");
                        if (!(Vector3.Angle(knee-hip,foot-knee) < 22f))
                            throw new InvalidOperationException("A knee folded into a running stride.");
                    }
                    var left = Joint("L_Foot").position - Joint("L_UpperLeg").position;
                    var right = Joint("R_Foot").position - Joint("R_UpperLeg").position;
                    if (!(Vector3.Angle(left,right) < 15f && Mathf.Abs(left.z-right.z) < .10f))
                        throw new InvalidOperationException("The skates split fore and aft during acceleration.");
                }
                for (int i = 0; i < 300; i++) { Step(cruise); CheckStreamline(); }
                var hand = wrist.position;
                var heel = rig.Heel;
                float handTravel = 0f, heelTravel = 0f;
                for (int i = 0; i < 140; i++)
                {
                    Step(cruise);
                    handTravel = Mathf.Max(handTravel, (wrist.position - hand).magnitude);
                    heelTravel = Mathf.Max(heelTravel, (rig.Heel - heel).magnitude);
                }
                if (handTravel > .18f || heelTravel > .18f)
                    throw new InvalidOperationException("The hand or skate continued stroking at settled cruise.");
                for (int i = 0; i < 45; i++) { Step(new FlightInput { YawDelta = 2f }); CheckStreamline(); }
                var banked = Joint("C_Chest").rotation;
                for (int i = 0; i < 45; i++) { Step(new FlightInput { YawDelta = -2f }); CheckStreamline(); }
                if (Quaternion.Angle(banked,Joint("C_Chest").rotation) < 25f)
                    throw new InvalidOperationException("The torso failed to roll through the bank reversal.");
                float Offset(string tip, string root) => Joint(tip).position.z - Joint(root).position.z;
                rig.Apply(new System.Numerics.Vector4(1, 0, 0, 0), default, 0f,
                    new System.Numerics.Vector4(0, 0, 1, 0), default);
                if (!(Offset("R_Hand","R_UpperArm") < -.24f && Offset("L_Hand","L_UpperArm") < -.20f &&
                    Mathf.Abs(rig.Heel.x - rig.RightHeel.x) < .44f))
                    throw new InvalidOperationException("The dash failed to close the skate stance and sweep both arms aft.");
                CheckStreamline();
                rig.Apply(new System.Numerics.Vector4(1, 0, 0, 0), new System.Numerics.Vector4(0,0,0,1), 0f, default);
                if (!(Offset("R_Hand","R_UpperArm") > .32f && Offset("L_Hand","L_UpperArm") < -.22f))
                    throw new InvalidOperationException("Touch should send only the scoring hand forward.");
                CheckTurnTiming(rig, Joint);
                Debug.Log("Asuka flight motion check passed.");
            }
            finally { UnityEngine.Object.DestroyImmediate(frame); }
        }

        private static void CheckTurnTiming(AsukaSkeletonFlight rig, Func<string,Transform> joint)
        {
            var pose = new FlightPose();
            var forward = System.Numerics.Vector3.UnitZ;
            void Step(float yaw, float pitch)
            {
                pose.Step(forward*24, System.Numerics.Vector3.UnitX, yaw, default, 1f/60f,
                    false,false,forward,24,pitch, System.Numerics.Vector3.Zero);
                var flow = pose.Flow;
                flow.Z = 0; // Isolate turn follow-through from wind flutter and breathing.
                rig.Apply(pose.Body,flow,0f,pose.Dynamics,pose.Propulsion,pose.Turn);
            }

            Transform root = null, tip = null;
            float longest = 0;
            foreach (Transform child in rig.HeadBone)
            {
                if (!child.name.StartsWith("HairJoint-", StringComparison.Ordinal)) continue;
                float length = 0;
                var end = child;
                while (end.childCount == 1)
                {
                    length += Vector3.Distance(end.position,end.GetChild(0).position);
                    end = end.GetChild(0);
                }
                if (length > longest) { longest = length; root = child; tip = end; }
            }
            if (longest < .20f) throw new InvalidOperationException("No long hair chain for the turn check.");

            var leftShoulder = joint("L_UpperArm");
            var rightShoulder = joint("R_UpperArm");
            var leftHip = joint("L_UpperLeg");
            var rightHip = joint("R_UpperLeg");
            float[] Read() => new[] {
                rig.SightLine.x, (rightShoulder.position-leftShoulder.position).normalized.y,
                (rightHip.position-leftHip.position).normalized.y,
                (root.GetChild(0).position-root.position).normalized.x,
                (tip.position-tip.parent.position).normalized.x, rig.SightLine.y
            };
            for (int i=0;i<90;i++) Step(0,0);
            var straight = Read();
            foreach (int direction in new[] { 1,-1 })
            {
                var start = Read();
                var samples = new float[90][];
                for (int i=0;i<samples.Length;i++) { Step(direction*94,direction*45); samples[i]=Read(); }
                var finish = samples[samples.Length-1];
                int HalfTime(int k)
                {
                    float range = finish[k] - start[k];
                    if (Mathf.Abs(range) < .035f) throw new InvalidOperationException("Turn did not move measured segment "+k);
                    for(int i=0;i<samples.Length;i++)
                        if ((samples[i][k]-start[k])/range >= .5f) return i+1;
                    return samples.Length;
                }
                int head = HalfTime(0), shoulder = HalfTime(1), hip = HalfTime(2);
                int scalp = HalfTime(3), hairEnd = HalfTime(4), gazePitch = HalfTime(5);
                Debug.Log($"FC_TURN_TIMING side={direction} frames head={head} shoulders={shoulder} hips={hip} hairRoot={scalp} hairEnd={hairEnd} gazePitch={gazePitch}");
                if (!(head < shoulder && shoulder < hip && scalp < hairEnd && gazePitch < hip &&
                    direction*(finish[5]-start[5]) > .12f))
                    throw new InvalidOperationException("Turn follow-through failed on the imported skeleton.");
            }
            for (int i=0;i<150;i++) Step(0,0);
            var settled = Read();
            if (Mathf.Abs(settled[3]-straight[3]) > .025f || Mathf.Abs(settled[4]-straight[4]) > .025f)
                throw new InvalidOperationException("The long strand did not settle back into the slipstream.");
        }
    }
}
#endif
