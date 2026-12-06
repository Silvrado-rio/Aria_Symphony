using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace AriaSymphony
{
    public sealed class FlightWorld : MonoBehaviour
    {
        public const float JudgementZ = 4.2f;
        public const float TimingHeight = .22f;
        [SerializeField] Camera flightCamera;
        [SerializeField] Material[] materials;
        [SerializeField] TMP_FontAsset font;
        readonly List<Mesh> generatedMeshes = new List<Mesh>();
        readonly List<LineRenderer> trackLines = new List<LineRenderer>();
        readonly List<Transform> arches = new List<Transform>();
        readonly List<Transform> trails = new List<Transform>();
        readonly List<Transform> pylons = new List<Transform>();
        readonly List<LineRenderer> engineLines = new List<LineRenderer>();
        readonly List<Transform> flaps = new List<Transform>();
        FlightEffects effects;
        Transform planetOrbit;
        NoteView[] noteViews;
        Transform aircraft;
        Transform engines;
        Mesh runway;
        Vector3[] runwayVertices;
        Renderer runwayRenderer;
        MaterialPropertyBlock runwayProperties;
        float travel;
        float visualSpeed = 15;
        float aircraftX;
        float boostBlend;
        float lastPlaneX;
        float flightClock;
        Transform timingTarget;
        Mesh[] musicGlyphs;
        MaterialPropertyBlock glyphProperties;
        public float LanePosition => aircraftX / 3.2f + 1;
        public float VisualSpeed => visualSpeed;
        public Camera FlightCamera => flightCamera;

        sealed class NoteView
        {
            public GameObject root;
            public LineRenderer rim;
            public LineRenderer inner;
            public TextMeshPro label;
            public LineRenderer arrow;
            public LineRenderer halo;
            public LineRenderer stem;
            public LineRenderer barGlow;
            public Mesh holdRibbon;
            public GameObject holdBody;
            public LineRenderer holdTail;
            public readonly Vector3[] holdVertices = new Vector3[4];
            public MeshFilter glyph;
            public MeshRenderer glyphRenderer;
            public int kind = -1;
        }
        static readonly Vector3[] LeftArrow = { new Vector3(.08f,.32f,0), new Vector3(-.30f,0,0), new Vector3(.08f,-.32f,0), new Vector3(-.30f,0,0), new Vector3(.48f,0,0) };
        static readonly Vector3[] RightArrow = { new Vector3(-.08f,.32f,0), new Vector3(.30f,0,0), new Vector3(-.08f,-.32f,0), new Vector3(.30f,0,0), new Vector3(-.48f,0,0) };

        public void Initialize()
        {
            if (materials == null || materials.Length < 11 || flightCamera == null || font == null)
                throw new InvalidOperationException("FlightWorld belum dikonfigurasi oleh scene builder.");
            runwayProperties = new MaterialPropertyBlock();
            glyphProperties = new MaterialPropertyBlock();
            BuildRunway();
            BuildAircraft();
            BuildSpace();
            BuildTimingTarget();
            musicGlyphs = new Mesh[2];
            for (int i = 0; i < musicGlyphs.Length; i++)
            {
                var shape = NoteGlyph.Shapes[i];
                musicGlyphs[i] = MeshFrom(shape.Vertices, shape.Triangles);
                var colors = new Color[shape.Vertices.Length];
                for (int v = 0; v < colors.Length; v++) colors[v] = Color.white;
                musicGlyphs[i].colors = colors;
            }
            noteViews = new NoteView[40];
            for (int i = 0; i < noteViews.Length; i++) noteViews[i] = BuildNote(i);
            effects = new FlightEffects(transform, aircraft, materials[4], materials[9]);
        }

        public void ResetFlight()
        {
            travel = 0;
            aircraftX = 0;
            lastPlaneX = 0;
            visualSpeed = 15;
            boostBlend = 0;
            effects.Reset();
            foreach (var view in noteViews) view.root.SetActive(false);
        }

        public void SetSkillVisuals(RhythmSession session, double time)
        {
            timingTarget.gameObject.SetActive(session != null);
            effects.SetSkill(session, time);
        }

        public void ClearFeedback() { effects.Reset(); }

        float Center(float z) => Mathf.Sin((travel + z) * .008f) * Mathf.SmoothStep(0, 1, z / 110f) * 8;

        public void Render(float delta, float targetSpeed, int lane, bool boosted, float musicPulse)
        {
            visualSpeed = Mathf.Lerp(visualSpeed, targetSpeed, 1 - Mathf.Exp(-delta * 3.5f));
            boostBlend = Mathf.Lerp(boostBlend, boosted ? 1 : 0, 1 - Mathf.Exp(-delta * 3));
            travel += visualSpeed * delta;
            flightClock += delta;
            aircraftX = Mathf.Lerp(aircraftX, (lane - 1) * 3.2f, 1 - Mathf.Exp(-delta * 14));
            float bank = Mathf.Clamp((aircraftX - lastPlaneX) / Mathf.Max(delta, .001f) * -1.8f, -24, 24);
            lastPlaneX = aircraftX;
            aircraft.localPosition = new Vector3(aircraftX, .55f + Mathf.Sin(flightClock * 2.2f) * .045f, 0);
            aircraft.localRotation = Quaternion.Slerp(aircraft.localRotation, Quaternion.Euler(-boostBlend * 2 + Mathf.Sin(flightClock * 1.7f) * .65f, bank * -.12f, bank), 1 - Mathf.Exp(-delta * 10));
            engines.localScale = new Vector3(1, 1, 1 + Mathf.Max(0, visualSpeed - 15) * .035f + boostBlend * .8f + musicPulse * .08f);
            for (int i = 0; i < flaps.Count; i++)
                flaps[i].localRotation = Quaternion.Euler(Mathf.Abs(bank) * .35f + (i == 0 ? bank : -bank) * .4f, 0, 0);
            foreach (var flame in engineLines)
            {
                for (int i = 0; i < flame.positionCount; i++)
                {
                    float t = i / (float)(flame.positionCount - 1);
                    flame.SetPosition(i, new Vector3(Mathf.Sin(flightClock * 29 + i * 1.7f) * t * .035f, Mathf.Cos(flightClock * 24 + i) * t * .025f, -t * 2.1f));
                }
                flame.startColor = AriaPalette.Alpha(Color.Lerp(AriaPalette.Cyan, AriaPalette.Violet, boostBlend) * 1.8f, .9f);
                flame.endColor = AriaPalette.Alpha(AriaPalette.Cyan, 0);
            }

            flightCamera.transform.localPosition = Vector3.Lerp(new Vector3(aircraftX * .10f, 12.5f, -12.5f), new Vector3(aircraftX * .06f, 14f, -15.2f), boostBlend);
            flightCamera.transform.rotation = Quaternion.LookRotation(new Vector3(0, .15f, 11) - flightCamera.transform.position);
            flightCamera.fieldOfView = Mathf.Lerp(56, 62, boostBlend);
            // Attached to the aircraft, level with the ground and independent of runway curvature/bank.
            timingTarget.position = new Vector3(aircraft.position.x, TimingHeight, aircraft.position.z + JudgementZ);
            timingTarget.rotation = Quaternion.Euler(90, 0, 0);

            for (int i = 0; i <= 90; i++)
            {
                float z = -10 + i * 2.2f;
                float x = Center(z);
                runwayVertices[i * 2] = new Vector3(x - 5.1f, -.12f, z);
                runwayVertices[i * 2 + 1] = new Vector3(x + 5.1f, -.12f, z);
                for (int line = 0; line < trackLines.Count; line++)
                    trackLines[line].SetPosition(i, new Vector3(x - 4.8f + line * 3.2f, -.09f, z));
            }
            runway.vertices = runwayVertices;
            runway.RecalculateBounds();
            runwayProperties.SetFloat("_Travel",travel);
            runwayProperties.SetFloat("_Lane",LanePosition);
            runwayProperties.SetFloat("_Pulse",musicPulse);
            runwayProperties.SetFloat("_Boost",boostBlend);
            runwayRenderer.SetPropertyBlock(runwayProperties);

            for (int i = 0; i < arches.Count; i++)
            {
                float z = -8 + Mathf.Repeat(i * 32 - travel, 224);
                arches[i].localPosition = new Vector3(Center(z), -.05f, z);
                arches[i].localScale = Vector3.one * (1 + musicPulse * .012f);
            }
            for (int i = 0; i < pylons.Count; i++)
            {
                float z = -12 + Mathf.Repeat((i / 2) * 14 - travel, 224);
                pylons[i].localPosition = new Vector3(Center(z) + (i % 2 == 0 ? -6.4f : 6.4f), -.25f, z);
            }
            planetOrbit.localRotation = Quaternion.Euler(62, -18, 12 + flightClock * .18f);
            for (int i = 0; i < trails.Count; i++)
            {
                var p = trails[i].localPosition;
                p.z = -9 + Mathf.Repeat(i * 9.1f - travel, 170);
                p.x = Center(p.z) + (i % 2 == 0 ? -1 : 1) * (7 + (i % 5) * 2.2f);
                trails[i].localPosition = p;
            }
            effects.Render(delta, visualSpeed, boostBlend, musicPulse);
        }

        public void ShowNotes(SongChart chart, Judgement[] results, double songTime, int holdingIndex = -1)
        {
            int shown = 0;
            for (int i = 0; i < chart.notes.Length && shown < noteViews.Length; i++)
            {
                var note = chart.notes[i];
                bool holding = i == holdingIndex;
                double distanceInTime = holding ? 0 : note.time - songTime;
                if (results[i] != Judgement.Pending || distanceInTime < -.30 || distanceInTime > 4.5) continue;
                float z = JudgementZ + (float)distanceInTime * visualSpeed;
                var view = noteViews[shown++];
                view.root.SetActive(true);
                view.root.transform.localPosition = new Vector3(Center(z) - Center(JudgementZ) + (note.DisplayLane - 1) * 3.2f, note.IsSpace ? TimingHeight : 1.10f, z);
                // Upright pick notes arrive over the aircraft-following floor cue.
                view.root.transform.rotation = note.IsSpace ? Quaternion.identity : Quaternion.Euler(15, 0, 0);
                Color color = NoteGlyph.Tint(note.type);
                view.rim.startColor = view.rim.endColor = color;
                view.inner.startColor = view.inner.endColor = AriaPalette.Alpha(color, .55f);
                float near = 1 - Mathf.Clamp01((float)distanceInTime / 1.3f);
                view.halo.startColor = view.halo.endColor = AriaPalette.Alpha(color, .10f + near * .16f);
                view.halo.transform.localScale = Vector3.one * (1.25f - near * .18f);
                view.stem.startColor = AriaPalette.Alpha(color, .45f);
                view.stem.endColor = AriaPalette.Alpha(color, 0);
                view.label.text = note.IsHold ? (holding ? "TAHAN  " + Mathf.Max(0, note.EndTime - (float)songTime).ToString("0.0") + "s" : "TAHAN SPASI") : note.IsSpace ? "SPASI" : "";
                view.label.color = color;
                view.label.gameObject.SetActive(note.IsSpace);
                view.label.transform.rotation = flightCamera.transform.rotation;
                view.arrow.gameObject.SetActive(note.IsDirection || note.IsSpace);
                view.rim.gameObject.SetActive(!note.IsSpace);
                view.halo.gameObject.SetActive(!note.IsSpace);
                view.stem.gameObject.SetActive(!note.IsSpace);
                view.inner.gameObject.SetActive(!note.IsDirection && !note.IsSpace);
                view.glyph.gameObject.SetActive(note.type < 2);
                view.barGlow.gameObject.SetActive(note.IsSpace);
                if (note.type < 2 && view.kind != note.type)
                {
                    view.glyph.sharedMesh = musicGlyphs[note.type];
                    glyphProperties.SetColor("_BaseColor", color);
                    view.glyphRenderer.SetPropertyBlock(glyphProperties);
                }
                if (view.kind != note.type && !note.IsSpace)
                    for (int point = 0; point < 48; point++)
                    {
                        var shapePoint = NoteGlyph.OutlinePoint(note.type, point);
                        view.rim.SetPosition(point, shapePoint * .66f);
                        view.inner.SetPosition(point, shapePoint * .49f);
                        view.halo.SetPosition(point, shapePoint * .80f);
                    }
                view.holdBody.SetActive(note.IsHold);
                view.holdTail.gameObject.SetActive(note.IsHold);
                if (note.IsHold)
                {
                    float length = Mathf.Max(.02f, (note.EndTime - (float)songTime) * visualSpeed - (float)distanceInTime * visualSpeed);
                    var v = view.holdVertices;
                    v[0] = new Vector3(-5, 0, 0); v[1] = new Vector3(5, 0, 0);
                    float bend = Center(z + length) - Center(z);
                    v[2] = new Vector3(-5 + bend, 0, length); v[3] = new Vector3(5 + bend, 0, length);
                    view.holdRibbon.vertices = v; view.holdRibbon.RecalculateBounds();
                    view.holdTail.SetPosition(0, v[2]); view.holdTail.SetPosition(1, v[3]);
                    view.holdTail.startColor = view.holdTail.endColor = AriaPalette.NoteYellow;
                }
                view.kind = note.type;
                if (note.IsSpace)
                {
                    view.arrow.positionCount = 2;
                    view.arrow.widthMultiplier = .14f;
                    view.arrow.SetPosition(0, new Vector3(-5, 0, 0));
                    view.arrow.SetPosition(1, new Vector3(5, 0, 0));
                    view.barGlow.startColor = view.barGlow.endColor = AriaPalette.Alpha(color, .22f);
                }
                else if (note.IsDirection)
                {
                    view.arrow.positionCount = 5;
                    view.arrow.widthMultiplier = .095f;
                    view.arrow.SetPositions(note.Direction < 0 ? LeftArrow : RightArrow);
                }
                view.arrow.startColor = view.arrow.endColor = color;
                view.root.transform.localScale = Vector3.one * (note.IsSpace ? 1 : note.IsDirection ? 1.10f : 1.05f);
            }
            for (int i = shown; i < noteViews.Length; i++) noteViews[i].root.SetActive(false);
        }

        public void HideNotes() { foreach (var view in noteViews) view.root.SetActive(false); }

        public void Impact(int lane, Judgement judgement, bool rescued = false)
        {
            effects.Impact(lane, judgement, rescued);
        }

        public void ImpactSpace(Judgement judgement, bool rescued = false) => effects.ImpactAt(aircraft.position.x, judgement, rescued);

        void BuildTimingTarget()
        {
            timingTarget = new GameObject("TimingTarget").transform;
            timingTarget.SetParent(aircraft, false);
            var outer = Ring("TimingCircle", timingTarget, 1.02f, materials[4], .055f);
            outer.startColor = outer.endColor = AriaPalette.Alpha(AriaPalette.Ink, .94f);
            timingTarget.gameObject.SetActive(false);
        }

        void BuildRunway()
        {
            runwayVertices = new Vector3[182];
            var tris = new int[90 * 6];
            for (int i = 0; i < 90; i++)
            {
                int a = i * 2, t = i * 6;
                tris[t] = a; tris[t + 1] = a + 2; tris[t + 2] = a + 1;
                tris[t + 3] = a + 1; tris[t + 4] = a + 2; tris[t + 5] = a + 3;
            }
            runway = new Mesh { name = "OrbitalRunway" };
            runway.MarkDynamic();
            runway.vertices = runwayVertices;
            runway.triangles = tris;
            var uv = new Vector2[182];
            for (int i = 0; i <= 90; i++) { uv[i*2]=new Vector2(0,i*2.2f); uv[i*2+1]=new Vector2(1,i*2.2f); }
            runway.uv=uv;
            generatedMeshes.Add(runway);
            runwayRenderer=MeshObject("OrbitalRunway", runway, materials[0], transform).GetComponent<Renderer>();
            for (int i = 0; i < 4; i++)
            {
                var line = Line("RunwayLine" + i, transform, i == 0 || i == 3 ? materials[2] : materials[3], i == 0 || i == 3 ? .085f : .025f);
                line.positionCount = 91;
                trackLines.Add(line);
            }
            for (int i = 0; i < 7; i++)
            {
                var archRoot = new GameObject("OrbitalGate" + i).transform;
                archRoot.SetParent(transform, false);
                var points = new[] { new Vector3(-6.2f,-.4f,0), new Vector3(-6.2f,5,0), new Vector3(-3.5f,7.4f,0), new Vector3(3.5f,7.4f,0), new Vector3(6.2f,5,0), new Vector3(6.2f,-.4f,0) };
                var structure = Line("GateFrame", archRoot, materials[1], .30f);
                structure.positionCount = points.Length;
                structure.SetPositions(points);
                var edge = Line("GateLight", archRoot, materials[4], .025f);
                edge.positionCount = points.Length;
                edge.SetPositions(points);
                edge.startColor = edge.endColor = AriaPalette.Alpha(i % 2 == 0 ? AriaPalette.Violet : AriaPalette.Cyan, .55f);
                arches.Add(archRoot);
            }
            for (int i = 0; i < 32; i++)
            {
                var pylon = new GameObject("RunwayBeacon" + i).transform;
                pylon.SetParent(transform, false);
                var frame = Line("Beacon", pylon, materials[1], .20f);
                frame.positionCount = 3;
                frame.SetPositions(new[] { new Vector3(0,-1.2f,0), Vector3.zero, new Vector3(i % 2 == 0 ? -.55f : .55f,.3f,0) });
                var tip = Line("BeaconLight", pylon, materials[2], .08f);
                tip.positionCount = 2;
                tip.SetPositions(new[] { new Vector3(0,.02f,0), new Vector3(i % 2 == 0 ? -.5f : .5f,.3f,0) });
                pylons.Add(pylon);
            }
        }

        void BuildAircraft()
        {
            aircraft = new GameObject("Aircraft").transform;
            aircraft.SetParent(transform, false);
            // Deliberately tapered custom geometry: swept wings, ceramic fuselage, canopy.
            var hull = MeshFrom(new[] {
                new Vector3(0,.17f,2.0f), new Vector3(-.40f,0,-1.1f), new Vector3(.40f,0,-1.1f),
                new Vector3(0,.43f,-.55f), new Vector3(0,-.15f,-.7f)
            }, new[] { 0,3,1, 0,2,3, 0,1,4, 0,4,2, 1,3,2, 1,2,4 });
            MeshObject("CeramicFuselage", hull, materials[7], aircraft);
            var wing = MeshFrom(new[] {
                new Vector3(0,.02f,.85f), new Vector3(-2.0f,-.04f,-.85f), new Vector3(-.48f,.04f,-.53f),
                new Vector3(0,.02f,.85f), new Vector3(.48f,.04f,-.53f), new Vector3(2.0f,-.04f,-.85f),
                new Vector3(-.3f,.12f,-.65f), new Vector3(-1.0f,.16f,-1.45f), new Vector3(-.16f,.12f,-1.05f),
                new Vector3(.3f,.12f,-.65f), new Vector3(.16f,.12f,-1.05f), new Vector3(1.0f,.16f,-1.45f)
            }, new[] {0,2,1,3,5,4,6,8,7,9,11,10});
            MeshObject("SweptWings", wing, materials[7], aircraft);
            // Give the wings a visible edge instead of a single paper-thin face.
            for (int side = -1; side <= 1; side += 2)
            {
                var a = new Vector3(0,.02f,.85f);
                var b = new Vector3(side*2,-.04f,-.85f);
                var c = new Vector3(side*.48f,.04f,-.53f);
                var depth = new Vector3(0,-.10f,0);
                MeshObject("WingStructure", MeshFrom(new[] { a,b,c,a+depth,b+depth,c+depth },
                    new[] {3,5,4,0,3,4,0,4,1,1,4,5,1,5,2,2,5,3,2,3,0}), materials[7], aircraft);
                var podVertices = new Vector3[16];
                var podTriangles = new int[8*6];
                for (int section = 0; section < 2; section++)
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * Mathf.PI / 4;
                    float radius = section == 0 ? .20f : .14f;
                    podVertices[section*8+i] = new Vector3(side*.55f+Mathf.Cos(angle)*radius, .06f+Mathf.Sin(angle)*radius, section == 0 ? -.20f : -1.12f);
                }
                for (int i = 0; i < 8; i++)
                {
                    int next = (i+1)%8, t = i*6;
                    podTriangles[t]=i; podTriangles[t+1]=next; podTriangles[t+2]=i+8;
                    podTriangles[t+3]=next; podTriangles[t+4]=next+8; podTriangles[t+5]=i+8;
                }
                MeshObject("EngineHousing", MeshFrom(podVertices,podTriangles), materials[7], aircraft);
            }
            // Dark insets and a second silhouette layer make the ceramic wings readable in motion.
            for (int side = -1; side <= 1; side += 2)
            {
                MeshObject("WingInset", MeshFrom(new[] {
                    new Vector3(side*.45f,.065f,.10f), new Vector3(side*1.62f,.015f,-.78f),
                    new Vector3(side*.62f,.075f,-.54f)
                }, new[] {0,1,2}), materials[8], aircraft);
                MeshObject("VerticalStabilizer", MeshFrom(new[] {
                    new Vector3(side*.45f,.08f,-.55f), new Vector3(side*.72f,.64f,-.92f),
                    new Vector3(side*.69f,.12f,-1.34f), new Vector3(side*.49f,.05f,-1.21f)
                }, new[] {0,1,2,0,2,3}), materials[7], aircraft);
                var flap = new GameObject("Aileron").transform;
                flap.SetParent(aircraft, false);
                flap.localPosition = new Vector3(side*.95f,0,-.70f);
                MeshObject("AileronSurface", MeshFrom(new[] {
                    Vector3.zero, new Vector3(side*.8f,-.02f,-.1f), new Vector3(side*.25f,-.02f,-.31f)
                }, new[] {0,1,2}), materials[1], flap);
                flaps.Add(flap);
                var intake = Line("IntakeLight", aircraft, materials[4], .045f);
                intake.positionCount = 2;
                intake.SetPositions(new[] { new Vector3(side*.40f,.12f,-.30f), new Vector3(side*.68f,.10f,-.82f) });
                intake.startColor = intake.endColor = AriaPalette.Cyan;
            }
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "CyanCanopy";
            canopy.transform.SetParent(aircraft, false);
            canopy.transform.localPosition = new Vector3(0,.30f,.50f);
            canopy.transform.localScale = new Vector3(.36f,.30f,.92f);
            Destroy(canopy.GetComponent<Collider>());
            canopy.GetComponent<Renderer>().sharedMaterial = materials[8];
            var spine = Line("DorsalSignal", aircraft, materials[2], .025f);
            spine.positionCount = 3;
            spine.SetPositions(new[] { new Vector3(0,.19f,1.72f), new Vector3(0,.45f,-.52f), new Vector3(0,.19f,-1.07f) });
            for (int side = -1; side <= 1; side += 2)
            {
                var edge = Line("WingLight", aircraft, materials[2], .035f);
                edge.positionCount = 3;
                edge.SetPositions(new[] { new Vector3(side*.14f,.05f,.70f), new Vector3(side*1.98f,-.02f,-.86f), new Vector3(side*.46f,.07f,-.53f) });
            }
            engines = new GameObject("EnginePlumes").transform;
            engines.SetParent(aircraft, false);
            for (int side = -1; side <= 1; side += 2)
            {
                var nozzle = Ring("EngineNozzle", aircraft, .15f, materials[2], .045f);
                nozzle.transform.localPosition = new Vector3(side*.55f,.06f,-1.05f);
                var flame = Line("IonTrail", engines, materials[4], .17f);
                flame.transform.localPosition = new Vector3(side*.55f,.06f,-1.05f);
                flame.positionCount = 9;
                flame.startWidth = .17f; flame.endWidth = 0;
                engineLines.Add(flame);
            }
        }

        void BuildSpace()
        {
            var random = new System.Random(912);
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < 650; i++)
            {
                float x = (float)(random.NextDouble() * 300 - 150);
                float y = (float)(random.NextDouble() * 100 + 6);
                float z = (float)(random.NextDouble() * 260 + 8);
                float size = .025f + (float)random.NextDouble() * .11f;
                int k = vertices.Count;
                vertices.Add(new Vector3(x-size,y-size,z)); vertices.Add(new Vector3(x+size,y-size,z)); vertices.Add(new Vector3(x,y+size,z));
                triangles.Add(k); triangles.Add(k+2); triangles.Add(k+1);
            }
            MeshObject("Starfield", MeshFrom(vertices.ToArray(), triangles.ToArray()), materials[5], transform);
            var planet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            planet.name = "VioletPlanet";
            planet.transform.SetParent(transform, false);
            planet.transform.localPosition = new Vector3(42, 34, 155);
            planet.transform.localScale = Vector3.one * 36;
            Destroy(planet.GetComponent<Collider>());
            planet.GetComponent<Renderer>().sharedMaterial = materials[6];
            var atmosphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            atmosphere.name = "PlanetAtmosphere";
            atmosphere.transform.SetParent(planet.transform, false);
            atmosphere.transform.localScale = Vector3.one * 1.045f;
            Destroy(atmosphere.GetComponent<Collider>());
            atmosphere.GetComponent<Renderer>().sharedMaterial = materials[10];
            planetOrbit = new GameObject("PlanetRings").transform;
            planetOrbit.SetParent(transform, false);
            planetOrbit.localPosition = planet.transform.localPosition;
            for (int i = 0; i < 5; i++)
            {
                var orbit = Ring("OrbitalDust" + i, planetOrbit, 24 + i * .8f, materials[4], i == 0 ? .30f : .10f);
                orbit.startColor = orbit.endColor = AriaPalette.Alpha(i % 2 == 0 ? AriaPalette.Violet : AriaPalette.Cyan, .16f - i * .018f);
            }
            // Distant musical arcs frame the horizon without crossing the input corridor.
            for (int side = -1; side <= 1; side += 2)
            {
                var arc = Ring("HorizonArc", transform, 48, materials[4], .065f);
                arc.transform.localPosition = new Vector3(side * 92, 12, 210);
                arc.transform.localRotation = Quaternion.Euler(0, side * 38, 0);
                arc.startColor = arc.endColor = AriaPalette.Alpha(AriaPalette.Violet, .25f);
            }
            for (int i = 0; i < 48; i++)
            {
                var streak = Line("SpeedStreak" + i, transform, i % 3 == 0 ? materials[3] : materials[2], .018f);
                streak.positionCount = 2;
                streak.SetPositions(new[] { Vector3.zero, Vector3.forward * (1.2f + i % 4) });
                streak.transform.localPosition = new Vector3(0, 1 + i % 5, i * 4);
                trails.Add(streak.transform);
            }
        }

        NoteView BuildNote(int index)
        {
            var root = new GameObject("NoteView" + index);
            root.transform.SetParent(transform, false);
            var outer = Ring("SignalRing", root.transform, .66f, materials[4], .08f);
            var inner = Ring("SignalDetail", root.transform, .49f, materials[4], .018f);
            var halo = Ring("ApproachHalo", root.transform, .80f, materials[4], .024f);
            var stem = Line("SignalTrail", root.transform, materials[4], .025f);
            stem.positionCount = 2;
            stem.SetPositions(new[] {new Vector3(0,-.68f,0),new Vector3(0,-1.38f,0)});
            var arrow = Line("DirectionArrow",root.transform,materials[4],.095f);
            arrow.positionCount=5;
            arrow.gameObject.SetActive(false);
            var barGlow = Line("SpaceBarGlow", root.transform, materials[4], .34f);
            barGlow.positionCount = 2;
            barGlow.SetPositions(new[] { new Vector3(-5, 0, 0), new Vector3(5, 0, 0) });
            barGlow.gameObject.SetActive(false);
            var ribbon = MeshFrom(new Vector3[4], new[] { 0, 2, 1, 1, 2, 3 });
            ribbon.MarkDynamic();
            ribbon.colors = new[] { AriaPalette.Alpha(AriaPalette.NoteYellow, .22f), AriaPalette.Alpha(AriaPalette.NoteYellow, .22f), AriaPalette.Alpha(AriaPalette.NoteYellow, .08f), AriaPalette.Alpha(AriaPalette.NoteYellow, .08f) };
            var holdBody = MeshObject("HoldRibbon", ribbon, materials[4], root.transform);
            holdBody.SetActive(false);
            var holdTail = Line("HoldTail", root.transform, materials[4], .11f);
            holdTail.positionCount = 2; holdTail.gameObject.SetActive(false);
            var glyph = MeshObject("MusicGlyph", musicGlyphs[0], materials[4], root.transform);
            glyph.transform.localScale = Vector3.one * 1.02f;
            var labelObject = new GameObject("InputLabel");
            labelObject.transform.SetParent(root.transform, false);
            var label = labelObject.AddComponent<TextMeshPro>();
            label.font = font;
            label.fontSize = 2.2f;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(3.2f,.7f);
            label.transform.localPosition = new Vector3(0,.28f,0);
            label.text = "";
            root.SetActive(false);
            return new NoteView { root = root, rim = outer, inner = inner, label = label, arrow=arrow, halo=halo, stem=stem,
                barGlow=barGlow, holdRibbon=ribbon, holdBody=holdBody, holdTail=holdTail, glyph=glyph.GetComponent<MeshFilter>(), glyphRenderer=glyph.GetComponent<MeshRenderer>() };
        }

        Mesh MeshFrom(Vector3[] vertices, int[] triangles)
        {
            var mesh = new Mesh { name = "AriaGeometry" };
            mesh.vertices = vertices; mesh.triangles = triangles;
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            generatedMeshes.Add(mesh);
            return mesh;
        }

        GameObject MeshObject(string name, Mesh mesh, Material material, Transform parent)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        LineRenderer Line(string name, Transform parent, Material material, float width)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = material;
            line.widthMultiplier = width;
            line.numCapVertices = 3;
            return line;
        }

        LineRenderer Ring(string name, Transform parent, float radius, Material material, float width)
        {
            var ring = Line(name, parent, material, width);
            ring.positionCount = 48;
            ring.loop = true;
            for (int i = 0; i < 48; i++)
            {
                float angle = i * Mathf.PI * 2 / 48;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0));
            }
            return ring;
        }

        void OnDestroy() { foreach (var mesh in generatedMeshes) if (mesh != null) Destroy(mesh); }
    }
}
