using System;
using System.Collections.Generic;
using UnityEngine;
using PoseVector = System.Numerics.Vector4;

namespace FC.UnityClient
{
    // Drives the deform bones of the imported, skin-weighted avatar in the simulation's +Z flight frame.
    internal sealed class AsukaSkeletonFlight
    {
        private readonly Transform frame, model, hips, spine, chest, upperChest, neck, leftEye, rightEye;
        private readonly Transform leftIris, rightIris;
        private readonly Quaternion upright, gazeRest, chestBind, hipsBind;
        private readonly Vector3 rootAtHips, heelOffset, rightHeelOffset;
        private readonly Dictionary<string, Transform> nodes = new Dictionary<string, Transform>();
        private readonly List<JointRest> joints = new List<JointRest>();
        private readonly List<HairStrand> hair = new List<HairStrand>();
        private readonly List<FaceShape> expressions = new List<FaceShape>();
        private readonly Side left, right;

        internal GameObject Character => model.gameObject;
        internal Transform HeadBone { get; }
        internal Vector3 SightLine => HeadBone.rotation * gazeRest * Vector3.forward;
        internal Vector3 Head => (leftEye.position + rightEye.position) * .5f;
        internal Vector3 Heel => left.Foot.TransformPoint(heelOffset);
        internal Vector3 RightHeel => right.Foot.TransformPoint(rightHeelOffset);

        private readonly struct JointRest
        {
            internal readonly Transform Bone;
            internal readonly Quaternion Rotation;
            internal JointRest(Transform bone) { Bone = bone; Rotation = bone.localRotation; }
        }

        private sealed class Side
        {
            internal Transform Shoulder, UpperArm, LowerArm, Hand, Index, Middle, Little;
            internal Transform Thigh, Shin, Foot, Toe;
            internal Quaternion PalmBasis;
            internal float UpperArmLength, ForearmLength;
            internal readonly List<FingerJoint> Fingers = new List<FingerJoint>();
        }

        private readonly struct FingerJoint
        {
            internal readonly Transform Bone;
            internal readonly Quaternion Rest;
            internal readonly Vector3 Axis;
            internal readonly float Bend, Spread;
            internal readonly Vector3 SpreadAxis;
            internal FingerJoint(Transform bone, Vector3 axis, float bend, Vector3 spreadAxis, float spread)
            {
                Bone = bone; Rest = bone.localRotation; Axis = axis; Bend = bend;
                SpreadAxis = spreadAxis; Spread = spread;
            }
        }

        private sealed class HairStrand
        {
            internal Transform[] Bones;
            internal Vector3[] RestDirections;
            internal float Airflow;
        }

        private enum Expression { Blink, Smile, PartLips, LiftBrows, SmileEyes, Joy }

        private readonly struct FaceShape
        {
            internal readonly SkinnedMeshRenderer Renderer;
            internal readonly int Index;
            internal readonly float FullWeight;
            internal readonly Expression Kind;
            internal FaceShape(SkinnedMeshRenderer renderer, int index, Expression kind)
            {
                Renderer = renderer; Index = index; Kind = kind;
                var mesh = renderer.sharedMesh;
                FullWeight = mesh.GetBlendShapeFrameWeight(index, mesh.GetBlendShapeFrameCount(index) - 1);
            }
        }

