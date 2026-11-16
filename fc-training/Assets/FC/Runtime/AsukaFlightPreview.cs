using System;
using System.Collections;
using System.IO;
using FC.Core;
using UnityEngine;

namespace FC.UnityClient
{
    internal sealed class AsukaFlightPreview
    {
        private const int FramesPerSecond = 24;
        private const int Duration = 6;
        private const int MotionDuration = 12;
        private readonly string captureDirectory;
        private readonly bool motion;
        internal bool Capturing => captureDirectory != null;

        private AsukaFlightPreview(string directory, bool motion)
        {
            captureDirectory = directory;
            this.motion = motion;
        }

        internal static AsukaFlightPreview FromCommandLine()
        {
            var args = Environment.GetCommandLineArgs();
            bool motion = Array.IndexOf(args, "-asukaMotion") >= 0;
            if (!motion && Array.IndexOf(args, "-asukaPreview") < 0) return null;
            int arg = Array.IndexOf(args, "-asukaFrames");
            if (arg < 0) return new AsukaFlightPreview(null, motion);
            if (arg + 1 >= args.Length || args[arg + 1].StartsWith("-", StringComparison.Ordinal))
                throw new ArgumentException("-asukaFrames requires an output directory.");
            return new AsukaFlightPreview(Path.GetFullPath(args[arg + 1]), motion);
        }

        internal IEnumerator Play(FlightSession flight, Camera camera, Action syncPose, Func<Vector3> eyeCenter, RaceAudio audio)
        {
            var frameEnd = new WaitForEndOfFrame();
            Texture2D pixels = null;
            RenderTexture frameTarget = null;
            RenderTexture readback = null;
            var originalTarget = camera.targetTexture;
            bool completed = false;
            try
            {
                if (Capturing)
                {
                    Directory.CreateDirectory(captureDirectory);
                    Application.runInBackground = true;
                    Time.captureFramerate = FramesPerSecond;
                    pixels = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
                    // Keep the subpixel coverage of the fine hair used by the 4x MSAA game camera.
                    var descriptor = new RenderTextureDescriptor(pixels.width, pixels.height, RenderTextureFormat.ARGB32, 24);
                    descriptor.msaaSamples = 4;
                    descriptor.msaaSamples = SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor);
                    frameTarget = RenderTexture.GetTemporary(descriptor);
                    readback = RenderTexture.GetTemporary(pixels.width, pixels.height, 0, RenderTextureFormat.ARGB32);
                    camera.targetTexture = frameTarget;
                }
                do
                {
                    flight.Reset();
                    // Fly out over the bay before bringing the camera alongside her.
                    for (int i = 0; i < 470; i++)
                        flight.Step(new FlightInput
                        {
                            Throttle = 1,
                            Lift = i < 260 ? 1 : 0,
                            YawDelta = i >= 345 && i < 440 ? .94f : 0
                        }, 1f / 60f);
                    if (motion)
                        for (int i = 0; i < 120; i++)
                            flight.Step(new FlightInput { Brake = true }, 1f / 60f);
                    float time = 0f;
                    int duration = motion ? MotionDuration : Duration;
                    for (int frame = 0; Capturing ? frame < duration * FramesPerSecond : time < duration; frame++)
                    {
                        float dt = Capturing ? 1f / FramesPerSecond : Mathf.Min(Time.unscaledDeltaTime, .05f);
                        float next = time + dt;
                        flight.Step(motion ? MotionInput(time, dt) : new FlightInput
                        {
                            Throttle = 1,
                            YawDelta = 15.6f * dt * Mathf.Sin(time * 1.6f),
                            PitchDelta = 1.92f * dt * Mathf.Cos(time * 1.3f),
                            Dash = time < 2.9f && next >= 2.9f,
                            Touch = (time < .68f && next >= .68f) || (time < 2.58f && next >= 2.58f) || (time < 5.22f && next >= 5.22f)
                        }, dt);
                        syncPose();
                        if (motion) MotionCamera(flight, camera, time);
                        else FrameCamera(flight, camera, time, eyeCenter());
                        audio.Update(flight);
                        yield return frameEnd;
                        if (Capturing)
                        {
                            var previous = RenderTexture.active;
                            try
                            {
                                Graphics.Blit(frameTarget, readback);
                                RenderTexture.active = readback;
                                pixels.ReadPixels(new Rect(0, 0, pixels.width, pixels.height), 0, 0, false);
                            }
                            finally { RenderTexture.active = previous; }
                            File.WriteAllBytes(Path.Combine(captureDirectory, $"frame-{frame:D4}.png"), pixels.EncodeToPNG());
                        }
                        time = next;
                    }
                } while (!Capturing);
                completed = true;
            }
            finally
            {
                if (Capturing)
                {
                    camera.targetTexture = originalTarget;
                    if (readback != null) RenderTexture.ReleaseTemporary(readback);
                    if (frameTarget != null) RenderTexture.ReleaseTemporary(frameTarget);
                    if (pixels != null) UnityEngine.Object.Destroy(pixels);
                    Time.captureFramerate = 0;
                    Application.Quit(completed ? 0 : 1);
                }
            }
        }

