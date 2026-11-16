using FC.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace FC.UnityClient
{
    public sealed class PracticeWorld : MonoBehaviour
    {
        private readonly FlightSession flight = new FlightSession();
        private RaceAudio raceAudio;
        private readonly Renderer[] markers = new Renderer[FlightSession.Buoys.Count];
        private Camera pilotCamera;
        private Material environment, gold, activeGold, perimeter, pilotSkin;
        private Material buoyFitting;
        private LineRenderer pilotTrail, partnerTrail;
        private ShoresideTrails shoresideTrails;
        private Transform pointField;
        private Material pointLight;
        private Mesh terrain;
        private readonly Mesh[] pilotMeshes = new Mesh[Pilots.Count];
        private Transform flyer, pilot;
        private Renderer pilotRenderer, partnerRenderer;
        private AsukaSkeletonFlight pilotRig, partnerRig;
        private MaterialPropertyBlock pilotProperties;
        private PilotRosterView roster;
        private AsukaFlightPreview preview;
        private bool choosingPilot, launched;
        private int pilotIndex;
        private bool thirdPerson = true;
        private float followDistance = FlightSession.DefaultFollowDistance;
        private float shoreZoom = 1f;
        private bool paused, showSecond;
        private float nextAutoCall;
        private string radio = "";

        private static Vector3 World(System.Numerics.Vector3 v) => new Vector3(v.X, v.Y, v.Z);

        private void Start()
        {
            pilotProperties = new MaterialPropertyBlock();
            Shader shader = Resources.Load<Shader>("CoastColor");
            environment = Surface(shader, Color.white, true);
            buoyFitting = Surface(shader, new Color(.267f,.275f,.271f));
            gold = Surface(shader, new Color(1f, .76f, .12f));
            activeGold = Surface(shader, new Color(1f, .95f, .42f));
            perimeter = Surface(shader, new Color(.32f, .73f, .61f));
            terrain = MakeMesh(Coast.Build(), "Coast");
            var ground = CreateModel("Training coast", terrain).GetComponent<Renderer>();
            var grove = new GameObject("Painted grove");
            grove.transform.SetParent(transform);
            grove.AddComponent<CoastalGrove>().Populate();
            preview = AsukaFlightPreview.FromCommandLine();
            pilotIndex = preview != null ? Pilots.IndexOf("asuka") :
                Mathf.Max(0, Pilots.IndexOf(PlayerPrefs.GetString("fc.pilot", "asuka")));
            flight.SelectPilot(pilotIndex);
            if (preview == null) flight.StartMatch();
            roster = new PilotRosterView { Highlight = pilotIndex };
            flyer = CreateModel("Practice partner", null);
            pilot = CreateModel("Pilot", null);
            pilotSkin = new Material(Resources.Load<Shader>("PilotSurface")) { mainTexture = Resources.Load<Texture2D>("PilotFaces") };
            pilotSkin.SetTexture("_HairTex", Resources.Load<Texture2D>("AsukaHair"));
            pilotSkin.SetTexture("_CrownTex", Resources.Load<Texture2D>("PilotPortraits"));
            pilotRenderer = pilot.GetComponent<Renderer>();
            partnerRenderer = flyer.GetComponent<Renderer>();
            pilotRenderer.sharedMaterial = partnerRenderer.sharedMaterial = pilotSkin;
            SelectAppearances();
            pilotTrail = CreateTrail("Pilot flight path");
            partnerTrail = CreateTrail("Partner flight path");
            var shorePaths = new GameObject("Spectator flight paths");
            shorePaths.transform.SetParent(transform);
            shoresideTrails = shorePaths.AddComponent<ShoresideTrails>();
            SetTrailColors();
            BuildCourse();
            var field = GameObject.CreatePrimitive(PrimitiveType.Quad);
            field.name = "Touch point field";
            pointField = field.transform;
            pointField.SetParent(transform);
            Destroy(field.GetComponent<Collider>());
            pointLight = new Material(Resources.Load<Shader>("PointField"));
            field.GetComponent<Renderer>().sharedMaterial = pointLight;

            pilotCamera = new GameObject("Pilot view").AddComponent<Camera>();
            pilotCamera.transform.SetParent(transform);
            raceAudio = new RaceAudio(pilotCamera);
            pilotCamera.clearFlags = CameraClearFlags.SolidColor;
            pilotCamera.backgroundColor = new Color(.35f, .68f, .93f);
            pilotCamera.nearClipPlane = .15f;
            pilotCamera.farClipPlane = 12000;
            CoastalAtmosphere.Install(pilotCamera, ground);
            if (preview != null)
            {
                StartCoroutine(preview.Play(flight, pilotCamera, SyncPose, () => pilotRig.Head, raceAudio));
                return;
            }
            OpenRoster();
            SyncPose();
        }

        private LineRenderer CreateTrail(string name)
        {
            var line = new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(transform);
            line.sharedMaterial = environment;
            line.widthCurve = new AnimationCurve(new Keyframe(0,.06f),
                new Keyframe(.85f,.25f),new Keyframe(.98f,.22f),new Keyframe(1,.05f));
            line.numCornerVertices = 2;
            return line;
        }

        private void SetTrailColors()
        {
            SetTrailColor(pilotTrail, pilotIndex);
            SetTrailColor(partnerTrail, (pilotIndex + 1) % Pilots.Count);
        }

        private static void SetTrailColor(LineRenderer line, int index)
        {
            int rgb = Pilots.Get(index).ContrailRgb;
            var color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            line.startColor = color;
            line.endColor = Color.Lerp(color, Color.white, .45f);
        }

        private static void Trace(LineRenderer line, System.Collections.Generic.IReadOnlyList<System.Numerics.Vector3> samples,
            System.Numerics.Vector3 sampledHeel, AsukaSkeletonFlight rig)
        {
            Vector3 previous = World(sampledHeel);
            Vector3 tip = rig?.Heel ?? previous;
            Vector3 offset = tip - previous;
            float distance = 0f;
            line.positionCount = samples.Count + 1;
            line.SetPosition(samples.Count, tip);
            for (int i = samples.Count - 1; i >= 0; i--)
            {
                var point = World(samples[i]);
                var display = point;
                // Blend the near end of the shared wake onto the animated skate.
                // Moving just the final vertex produces a hard elbow when she brakes.
                if (rig != null && distance < 2f)
                {
                    distance += Vector3.Distance(point, previous);
                    display += offset * (1f - Mathf.SmoothStep(0f, 1f, distance / 2f));
                    previous = point;
                }
                line.SetPosition(i, display);
            }
        }

        private static Material Surface(Shader shader, Color color, bool vertexColor = false)
        {
            var material = new Material(shader);
            material.SetColor("_Tint", color);
            material.SetFloat("_VertexColor", vertexColor ? 1 : 0);
            return material;
        }

        private static Mesh MakeMesh(CoastVertex[] source, string title, System.Numerics.Vector2[] paintUv = null, System.Numerics.Vector3[] normals = null)
        {
            var points = new Vector3[source.Length];
            var colors = new Color32[source.Length];
            var indices = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                points[i] = World(source[i].Position);
                colors[i] = new Color32(source[i].R, source[i].G, source[i].B, source[i].SurfaceTag);
                indices[i] = i;
            }
            var mesh = new Mesh { name = title, indexFormat = IndexFormat.UInt32 };
            mesh.vertices = points;
            mesh.colors32 = colors;
            if (paintUv != null)
            {
                var uv = new Vector2[paintUv.Length];
                for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(paintUv[i].X, paintUv[i].Y);
                mesh.uv = uv;
                var directions = new Vector3[normals.Length];
                for (int i = 0; i < directions.Length; i++) directions[i] = World(normals[i]);
                mesh.normals = directions;
            }
            mesh.triangles = indices;
            mesh.UploadMeshData(true);
            return mesh;
        }

        private Transform CreateModel(string title, Mesh mesh)
        {
            var model = new GameObject(title, typeof(MeshFilter), typeof(MeshRenderer));
            model.transform.SetParent(transform);
            model.GetComponent<MeshFilter>().sharedMesh = mesh;
            model.GetComponent<MeshRenderer>().sharedMaterial = environment;
            return model.transform;
        }

        private void BuildCourse()
        {
            for (int i = 0; i < markers.Length; i++)
            {
                Vector3 point = World(FlightSession.Buoys[i]);
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                marker.name = "Airborne touch marker " + (i + 1);
                marker.transform.SetParent(transform);
                marker.transform.position = point;
                float diameter = 2 * PracticeCourse.MarkerRadius;
                marker.transform.localScale = new Vector3(diameter, PracticeCourse.MarkerHeight / 2, diameter);
                Destroy(marker.GetComponent<Collider>());
                markers[i] = marker.GetComponent<Renderer>();
                // The narrow separator and dark end caps preserve the post silhouette when it lights up.
                for (int segment = -1; segment <= 1; segment++)
                {
                    var fitting = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    fitting.name = segment == 0 ? "Centre band" : "End cap";
                    fitting.transform.SetParent(marker.transform, false);
                    fitting.transform.localPosition = Vector3.up * (segment * .925f);
                    fitting.transform.localScale = new Vector3(1.025f, segment == 0 ? .035f : .075f, 1.025f);
                    fitting.GetComponent<Renderer>().sharedMaterial = buoyFitting;
                    Destroy(fitting.GetComponent<Collider>());
                }
            }
            Outline("Course", 1f, .16f, gold);
            Outline("Practice perimeter", PracticeCourse.PerimeterScale, .10f, perimeter);
        }

        private void Outline(string title, float scale, float width, Material material)
        {
            Vector3 centre = Vector3.zero;
            foreach (var p in FlightSession.Buoys) centre += World(p) / markers.Length;
            var line = new GameObject(title).AddComponent<LineRenderer>();
            line.transform.SetParent(transform);
            line.positionCount = markers.Length;
            line.loop = true;
            line.widthMultiplier = width;
            line.sharedMaterial = material;
            for (int i = 0; i < markers.Length; i++)
                line.SetPosition(i, centre + (World(FlightSession.Buoys[i]) - centre) * scale);
        }

        private void Update()
        {
            if (preview != null)
            {
                if (!preview.Capturing && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)))
                {
                    StopAllCoroutines();
                    preview = null;
                    flight.StartMatch();
                    OpenRoster();
                    SyncPose();
                }
                return;
            }
            if (choosingPilot)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow)) roster.Highlight = (roster.Highlight + Pilots.Count - 1) % Pilots.Count;
                if (Input.GetKeyDown(KeyCode.RightArrow)) roster.Highlight = (roster.Highlight + 1) % Pilots.Count;
                for (int i = 0; i < Pilots.Count; i++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) roster.Highlight = i;
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) ConfirmPilot(false);
                else if (Input.GetKeyDown(KeyCode.O)) ConfirmPilot(true);
                else if (launched && Input.GetKeyDown(KeyCode.Escape)) { choosingPilot = false; SetPause(false); }
                return;
            }
            if (Input.GetKeyDown(KeyCode.C)) { OpenRoster(); return; }
            if (Input.GetKeyDown(KeyCode.Escape)) SetPause(!paused);
            if (paused) return;
            if (Input.GetKeyDown(KeyCode.R)) { flight.Reset(); radio = ""; nextAutoCall = 0; }
            if (Input.GetKeyDown(KeyCode.O)) ChangeMatchView(!flight.Spectating);
            if (!flight.Spectating && Input.GetKeyDown(KeyCode.T)) { flight.ToggleDrill(); radio = ""; nextAutoCall = 0; }
            if (Input.GetKeyDown(KeyCode.Tab)) showSecond = !showSecond;
            if (!flight.Spectating && Input.GetKeyDown(KeyCode.V)) thirdPerson = !thirdPerson;
            if (flight.Spectating) shoreZoom = Mathf.Clamp(shoreZoom * Mathf.Pow(.88f, Input.mouseScrollDelta.y), .55f, 2.2f);
            else if (thirdPerson) followDistance = FlightSession.ZoomFollowCamera(followDistance, Input.mouseScrollDelta.y);
            var input = flight.Spectating ? default : new FlightInput
            {
                YawDelta = Input.GetAxisRaw("Mouse X") * 2f,
                PitchDelta = Input.GetAxisRaw("Mouse Y") * 2f,
                FreeLook = Input.GetMouseButton(1),
                Touch = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F),
                Throttle = Axis(KeyCode.W, KeyCode.S),
                Strafe = Axis(KeyCode.D, KeyCode.A),
                Lift = Axis(KeyCode.Space, KeyCode.LeftControl),
                Roll = Axis(KeyCode.E, KeyCode.Q),
                Dash = Input.GetKeyDown(KeyCode.G),
                Brake = Input.GetKey(KeyCode.LeftShift)
            };
            flight.Step(input, Time.deltaTime);
            raceAudio.Update(flight);
            if ((showSecond && Input.GetKeyDown(KeyCode.Alpha1)) ||
                (!showSecond && (Time.time >= nextAutoCall || flight.LastTouchScored || flight.LastBackTouched)))
            {
                radio = flight.GetCallout();
                nextAutoCall = Time.time + 2;
            }
            SyncPose();
        }

        private void SyncPose()
        {
            if (flight.Spectating)
            {
                ShoreView.Frame(flight, pilotCamera.aspect, shoreZoom, out var target, out var fov);
                pilotCamera.fieldOfView = fov;
                pilotCamera.transform.SetPositionAndRotation(World(ShoreView.Eye),
                    Quaternion.LookRotation(World(target - ShoreView.Eye), Vector3.up));
            }
            else
            {
                flight.GetView(thirdPerson, followDistance, Input.GetMouseButton(1), out var eye, out var target);
                pilotCamera.fieldOfView = thirdPerson ? 62 : 88;
                pilotCamera.transform.SetPositionAndRotation(World(eye), Quaternion.LookRotation(World(target - eye), World(flight.ViewUp)));
            }
            pilot.gameObject.SetActive(thirdPerson || flight.Spectating);
            pilot.SetPositionAndRotation(World(flight.Position), Quaternion.LookRotation(World(flight.Forward), World(flight.Up)));
            if (pilotRig != null) pilotRig.Apply(flight.Pose.Body, flight.Pose.Flow, ScoreSmile(false), flight.Pose.Dynamics);
            else SetFlightPose(pilotRenderer, pilotIndex, flight.Pose.Body, flight.Pose.Flow);
            shoresideTrails.gameObject.SetActive(flight.Spectating);
            if (flight.Spectating) shoresideTrails.Trace(flight, pilotIndex);
            pilotTrail.enabled = !flight.Spectating;
            if (pilotTrail.enabled) Trace(pilotTrail, flight.HeelTrail, flight.HeelTrailTip, pilotRig);
            partnerTrail.enabled = flight.HasOpponent && !flight.Spectating;
            flyer.gameObject.SetActive(flight.HasOpponent);
            if (flight.HasOpponent)
            {
                flyer.SetPositionAndRotation(World(flight.PartnerPosition), Quaternion.LookRotation(World(flight.PartnerForward)));
                if (partnerRig != null) partnerRig.Apply(flight.PartnerBody, flight.PartnerFlow, ScoreSmile(true), flight.PartnerDynamics);
                else SetFlightPose(partnerRenderer, (pilotIndex + 1) % Pilots.Count, flight.PartnerBody, flight.PartnerFlow);
                if (partnerTrail.enabled) Trace(partnerTrail, flight.PartnerTrail, flight.PartnerHeel, partnerRig);
            }
            for (int i = 0; i < markers.Length; i++)
                markers[i].sharedMaterial = !flight.ChaseDrill && i == flight.NextBuoyIndex ? activeGold : gold;
            bool lit = flight.PointKind != PracticePoint.None;
            pointField.gameObject.SetActive(lit);
            if (lit)
            {
                bool back = flight.PointKind == PracticePoint.Back;
                var cameraPose = pilotCamera.transform;
                float width = back ? 4f : 6.1f;
                if (back)
                {
                    var normal = World(flight.PointNormal);
                    pointField.SetPositionAndRotation(World(flight.PointPosition) + normal * .28f,
                        Quaternion.LookRotation(normal, World(flight.PointUp)));
                }
                else
                {
                    float offset = PracticeCourse.MarkerRadius + .5f * PracticeCourse.MarkerHeight * Mathf.Abs(cameraPose.forward.y);
                    pointField.SetPositionAndRotation(World(flight.PointPosition) - cameraPose.forward * offset, cameraPose.rotation);
                }
                pointField.localScale = Vector3.one * width;
                pointLight.SetVector("_PoleAxis", new Vector4(cameraPose.right.y, cameraPose.up.y, 0, 0) * (PracticeCourse.MarkerHeight / width));
                pointLight.SetVector("_FieldTint", ScorerColor());
                pointLight.SetFloat("_Phase", flight.PointAge / FlightSession.PointDuration);
                pointLight.SetFloat("_Back", back ? 1f : 0f);
            }
        }

        private float ScoreSmile(bool opponent)
        {
            if (flight.PointKind == PracticePoint.None || flight.OpponentScored != opponent) return 0f;
            float age = flight.PointAge;
            return Mathf.SmoothStep(0f, 1f, age / .12f)
                * (1f - Mathf.SmoothStep(0f, 1f, (age - .40f) / .38f));
        }

        private Color ScorerColor()
        {
            int scorer = flight.OpponentScored ? (pilotIndex + 1) % Pilots.Count : pilotIndex;
            int rgb = Pilots.Get(scorer).ContrailRgb;
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }

        private static float Axis(KeyCode positive, KeyCode negative) =>
            (Input.GetKey(positive) ? 1 : 0) - (Input.GetKey(negative) ? 1 : 0);

        private void SetPause(bool value)
        {
            paused = value;
            if (paused) raceAudio?.Silence();
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = paused;
        }

        private void SetFlightPose(Renderer target, int index, System.Numerics.Vector4 body, System.Numerics.Vector4 flow)
        {
            pilotProperties.SetFloat("_Pilot", index);
            pilotProperties.SetVector("_Body", new Vector4(body.X, body.Y, body.Z, body.W));
            pilotProperties.SetVector("_Flow", new Vector4(flow.X, flow.Y, flow.Z, flow.W));
            target.SetPropertyBlock(pilotProperties);
        }

        private void SelectAppearances()
        {
            SelectAppearance(pilot, pilotRenderer, pilotIndex, ref pilotRig);
            SelectAppearance(flyer, partnerRenderer, (pilotIndex + 1) % Pilots.Count, ref partnerRig);
        }

        private void SelectAppearance(Transform frame, Renderer renderer, int index, ref AsukaSkeletonFlight rig)
        {
            bool asuka = index == Pilots.IndexOf("asuka");
            renderer.enabled = !asuka;
            frame.GetComponent<MeshFilter>().sharedMesh = asuka ? null : PilotMesh(index);
            if (!asuka && rig != null)
            {
                rig.Character.SetActive(false);
                Destroy(rig.Character);
                rig = null;
            }
            if (asuka && rig == null)
            {
                var character = Instantiate(Resources.Load<GameObject>("AsukaRig"), frame, false);
                rig = new AsukaSkeletonFlight(frame, character.transform);
            }
        }

        private Mesh PilotMesh(int index)
        {
            if (!pilotMeshes[index])
            {
                var figure = PracticeFlyer.Build(index, out var uv, out var normals);
                pilotMeshes[index] = MakeMesh(figure, Pilots.Get(index).Name, uv, normals);
                pilotMeshes[index].bounds = new Bounds(Vector3.zero, Vector3.one * 3f);
            }
            return pilotMeshes[index];
        }

        private void OpenRoster()
        {
            roster.Highlight = pilotIndex;
            choosingPilot = true;
            SetPause(true);
        }

        private void ChangeMatchView(bool watch)
        {
            if (watch) flight.StartSpectatorMatch();
            else flight.StartMatch();
            shoreZoom = 1f;
            radio = "";
            nextAutoCall = 0;
        }

        private void ConfirmPilot(bool watch)
        {
            pilotIndex = roster.Highlight;
            SetTrailColors();
            flight.SelectPilot(pilotIndex);
            if (watch || flight.Spectating) ChangeMatchView(watch);
            SelectAppearances();
            PlayerPrefs.SetString("fc.pilot", Pilots.Get(pilotIndex).Key);
            PlayerPrefs.Save();
            launched = true;
            choosingPilot = false;
            SetPause(false);
        }

        private void OnApplicationFocus(bool focus) { if (!focus && preview == null) SetPause(true); }

        private void OnGUI()
        {
            if (!pilotCamera) return;
            if (preview != null)
            {
                if (!preview.Capturing) GUI.Label(new Rect(18, Screen.height - 36, 360, 28), "Asuka Kurashina    |    Enter / Esc   Pilot selection");
                return;
            }
            if (choosingPilot) { roster.Draw(() => ConfirmPilot(false), () => ConfirmPilot(true), launched); return; }
            if (flight.Spectating)
            {
                DrawSpectatorHud();
                return;
            }
            roster.DrawPortrait(new Rect(16, 16, 84, 84), pilotIndex);
            GUI.Box(new Rect(100, 16, 240, 84), Pilots.Get(pilotIndex).Name);
            string target = flight.ChaseDrill ? "Back touch" : "Marker " + (flight.NextBuoyIndex + 1);
            int touches = flight.ChaseDrill ? flight.BackTouches : flight.Score;
            if (flight.MatchActive)
            {
                int clock = Mathf.CeilToInt(flight.MatchSecondsLeft);
                GUI.Label(new Rect(110, 40, 230, 24), $"FC MATCH   {clock / 60}:{clock % 60:00}     YOU {flight.PlayerPoints}   RIVAL {flight.OpponentPoints}");
                if (!flight.MatchOver)
                {
                    DrawMatchTarget(flight.NextBuoy, flight.BuoyTouchReady ? "F  BUOY" : $"BUOY {flight.NextBuoyIndex+1:00}", false);
                    DrawMatchTarget(flight.PartnerPosition, flight.BackTouchReady ? "F  BACK" : "RIVAL", true);
                }
            }
            else GUI.Label(new Rect(110, 44, 230, 24), $"{target}    {flight.DistanceToTarget:F0} m     |     Touches {touches}");
            if (!flight.MatchOver)
            {
                string dash = flight.Repelling ? "Recovering" : flight.Dashing ? "DASHING"
                : flight.DashCooldown > 0 ? $"Dash   {flight.DashCooldown:F1}s" : "G   Dash ready";
                GUI.Box(new Rect(16, 104, 125, 25), dash);
            }
            GUI.Label(new Rect(110, 67, 230, 24), $"{flight.Speed * 3.6f:F0} km/h     ALT {flight.Position.Y:F0} m");
            GUI.Label(new Rect(Screen.width / 2f - 4, Screen.height / 2f - 10, 18, 24), "+");
            if (flight.MatchOver)
            {
                string result = flight.PlayerPoints == flight.OpponentPoints ? "Draw" : flight.PlayerPoints > flight.OpponentPoints ? "You win" : "Rival wins";
                GUI.Box(new Rect(Screen.width/2f-115, Screen.height/2f-30, 230, 62),
                    $"{result}    {flight.PlayerPoints} - {flight.OpponentPoints}\n\nR   Rematch       T   Drills");
            }
            else if (flight.PointKind != PracticePoint.None)
            {
                bool back = flight.PointKind == PracticePoint.Back;
                var area = new Rect(Screen.width * .5f - 88, Screen.height * .17f, 176, 52);
                Color was = GUI.color;
                float alpha = Mathf.Clamp01((FlightSession.PointDuration - flight.PointAge) * 4f);
                GUI.color = new Color(.035f,.10f,.17f,.94f*alpha);
                GUI.DrawTexture(area, Texture2D.whiteTexture);
                var pointAccent = Color.Lerp(back ? ScorerColor() : Color.yellow, Color.white, .35f);
                pointAccent.a = alpha;
                GUI.color = pointAccent;
                GUI.DrawTexture(new Rect(area.x,area.y,3,area.height),Texture2D.whiteTexture);
                GUI.Label(new Rect(area.x+14,area.y+6,60,42), "+1", new GUIStyle(GUI.skin.label)
                    { fontSize=30, fontStyle=FontStyle.Bold });
                string label = back ? "BACK TOUCH" : !flight.MatchActive && flight.NextBuoyIndex == 0 ? "LAP COMPLETE" : "BUOY TOUCH";
                if (flight.MatchActive)
                    GUI.Label(new Rect(area.x+69,area.y+2,108,25), flight.OpponentScored ? "RIVAL" : "YOU");
                GUI.Label(new Rect(area.x+69,area.y+(flight.MatchActive ? 23 : 16),108,25), label);
                GUI.color = was;
            }
            else if (flight.TouchReady)
                GUI.Box(new Rect(Screen.width*.5f-45,Screen.height*.56f,90,25), "F  TOUCH");
            if (flight.RepelAge < 3f)
                GUI.Box(new Rect(Screen.width/2f-130, Screen.height-106, 260, 28), flight.RecoveryCue());
            GUI.Box(new Rect(16, Screen.height - 64, 500, 50), "SECOND   " + radio);
            GUI.Label(new Rect(25, Screen.height - 43, 486, 25), "F  touch    V  camera    C  pilot    T  mode    O  watch    Tab  second    Esc  controls");
            if (showSecond) DrawSecond();
            else if (!thirdPerson) DrawPilotTrace();
            if (!paused) return;
            const int w = 380, h = 202;
            GUILayout.BeginArea(new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h), GUI.skin.box);
            GUILayout.Label(flight.MatchActive ? "Match paused" : "Practice paused");
            GUILayout.Label("W / S    increase or reduce cruise speed\nA / D    strafe       Space / Ctrl    rise / descend\nQ / E    roll       Shift    brake       G    straight dash\nMouse    steer       RMB    free look       Wheel    zoom\nF / Click    touch       R    restart");
            if (GUILayout.Button("Resume")) SetPause(false);
            GUILayout.EndArea();
        }

        private void DrawSpectatorHud()
        {
            int rival = (pilotIndex + 1) % Pilots.Count;
            string first = Pilots.Get(pilotIndex).Key.ToUpperInvariant();
            string second = Pilots.Get(rival).Key.ToUpperInvariant();
            int clock = Mathf.CeilToInt(flight.MatchSecondsLeft);
            const float width = 302f;
            GUI.Box(new Rect(16,16,width,68), $"BEACHSIDE   /   {clock / 60}:{clock % 60:00}     BUOY {flight.NextBuoyIndex + 1:00}");
            var scoreStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            var old = GUI.color;
            GUI.color = pilotTrail.endColor;
            GUI.Label(new Rect(30,47,137,26), $"{first}    {flight.PlayerPoints}", scoreStyle);
            GUI.color = partnerTrail.endColor;
            GUI.Label(new Rect(175,47,140,26), $"{second}    {flight.OpponentPoints}", scoreStyle);
            GUI.color = old;
            GUI.Label(new Rect(30,64,137,22), $"{flight.Speed * 3.6f:0} km/h");
            GUI.Label(new Rect(175,64,140,22), $"{flight.PartnerVelocity.Length() * 3.6f:0} km/h");
            if (flight.MatchOver)
            {
                string result = flight.PlayerPoints == flight.OpponentPoints ? "Draw" :
                    (flight.PlayerPoints > flight.OpponentPoints ? first : second) + " wins";
                GUI.Box(new Rect(Screen.width * .5f - 120, Screen.height * .5f - 34, 240, 68),
                    $"{result}    {flight.PlayerPoints} – {flight.OpponentPoints}\n\nR   Watch a rematch");
            }
            else if (flight.PointKind != PracticePoint.None)
            {
                var scorer = flight.OpponentScored ? second : first;
                var kind = flight.PointKind == PracticePoint.Back ? "BACK TOUCH" : "BUOY TOUCH";
                GUI.color = Color.Lerp(ScorerColor(), Color.white, .45f);
                GUI.Box(new Rect(16,91,width,32), $"{scorer}  +1     {kind}");
                GUI.color = old;
            }
            GUI.Box(new Rect(16,Screen.height - 46,400,32), "Wheel  zoom      Tab  map      O  fly      C  pilots      Esc  pause");
            if (showSecond) DrawSecond();
            if (paused && GUI.Button(new Rect(Screen.width*.5f-90, Screen.height*.5f+40, 180, 42), "Resume watching")) SetPause(false);
        }

        private void DrawMatchTarget(System.Numerics.Vector3 world, string label, bool rival)
        {
            Vector3 view = pilotCamera.WorldToViewportPoint(World(world));
            var direction = new Vector2(view.x - .5f, .5f - view.y);
            if (view.z <= 0) direction = -direction;
            float width = Screen.width / 2f, height = Screen.height / 2f;
            var offset = new Vector2(direction.x * 2 * width, direction.y * 2 * height);
            if (view.z <= 0 && offset.sqrMagnitude < .01f) offset = Vector2.down;
            float edge = Mathf.Max(Mathf.Abs(offset.x) / Mathf.Max(1, width - 45), Mathf.Abs(offset.y) / Mathf.Max(1, height - 106));
            if (edge > 1 || view.z <= 0) offset /= Mathf.Max(.001f, edge);
            float x = Mathf.Clamp(width + offset.x - 35, 4, Screen.width - 76);
            float y = height + offset.y + (rival ? 9 : -26);
            var old = GUI.color;
            GUI.color = rival ? new Color(1f,.69f,.56f) : new Color(1f,.91f,.45f);
            GUI.Box(new Rect(x, y, 72, 24), label);
            GUI.color = old;
        }

        private void DrawPilotTrace()
        {
            var area = new Rect(Screen.width - 200, 16, 184, 140);
            GUI.Box(area, "FLIGHT PATH");
            var bounds = new Bounds(World(flight.Position), new Vector3(14, 0, 14));
            foreach (var p in flight.Trail) bounds.Encapsulate(World(p));
            DrawMapTrail(area, bounds);
            GUI.color = Color.cyan;
            Plot(area, bounds, flight.Position, "+");
            GUI.color = Color.white;
        }

        private void DrawSecond()
        {
            var area = new Rect(Screen.width - 254, flight.Spectating && Screen.width < 620 ? 129 : 16, 238,
                flight.Spectating ? 210 : flight.MatchActive ? 248 : 226);
            GUI.Box(area, flight.Spectating ? "COURSE   /   OVERHEAD" : "SECOND   /   OVERHEAD");
            var focus = new Vector2(flight.Position.X, flight.Position.Z);
            var bounds = new Bounds(new Vector3(focus.x, 0, focus.y), Vector3.zero);
            foreach (var p in FlightSession.Buoys) bounds.Encapsulate(new Vector3(p.X, 0, p.Z));
            if (flight.HasOpponent) bounds.Encapsulate(World(flight.PartnerPosition));
            foreach (var p in flight.Trail) bounds.Encapsulate(new Vector3(p.X, 0, p.Z));
            if (flight.Spectating)
                foreach (var p in flight.PartnerTrail) bounds.Encapsulate(new Vector3(p.X, 0, p.Z));
            DrawMapTrail(area, bounds);
            if (flight.Spectating)
                DrawMapTrail(area, bounds, flight.PartnerPosition, flight.PartnerTrail, partnerTrail.endColor);
            for (int i = 0; i < markers.Length; i++)
            {
                GUI.color = !flight.ChaseDrill && i == flight.NextBuoyIndex ? Color.yellow : Color.white;
                Plot(area, bounds, FlightSession.Buoys[i], (i + 1).ToString());
            }
            if (flight.HasOpponent)
            {
                GUI.color = flight.Spectating ? partnerTrail.endColor : new Color(1f,.69f,.56f);
                Plot(area, bounds, flight.PartnerPosition, flight.Spectating ? "B" : flight.MatchActive ? "R" : "*");
            }
            GUI.color = flight.Spectating ? pilotTrail.endColor : Color.cyan;
            Plot(area, bounds, flight.Position, flight.Spectating ? "A" : "+");
            GUI.color = Color.white;
            if (flight.Spectating)
            {
                GUI.Label(new Rect(area.x+10,area.yMax-34,220,28),
                    $"A  {Pilots.Get(pilotIndex).Key}       B  {Pilots.Get((pilotIndex + 1) % Pilots.Count).Key}");
                return;
            }
            GUI.Label(new Rect(area.x + 10, area.y + 174, 220, 23), flight.GetCallout());
            if (flight.MatchActive)
            {
                string move = flight.PartnerRepelling ? "Rival recovering" :
                    flight.OpponentHuntingBack ? "Rival closing on your back" : $"Rival racing to buoy {flight.NextBuoyIndex + 1:00}";
                GUI.Label(new Rect(area.x + 10, area.y + 194, 220, 23), move);
            }
            GUI.Label(new Rect(area.x + 10, area.yMax - 29, 220, 22), "1   relay bearing to pilot");
        }

        private static Vector2 MapPoint(Rect area, Bounds bounds, System.Numerics.Vector3 p)
        {
            float height = Mathf.Min(125, area.height - 52);
            float scale = Mathf.Min((area.width - 28) / (bounds.size.x + 14), height / (bounds.size.z + 14));
            float x = area.center.x + (p.X - bounds.center.x) * scale;
            float y = area.y + 28 + height / 2 - (p.Z - bounds.center.z) * scale;
            return new Vector2(x, y);
        }

        private static void Plot(Rect area, Bounds bounds, System.Numerics.Vector3 p, string label)
        {
            var point = MapPoint(area, bounds, p);
            GUI.Label(new Rect(point.x - 6, point.y - 8, 20, 23), label);
        }

        private void DrawMapTrail(Rect area, Bounds bounds)
            => DrawMapTrail(area, bounds, flight.Position, flight.Trail, pilotTrail.endColor);

        private static void DrawMapTrail(Rect area, Bounds bounds, System.Numerics.Vector3 tip,
            System.Collections.Generic.IReadOnlyList<System.Numerics.Vector3> samples, Color color)
        {
            if (Event.current.type != EventType.Repaint) return;
            Vector2 previous = MapPoint(area, bounds, tip);
            Matrix4x4 matrix = GUI.matrix;
            GUI.color = color;
            for (int i = samples.Count - 1; i >= 0; i--)
            {
                Vector2 point = MapPoint(area, bounds, samples[i]);
                Vector2 delta = point - previous;
                if (delta.sqrMagnitude < .25f) continue;
                GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, previous);
                GUI.DrawTexture(new Rect(previous.x, previous.y - 1, delta.magnitude, 2), Texture2D.whiteTexture);
                GUI.matrix = matrix;
                previous = point;
            }
            GUI.color = Color.white;
        }

        private void OnDestroy()
        {
            Destroy(terrain);
            foreach (var mesh in pilotMeshes) if (mesh) Destroy(mesh);
            Destroy(environment);
            Destroy(pilotSkin);
            Destroy(gold);
            Destroy(buoyFitting);
            Destroy(activeGold);
            Destroy(perimeter);
            Destroy(pointLight);
        }
    }
}