        internal AsukaSkeletonFlight(Transform frame, Transform model)
        {
            this.frame = frame;
            this.model = model;
            foreach (var node in model.GetComponentsInChildren<Transform>(true)) nodes[node.name] = node;
            hips = Bone("J_Bip_C_Hips");
            spine = Bone("J_Bip_C_Spine");
            chest = Bone("J_Bip_C_Chest");
            upperChest = Bone("J_Bip_C_UpperChest");
            neck = Bone("J_Bip_C_Neck");
            HeadBone = Bone("J_Bip_C_Head");
            leftEye = Bone("J_Adj_L_FaceEyeSet");
            rightEye = Bone("J_Adj_R_FaceEyeSet");
            leftIris = Bone("J_Adj_L_FaceEye");
            rightIris = Bone("J_Adj_R_FaceEye");

            // The source stands facing -Z. Derive forward from both feet so import-axis corrections
            // don't mirror her anatomy or require hard-coded joint-local rotation axes.
            var ankle = Bone("J_Bip_L_Foot");
            var toe = Bone("J_Bip_L_ToeBase");
            var otherAnkle = Bone("J_Bip_R_Foot");
            var up = model.up;
            var forward = Vector3.ProjectOnPlane(toe.position - ankle.position +
                Bone("J_Bip_R_ToeBase").position - otherAnkle.position, up).normalized;
            float eyeHeight = Vector3.Dot(Head - (toe.position + Bone("J_Bip_R_ToeBase").position) * .5f, up);
            model.localScale *= 1.50f / eyeHeight;
            model.rotation = frame.rotation * Quaternion.Inverse(Quaternion.LookRotation(forward, up)) * model.rotation;
            upright = model.localRotation;
            gazeRest = Quaternion.Inverse(HeadBone.rotation) * frame.rotation;
            chestBind = Quaternion.Inverse(frame.rotation) * upperChest.rotation;
            hipsBind = Quaternion.Inverse(frame.rotation) * hips.rotation;
            rootAtHips = model.localPosition - frame.InverseTransformPoint(hips.position);

            foreach (var joint in new[] { hips, spine, chest, upperChest, neck, HeadBone, leftIris, rightIris }) joints.Add(new JointRest(joint));
            left = BindSide("L"); right = BindSide("R");
            heelOffset = left.Foot.InverseTransformVector(frame.TransformVector(new Vector3(-.015f, -.035f, -.042f)));
            rightHeelOffset = right.Foot.InverseTransformVector(frame.TransformVector(new Vector3(.015f, -.035f, -.042f)));
            foreach (Transform child in HeadBone)
                if (child.name.StartsWith("HairJoint-", StringComparison.Ordinal)) BindHair(child);
            foreach (var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                // Her outstretched hand and wind-swept hair leave the standing bind-pose bounds.
                renderer.updateWhenOffscreen = true;
                var mesh = renderer.sharedMesh;
                if (!mesh) continue;
                for (int i = 0; i < mesh.blendShapeCount; i++)
                {
                    string name = mesh.GetBlendShapeName(i);
                    if (name.EndsWith("Fcl_EYE_Close", StringComparison.Ordinal)) expressions.Add(new FaceShape(renderer, i, Expression.Blink));
                    if (name.EndsWith("Fcl_MTH_Fun", StringComparison.Ordinal)) expressions.Add(new FaceShape(renderer, i, Expression.Smile));
                    if (name.EndsWith("Fcl_MTH_A", StringComparison.Ordinal)) expressions.Add(new FaceShape(renderer, i, Expression.PartLips));
                    if (name.EndsWith("Fcl_BRW_Fun", StringComparison.Ordinal)) expressions.Add(new FaceShape(renderer, i, Expression.LiftBrows));
                    if (name.EndsWith("Fcl_EYE_Joy", StringComparison.Ordinal)) expressions.Add(new FaceShape(renderer, i, Expression.SmileEyes));
                    if (name.EndsWith("Fcl_ALL_Joy", StringComparison.Ordinal)) expressions.Add(new FaceShape(renderer, i, Expression.Joy));
                }
            }
            Apply(default, default, 0f, default);
        }

        private Transform Bone(string name)
        {
            if (!nodes.TryGetValue(name, out var transform)) throw new InvalidOperationException("Asuka rig is missing " + name);
            return transform;
        }