        private static FlightInput MotionInput(float time, float dt)
        {
            float yawRate = 0, pitchRate = 0;
            if (time >= 3.8f && time < 4.75f) yawRate = 62f;
            else if (time >= 4.75f && time < 5.95f) yawRate = -74f;
            if (time >= 6.25f && time < 7f) pitchRate = -38f;
            else if (time >= 7.15f && time < 8.1f) pitchRate = 34f;
            return new FlightInput
            {
                Throttle = time >= 1f && time < 9.55f ? 1 : 0,
                YawDelta = yawRate * dt,
                PitchDelta = pitchRate * dt,
                Dash = time < 8.25f && time + dt >= 8.25f,
                Touch = time < 9.17f && time + dt >= 9.17f,
                Brake = time >= 9.55f && time < 11.2f
            };
        }

        private static void MotionCamera(FlightSession flight, Camera camera, float time)
        {
            // SyncPose has already framed the default third-person chase camera.
            // Let the player see exactly that view through the left/right reversal.
            if (time >= 3.65f && time < 6f) return;
            var center = flight.Position;
            var offset = flight.Right * -3.25f + flight.Forward * 1.2f + System.Numerics.Vector3.UnitY * .42f;
            var target = new Vector3(center.X, center.Y, center.Z);
            var direction = new Vector3(offset.X, offset.Y, offset.Z);
            camera.fieldOfView = 34f;
            camera.transform.SetPositionAndRotation(target + direction, Quaternion.LookRotation(-direction, Vector3.up));
        }

        private static void FrameCamera(FlightSession flight, Camera camera, float time, Vector3 face)
        {
            float wide = .5f - .5f * Mathf.Cos(2f * Mathf.PI * time / Duration);
            float angle = .52f * Mathf.Cos(2f * Mathf.PI * time / Duration);
            // Widen for the reach and hold the profile briefly as the camera returns to her face.
            float orbit = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.95f, 3.0f, time))
                * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4f, 5.9f, time)));
            float profile = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3.9f, 4.8f, time))
                * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(5.15f, 5.95f, time)));
            angle = Mathf.Lerp(Mathf.Lerp(angle, -1.82f, orbit), -1.16f, profile);
            var center = flight.Position + flight.Up * .12f - flight.Forward * .09f;
            var target = Vector3.Lerp(face - Vector3.up * .035f, new Vector3(center.X, center.Y, center.Z), orbit);
            var direction = flight.Forward * Mathf.Cos(angle) + flight.Right * Mathf.Sin(angle)
                + flight.Up * Mathf.Lerp(-.075f, .18f, orbit);
            var eye = target + new Vector3(direction.X, direction.Y, direction.Z).normalized * 3f;
            camera.fieldOfView = Mathf.Lerp(Mathf.Lerp(11.8f, 17f, wide), 33f, orbit);
            camera.transform.SetPositionAndRotation(eye,
                Quaternion.LookRotation(new Vector3(-direction.X, -direction.Y, -direction.Z), Vector3.up));
        }
    }
}
