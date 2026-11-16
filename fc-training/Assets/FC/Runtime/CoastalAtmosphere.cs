using UnityEngine;
using FC.Core;

namespace FC.UnityClient
{
    public sealed class CoastalAtmosphere : MonoBehaviour
    {
        private Material terrain;
        private Texture2D groveShade;
        private Texture2D reflectionTerrain;
        private Material daylight;
        private Material previousSkybox;

        public static void Install(Camera camera, Renderer ground)
        {
            var owner = ground.gameObject.AddComponent<CoastalAtmosphere>();
            var panorama = Resources.Load<Texture2D>("CoastalSky");
            owner.terrain = CreateMaterial("CoastalTerrain", panorama);
            owner.daylight = CreateMaterial("CoastalDaylight", panorama);
            owner.groveShade = new Texture2D(Coast.ShadeWidth, Coast.ShadeHeight, TextureFormat.R8, true, true);
            owner.groveShade.wrapMode = TextureWrapMode.Clamp;
            owner.groveShade.filterMode = FilterMode.Trilinear;
            owner.groveShade.SetPixelData(Coast.BuildTreeShade(), 0);
            owner.groveShade.Apply(true, true);
            owner.terrain.SetTexture("_GroveShade", owner.groveShade);
            owner.terrain.SetTexture("_Sand", Resources.Load<Texture2D>("CoastalSand"));
            owner.terrain.SetTexture("_Waves", Resources.Load<Texture2D>("CoastalWaves"));
            owner.reflectionTerrain = new Texture2D(Coast.ReflectionSize, Coast.ReflectionSize, TextureFormat.RGBA32, false, true);
            owner.reflectionTerrain.wrapMode = TextureWrapMode.Clamp;
            owner.reflectionTerrain.filterMode = FilterMode.Bilinear;
            owner.reflectionTerrain.SetPixelData(Coast.BuildReflectionMap(),0);
            owner.reflectionTerrain.Apply(false,true);
            owner.terrain.SetTexture("_ReflectionTerrain", owner.reflectionTerrain);
            var reflection = Coast.ReflectionProjection;
            owner.terrain.SetVector("_ReflectionProjection", new Vector4(reflection.X, reflection.Y, reflection.Z, reflection.W));
            var projection = Coast.ShadeProjection;
            owner.terrain.SetVector("_ShadeProjection", new Vector4(projection.X, projection.Y, projection.Z, projection.W));
            ground.sharedMaterial = owner.terrain;
            var skybox = camera.gameObject.AddComponent<Skybox>();
            skybox.material = owner.daylight;
            camera.clearFlags = CameraClearFlags.Skybox;
            // URP queries RenderSettings to decide whether to enqueue its skybox pass.
            owner.previousSkybox = RenderSettings.skybox;
            RenderSettings.skybox = owner.daylight;
        }

        private static Material CreateMaterial(string name, Texture panorama)
        {
            var material = new Material(Resources.Load<Shader>(name));
            material.SetTexture("_SkyPanorama", panorama);
            return material;
        }

        private void OnDestroy()
        {
            if (RenderSettings.skybox == daylight) RenderSettings.skybox = previousSkybox;
            Destroy(daylight);
            Destroy(terrain);
            Destroy(groveShade);
            Destroy(reflectionTerrain);
        }
    }
}