        private Side BindSide(string side)
        {
            string prefix = "J_Bip_" + side + "_";
            var limb = new Side
            {
                Shoulder = Bone(prefix + "Shoulder"),
                UpperArm = Bone(prefix + "UpperArm"),
                LowerArm = Bone(prefix + "LowerArm"),
                Hand = Bone(prefix + "Hand"),
                Index = Bone(prefix + "Index1"),
                Middle = Bone(prefix + "Middle1"),
                Little = Bone(prefix + "Little1"),
                Thigh = Bone(prefix + "UpperLeg"),
                Shin = Bone(prefix + "LowerLeg"),
                Foot = Bone(prefix + "Foot"),
                Toe = Bone(prefix + "ToeBase")
            };
            limb.UpperArmLength = Vector3.Distance(limb.UpperArm.position, limb.LowerArm.position);
            limb.ForearmLength = Vector3.Distance(limb.LowerArm.position, limb.Hand.position);
            var fingers = limb.Middle.position - limb.Hand.position;
            var dorsal = Vector3.Cross(limb.Little.position - limb.Index.position, fingers).normalized;
            if (Vector3.Dot(dorsal, frame.up) < 0) dorsal = -dorsal;
            limb.PalmBasis = Quaternion.Inverse(limb.Hand.rotation) * Quaternion.LookRotation(fingers, dorsal);
            foreach (var finger in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
                for (int j = 1; j <= 3; j++)
                {
                    var joint = Bone(prefix + finger + j);
                    var line = joint.GetChild(0).position - joint.position;
                    var axis = joint.InverseTransformDirection(Vector3.Cross(line, -dorsal).normalized);
                    float bend = finger == "Thumb" ? 8 : finger == "Little" ? 25 : finger == "Index" ? 14 : 20;
                    float spread = j == 1 ? Vector3.Dot(Vector3.Cross(dorsal, line.normalized),
                        joint.position - limb.Middle.position) * 135f : 0f;
                    limb.Fingers.Add(new FingerJoint(joint, axis, bend * (j == 3 ? .55f : 1f),
                        joint.InverseTransformDirection(dorsal), Mathf.Clamp(spread, -8f, 8f)));
                }
            foreach (var joint in new[] { limb.Shoulder, limb.UpperArm, limb.LowerArm, limb.Hand, limb.Thigh, limb.Shin, limb.Foot })
                joints.Add(new JointRest(joint));
            return limb;
        }

        private void BindHair(Transform root)
        {
            var bones = new List<Transform>();
            var dirs = new List<Vector3>();
            float length = 0;
            for (var bone = root; bone.childCount == 1; bone = bone.GetChild(0))
            {
                var delta = bone.GetChild(0).position - bone.position;
                if (delta.sqrMagnitude < .000001f) break;
                bones.Add(bone);
                dirs.Add(HeadBone.InverseTransformDirection(delta.normalized));
                joints.Add(new JointRest(bone));
                length += delta.magnitude;
            }
            if (bones.Count > 0) hair.Add(new HairStrand
            {
                Bones = bones.ToArray(),
                RestDirections = dirs.ToArray(),
                Airflow = Mathf.SmoothStep(.035f, .98f, Mathf.InverseLerp(.090f, .27f, length))
            });
        }

        private readonly struct Motion
        {
            internal readonly float Speed, Bank, Climb, Brake, Reach, DelayedBank, Dash, Impact;
            internal readonly float Tuck, Balance, Follow, Breath, Effort;

            internal Motion(in PoseVector body, in PoseVector flow, in PoseVector dynamics, in PoseVector propulsion)
            {
                Speed = Mathf.Clamp01(body.X);
                Bank = body.Y;
                Climb = body.Z;
                Impact = dynamics.W;
                Brake = Mathf.Max(body.W, .84f * Impact);
                Reach = flow.W;
                DelayedBank = dynamics.Y;
                Dash = dynamics.Z;
                Effort = Mathf.Clamp01(propulsion.Y);
                Tuck = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.06f, .86f, Speed));
                Tuck = Mathf.Max(Tuck, .57f * Effort) * (1f - .87f * Brake);
                float balanceAmplitude = (1f - .78f * Tuck) * (1f - .74f * Dash) * (1f - .45f * Impact);
                Balance = WeightShift(flow.Z) * balanceAmplitude;
                Follow = WeightShift(flow.Z - 2.2f) * balanceAmplitude;
                Breath = Mathf.Sin(flow.Z * .43f);
            }

            private static float WeightShift(float phase) =>
                .70f * Mathf.Sin(phase * .22f) + .30f * Mathf.Sin(phase * .37f + .8f);
        }

        internal void Apply(in PoseVector body, in PoseVector flow, float scoreSmile, in PoseVector dynamics,
            PoseVector propulsion = default, PoseVector turn = default)
        {
            foreach (var joint in joints) joint.Bone.localRotation = joint.Rotation;
            var motion = new Motion(in body, in flow, in dynamics, in propulsion);
            float speed = motion.Speed, bank = motion.Bank, brake = motion.Brake, reach = motion.Reach;
            float pitch = Mathf.Lerp(13f, 82f, motion.Tuck) + 3f * motion.Dash
                + 3f * motion.Effort - 6f * motion.Impact - 3f * motion.Climb - 5f * turn.W + .95f * motion.Breath;
            // Reserve the deepest lean for a loaded high-speed turn. A small correction
            // has the same timing, without tipping the entire figure across the screen.
            float hipCant = (37f + 13f * speed * Mathf.Abs(motion.DelayedBank)) * motion.DelayedBank;
            float shoulderCant = (37f + 13f * speed * Mathf.Abs(bank)) * bank;
            float cant = -hipCant + 2f * motion.Balance;
            var roll = Quaternion.AngleAxis(cant, Vector3.forward);
            var lean = roll * Quaternion.AngleAxis(pitch, Vector3.right);
            model.localRotation = lean * upright;
            model.localPosition = lean * rootAtHips + new Vector3(
                .050f * motion.DelayedBank + .012f * motion.Follow,
                -.012f - .074f * motion.Tuck + .009f * motion.Breath - .035f * motion.Impact,
                -.055f + .050f * motion.Effort);

            // The hips carry the turn after the shoulders. Reaching advances the lead shoulder
            // and turns the pelvis the opposite way, while the head keeps sight of the course.
            float twist = 2f * motion.Balance + 7f * motion.DelayedBank + 5f * reach;
            float leadRoll = Mathf.Clamp(hipCant - shoulderCant, -42f, 42f);
            Rotate(hips, 2.3f * motion.Follow + 4f * motion.Impact, twist, 3f * motion.Follow, roll);
            Rotate(spine, -3.8f * motion.Tuck + 1.7f * motion.Breath, -.50f * twist, leadRoll * .36f - 2f * motion.Balance, roll);
            Rotate(chest, -6f * motion.Tuck - 3f * reach + 2.2f * motion.Breath,
                6.5f * bank - .5f * twist - 4f * reach, leadRoll * .42f - 4f * bank, roll);
            Rotate(upperChest, -3f * motion.Tuck - 3f * brake, -5f * reach, leadRoll * .22f - 2.2f * bank, roll);
            Rotate(neck, -pitch * .33f - turn.Y * 8f, turn.X * 10f + 3f * reach, -cant * .24f, roll);
            Rotate(HeadBone, -pitch * .40f - 3f * motion.Climb - 2f * motion.Breath,
                4f * reach, -cant * .29f, roll);
            // Preserve the roll/nod from the neck, but place the sight line in the
            // flight frame. A lagging hip must not swing the eyes past the buoy.
            var aim = frame.rotation * Quaternion.Euler(6f * motion.Tuck - 21f * turn.Y,
                31f * turn.X + 3f * reach, 0) * Vector3.forward;
            HeadBone.rotation = Quaternion.FromToRotation(SightLine, aim)
                * HeadBone.rotation;
            var gaze = HeadBone.rotation * gazeRest;
            float eyePitch = .4f * Mathf.Asin(Mathf.Clamp(Vector3.Dot(gaze * Vector3.forward, frame.up), -1f, 1f)) * Mathf.Rad2Deg;
            // Lead the turn briefly before the head follows. Both irises track the same distant point.
            float eyeYaw = Mathf.Clamp(5f * turn.X + 2.8f * reach, -8f, 8f);
            var eyeRotation = gaze * Quaternion.Euler(eyePitch - 3f * turn.Y + 1.2f * reach, eyeYaw, 0) * Quaternion.Inverse(gaze);
            leftIris.rotation = eyeRotation * leftIris.rotation;
            rightIris.rotation = eyeRotation * rightIris.rotation;

            // Targets move with the flexed chest and pelvis; keep a little course-relative
            // stability in the hand for reaching and the shoe for following its thrust line.
            var flightBasis = frame.rotation * roll;
            var leaningFrame = frame.rotation * lean;
            var chestDelta = upperChest.rotation * Quaternion.Inverse(leaningFrame * chestBind);
            var hipDelta = hips.rotation * Quaternion.Inverse(leaningFrame * hipsBind);
            var armBasis = Quaternion.Slerp(Quaternion.identity, chestDelta, .74f) * flightBasis;
            var skateBasis = Quaternion.Slerp(Quaternion.identity, hipDelta, .85f) * flightBasis;
            PoseLimbs(left, -1f, motion, armBasis, skateBasis, roll);
            PoseLimbs(right, 1f, motion, armBasis, skateBasis, roll);
            PoseHair(flow, turn.Z, speed, brake, roll);
            float cycle = Mathf.Repeat(flow.Z + 5.7f, 20.94395f);
            float blink = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(18.45f, 18.95f, cycle)) *
                (1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(19.09f, 19.90f, cycle)));
            float exertion = speed * (.3f + .7f * Mathf.Abs(bank));
            float smile = Mathf.Max(Mathf.SmoothStep(0f, 1f, reach), scoreSmile);
            foreach (var shape in expressions)
            {
                float amount;
                switch (shape.Kind)
                {
                    case Expression.Blink: amount = blink; break;
                    case Expression.Smile: amount = .11f + .04f * exertion + .44f * smile; break;
                    case Expression.PartLips: amount = .018f * exertion + .79f * smile; break;
                    case Expression.LiftBrows: amount = .08f + .11f * smile; break;
                    // The roster portrait smiles with open eyes. Keep the lid lift slight;
                    // most of the expression comes from the mouth corners and the jaw.
                    case Expression.SmileEyes: amount = .025f * smile * (1f - blink); break;
                    default: amount = (.012f + .018f * smile) * (1f - blink); break;
                }
                shape.Renderer.SetBlendShapeWeight(shape.Index, amount * shape.FullWeight);
            }
        }

        private void PoseLimbs(Side side, float sign, Motion m, Quaternion basis, Quaternion skateBasis, Quaternion roll)
        {
            bool lead = sign > 0;
            float reach = lead ? m.Reach : 0f;
            float inside = sign * m.Bank;
            float sweep = sign * m.Balance;
            Rotate(side.Shoulder, -3f * m.Tuck + 2.7f * m.Breath,
                -sign * (5f * m.Tuck + 14f * reach - 5f * inside),
                -sign * (5f * m.Brake + 4f * sweep - 5f * inside), roll);

            // Follow the actual side seam as the torso pitches, rather than mixing a
            // standing arm pose and a horizontal one in course space.
            Vector3 outward = (side.Thigh.position - (lead ? left : right).Thigh.position).normalized;
            Vector3 towardHip = side.Thigh.position + outward * .082f - side.UpperArm.position;
            var hand = Quaternion.Inverse(basis) * towardHip.normalized * Mathf.Lerp(.91f,.975f,m.Tuck);
            hand = Vector3.Lerp(hand, new Vector3(sign * .70f, -.36f + sign * .14f * m.Bank, .47f), m.Brake);
            hand = Vector3.Lerp(hand, new Vector3(sign * .44f, -.22f, .58f), m.Impact);
            if (lead) hand = Vector3.Lerp(hand, new Vector3(.10f, .06f, .985f), reach);
            var elbowPole = new Vector3(sign * .50f, Mathf.Lerp(-.15f,.85f,m.Tuck), -.98f);
            BendArm(side, basis * hand, basis * elbowPole);

            var fore = (side.Hand.position - side.LowerArm.position).normalized;
            var fingers = fore + basis * new Vector3(sign * (.08f + .05f * sweep),
                -.09f + .14f * reach + .06f * m.Follow, .07f * m.Brake);
            var dorsal = basis * new Vector3(sign * Mathf.Lerp(.83f, .24f, m.Tuck),
                .72f + .30f * m.Tuck, -.22f + .36f * m.Brake);
            side.Hand.rotation = Quaternion.LookRotation(fingers, dorsal) * Quaternion.Inverse(side.PalmBasis);
            float curl = Mathf.Clamp01(.46f - .25f * m.Tuck - .32f * reach - .22f * m.Brake);
            foreach (var joint in side.Fingers)
                joint.Bone.localRotation = joint.Rest * Quaternion.AngleAxis(joint.Spread * (1f - curl), joint.SpreadAxis)
                    * Quaternion.AngleAxis(joint.Bend * curl, joint.Axis);

            PoseSkate(side, sign, m, skateBasis);
        }

        private static void BendArm(Side side, Vector3 handOffset, Vector3 elbowPole)
        {
            float upper = side.UpperArmLength, fore = side.ForearmLength;
            float distance = Mathf.Clamp(handOffset.magnitude, .29f, .985f) * (upper + fore);
            var heading = handOffset.normalized;
            var outward = Vector3.ProjectOnPlane(elbowPole, heading).normalized;
            float along = (upper * upper + distance * distance - fore * fore) / (2f * distance);
            float offAxis = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
            var hand = side.UpperArm.position + heading * distance;
            Aim(side.UpperArm, side.LowerArm, heading * along + outward * offAxis);
            Aim(side.LowerArm, side.Hand, hand - side.LowerArm.position);
        }

        private static void PoseSkate(Side side, float sign, Motion m, Quaternion basis)
        {
            // The boots thrust together. During ordinary flight the small, fixed
            // stagger keeps both skates visible without ever swapping lead legs.
            float thigh = Mathf.Lerp(3f, 79f, m.Tuck) + sign * 2f - 3f * m.Climb;
            float knee = Mathf.Lerp(13f, 7f, m.Tuck) - 3f * m.Dash;
            thigh = Mathf.Lerp(thigh, -25f - sign * 16f, m.Brake);
            knee = Mathf.Lerp(knee, 74f - sign * 15f, m.Brake);
            float shin = thigh + knee;
            float spread = Mathf.Lerp(.07f, .014f, m.Tuck) + .13f * m.Brake;
            Aim(side.Thigh, side.Shin, basis * LegDirection(thigh, sign * spread));
            Aim(side.Shin, side.Foot, basis * LegDirection(shin, sign * spread));
            float ankle = Mathf.Lerp(83f, 23f, m.Tuck) + 8f * m.Brake;
            Aim(side.Foot, side.Toe, basis * LegDirection(shin - ankle, sign * .045f));
        }

        private static Vector3 LegDirection(float angle, float spread)
        {
            float radians = angle * Mathf.Deg2Rad;
            return new Vector3(spread, -Mathf.Cos(radians), -Mathf.Sin(radians));
        }

        private void PoseHair(PoseVector flow, float tipSwing, float speed, float brake, Quaternion roll)
        {
            var airFrame = frame.rotation * roll;
            var neutralHead = airFrame * Quaternion.Inverse(gazeRest);
            for (int k = 0; k < hair.Count; k++)
            {
                var strand = hair[k];
                for (int i = 0; i < strand.Bones.Length; i++)
                {
                    float along = (i + .5f) / strand.Bones.Length;
                    float freeEnd = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.12f,.90f,along));
                    float swing = Mathf.Lerp(flow.X,tipSwing,freeEnd);
                    float wave = Mathf.Sin(flow.Z * 1.2f - along * 2.4f + k * .87f);
                    var wind = new Vector3(swing * (.49f + .20f * along) + wave * .04f,
                        -.26f + .21f * flow.Y + along * .18f, -1f);
                    float airflow = Mathf.Max(speed, .26f * Mathf.Abs(swing));
                    float lift = strand.Airflow * (.23f + .68f * along) * airflow * (1f - .33f * brake);
                    // Roots stay attached to the turning skull. Long free ends
                    // progressively lose that rotation and follow their delayed airflow.
                    var rest = Quaternion.Slerp(HeadBone.rotation, neutralHead, freeEnd * strand.Airflow)
                        * strand.RestDirections[i];
                    var target = Vector3.Slerp(rest, airFrame * wind.normalized, lift);
                    Aim(strand.Bones[i], strand.Bones[i].GetChild(0), target);
                }
            }
        }

        private void Rotate(Transform bone, float pitch, float yaw, float cant, Quaternion roll)
        {
            var basis = frame.rotation * roll;
            bone.rotation = basis * Quaternion.Euler(pitch, yaw, cant) * Quaternion.Inverse(basis) * bone.rotation;
        }

        private static void Aim(Transform joint, Transform end, Vector3 direction)
        {
            var current = end.position - joint.position;
            joint.rotation = Quaternion.FromToRotation(current, direction) * joint.rotation;
        }
    }
}
