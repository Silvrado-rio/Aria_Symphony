using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace AriaSymphony
{
    public sealed class FlightWorld : MonoBehaviour
    {
        [SerializeField] Camera flightCamera;
        [SerializeField] Material[] materials;
        [SerializeField] TMP_FontAsset font;
        readonly List<Mesh> generatedMeshes = new List<Mesh>();
        readonly List<LineRenderer> trackLines = new List<LineRenderer>();
        readonly List<Transform> arches = new List<Transform>();
        readonly List<Transform> trails = new List<Transform>();
        readonly List<Pulse> pulses = new List<Pulse>();
        NoteView[] noteViews;
        Transform aircraft;
        Transform engines;
        Mesh runway;
        Vector3[] runwayVertices;
        LineRenderer judgementLine;
        Renderer runwayRenderer;
        MaterialPropertyBlock runwayProperties;
        float travel;
        float visualSpeed = 15;
        float aircraftX;
        float boostBlend;
        float lastPlaneX;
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
        }
        static readonly Vector3[] LeftArrow = { new Vector3(.08f,.32f,0), new Vector3(-.30f,0,0), new Vector3(.08f,-.32f,0), new Vector3(-.30f,0,0), new Vector3(.48f,0,0) };
        static readonly Vector3[] RightArrow = { new Vector3(-.08f,.32f,0), new Vector3(.30f,0,0), new Vector3(-.08f,-.32f,0), new Vector3(.30f,0,0), new Vector3(-.48f,0,0) };
        sealed class Pulse { public Transform root; public float age; public LineRenderer rim; }

        public void Initialize()
        {
            if (materials == null || materials.Length < 9 || flightCamera == null || font == null)
                throw new InvalidOperationException("FlightWorld belum dikonfigurasi oleh scene builder.");
            runwayProperties = new MaterialPropertyBlock();
            BuildRunway();
            BuildAircraft();
            BuildSpace();
            noteViews = new NoteView[40];
            for (int i = 0; i < noteViews.Length; i++) noteViews[i] = BuildNote(i);
            for (int i = 0; i < 8; i++)
            {
                var ring = Ring("Impact" + i, transform, 1, materials[4], .055f);
                ring.gameObject.SetActive(false);
                pulses.Add(new Pulse { root = ring.transform, rim = ring, age = 10 });
            }
        }

        public void ResetFlight()
        {
            travel = 0;
            aircraftX = 0;
            lastPlaneX = 0;
            visualSpeed = 15;
            foreach (var view in noteViews) view.root.SetActive(false);
            foreach (var pulse in pulses) pulse.root.gameObject.SetActive(false);
        }

        float Center(float z) => Mathf.Sin((travel + z) * .008f) * Mathf.SmoothStep(0, 1, z / 110f) * 8;

        public void Render(float delta, float targetSpeed, int lane, bool boosted, float musicPulse)
        {
            visualSpeed = Mathf.Lerp(visualSpeed, targetSpeed, 1 - Mathf.Exp(-delta * 3.5f));
            boostBlend = Mathf.Lerp(boostBlend, boosted ? 1 : 0, 1 - Mathf.Exp(-delta * 3));
            travel += visualSpeed * delta;
            aircraftX = Mathf.Lerp(aircraftX, (lane - 1) * 3.2f, 1 - Mathf.Exp(-delta * 14));
            float bank = Mathf.Clamp((aircraftX - lastPlaneX) / Mathf.Max(delta, .001f) * -1.8f, -24, 24);
            lastPlaneX = aircraftX;
            aircraft.localPosition = new Vector3(aircraftX, .55f + Mathf.Sin(travel * .12f) * .035f, 0);
            aircraft.localRotation = Quaternion.Slerp(aircraft.localRotation, Quaternion.Euler(0, 0, bank), 1 - Mathf.Exp(-delta * 10));
            engines.localScale = new Vector3(1, 1, 1 + (visualSpeed - 15) * .045f + boostBlend * .7f);

            flightCamera.transform.localPosition = Vector3.Lerp(new Vector3(aircraftX * .10f, 6.9f, -13.2f), new Vector3(aircraftX * .06f, 7.8f, -16.5f), boostBlend);
            flightCamera.transform.rotation = Quaternion.LookRotation(new Vector3(0, .4f, 28) - flightCamera.transform.position);
            flightCamera.fieldOfView = Mathf.Lerp(56, 62, boostBlend);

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
            runwayRenderer.SetPropertyBlock(runwayProperties);

            for (int i = 0; i < arches.Count; i++)
            {
                float z = 12 + Mathf.Repeat(i * 24 - travel * .55f, 168);
                arches[i].localPosition = new Vector3(Center(z), -.05f, z);
                arches[i].localScale = Vector3.one * (1 + musicPulse * .012f);
            }
            for (int i = 0; i < trails.Count; i++)
            {
                var p = trails[i].localPosition;
                p.z = -9 + Mathf.Repeat(i * 9.1f - travel, 170);
                p.x = Center(p.z) + (i % 2 == 0 ? -1 : 1) * (7 + (i % 5) * 2.2f);
                trails[i].localPosition = p;
            }
            for (int i = 0; i < pulses.Count; i++)
            {
                var pulse = pulses[i];
                if (!pulse.root.gameObject.activeSelf) continue;
                pulse.age += delta;
                if (pulse.age > .45f) { pulse.root.gameObject.SetActive(false); continue; }
                pulse.root.localScale = Vector3.one * (1 + pulse.age * 5);
                pulse.rim.startColor = pulse.rim.endColor = AriaPalette.Alpha(pulse.rim.startColor, 1 - pulse.age / .45f);
            }
        }

        public void ShowNotes(SongChart chart, Judgement[] results, double songTime)
        {
            int shown = 0;
            for (int i = 0; i < chart.notes.Length && shown < noteViews.Length; i++)
            {
                var note = chart.notes[i];
                double distanceInTime = note.time - songTime;
                if (results[i] != Judgement.Pending || distanceInTime < -.30 || distanceInTime > 4.5) continue;
                float z = (float)distanceInTime * visualSpeed;
                var view = noteViews[shown++];
                view.root.SetActive(true);
                view.root.transform.localPosition = new Vector3(Center(z) + (note.DisplayLane - 1) * 3.2f, .70f, z);
                view.root.transform.rotation = flightCamera.transform.rotation;
                Color color = note.IsDirection ? AriaPalette.Gold : note.type == 0 ? AriaPalette.Mint : AriaPalette.Cyan;
                view.rim.startColor = view.rim.endColor = color * 1.5f;
                view.inner.startColor = view.inner.endColor = AriaPalette.Alpha(color, .48f);
                view.label.text = note.IsDirection ? "" : note.type == 0 ? "J" : "K";
                view.label.color = color;
                view.arrow.gameObject.SetActive(note.IsDirection);
                view.inner.gameObject.SetActive(!note.IsDirection);
                if (note.IsDirection)
                {
                    view.arrow.SetPositions(note.Direction < 0 ? LeftArrow : RightArrow);
                    view.arrow.startColor = view.arrow.endColor = AriaPalette.Gold;
                }
                view.root.transform.localScale = Vector3.one * (note.IsDirection ? 1.10f : .80f);
            }
            for (int i = shown; i < noteViews.Length; i++) noteViews[i].root.SetActive(false);
        }

        public void HideNotes() { foreach (var view in noteViews) view.root.SetActive(false); }

        public void Impact(int lane, Judgement judgement)
        {
            foreach (var pulse in pulses)
            {
                if (pulse.root.gameObject.activeSelf) continue;
                pulse.root.position = new Vector3((lane - 1) * 3.2f, .85f, 0);
                pulse.root.rotation = flightCamera.transform.rotation;
                pulse.root.localScale = Vector3.one;
                pulse.age = 0;
                Color color = judgement == Judgement.Miss ? AriaPalette.Rose : judgement == Judgement.Perfect ? AriaPalette.Gold : AriaPalette.Cyan;
                pulse.rim.startColor = pulse.rim.endColor = color * 1.5f;
                pulse.root.gameObject.SetActive(true);
                break;
            }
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
            runway.vertices = runwayVertices;
            runway.triangles = tris;
            var uv = new Vector2[182];
            for (int i = 0; i <= 90; i++) { uv[i*2]=new Vector2(0,i*2.2f); uv[i*2+1]=new Vector2(1,i*2.2f); }
            runway.uv=uv;
            generatedMeshes.Add(runway);
            runwayRenderer=MeshObject("OrbitalRunway", runway, materials[0], transform).GetComponent<Renderer>();
            for (int i = 0; i < 4; i++)
            {
                var line = Line("RunwayLine" + i, transform, i == 0 || i == 3 ? materials[2] : materials[3], i == 0 || i == 3 ? .13f : .045f);
                line.positionCount = 91;
                trackLines.Add(line);
            }
            judgementLine = Line("JudgementLine", transform, materials[4], .07f);
            judgementLine.positionCount = 2;
            judgementLine.SetPositions(new[] { new Vector3(-5.1f, .08f, 0), new Vector3(5.1f, .08f, 0) });
            for (int i = 0; i < 7; i++)
            {
                var arch = Line("OrbitalGate" + i, transform, i % 2 == 0 ? materials[3] : materials[2], .07f);
                arch.positionCount = 4;
                arch.SetPositions(new[] { new Vector3(-5.9f, .1f, 0), new Vector3(-5.9f, 5.7f, 0), new Vector3(5.9f, 5.7f, 0), new Vector3(5.9f, .1f, 0) });
                arches.Add(arch.transform);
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
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "CyanCanopy";
            canopy.transform.SetParent(aircraft, false);
            canopy.transform.localPosition = new Vector3(0,.30f,.50f);
            canopy.transform.localScale = new Vector3(.36f,.30f,.92f);
            Destroy(canopy.GetComponent<Collider>());
            canopy.GetComponent<Renderer>().sharedMaterial = materials[8];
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
                var flame = Line("IonTrail", engines, materials[2], .16f);
                flame.positionCount = 2;
                flame.SetPositions(new[] { new Vector3(side * .28f,.02f,-.85f), new Vector3(side * .28f,-.02f,-3.1f) });
                flame.startWidth = .18f; flame.endWidth = .01f;
            }
        }

        void BuildSpace()
        {
            var random = new System.Random(912);
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < 400; i++)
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
            planet.transform.localPosition = new Vector3(39, 30, 145);
            planet.transform.localScale = Vector3.one * 22;
            Destroy(planet.GetComponent<Collider>());
            planet.GetComponent<Renderer>().sharedMaterial = materials[6];
            var orbit = Ring("PlanetOrbit", transform, 20, materials[3], .11f);
            orbit.transform.localPosition = planet.transform.localPosition;
            orbit.transform.localRotation = Quaternion.Euler(65, 15, 18);
            for (int i = 0; i < 32; i++)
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
            var arrow = Line("DirectionArrow",root.transform,materials[4],.095f);
            arrow.positionCount=5;
            arrow.gameObject.SetActive(false);
            var labelObject = new GameObject("InputLabel");
            labelObject.transform.SetParent(root.transform, false);
            var label = labelObject.AddComponent<TextMeshPro>();
            label.font = font;
            label.fontSize = 5;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(1.2f,1.2f);
            label.text = "J";
            root.SetActive(false);
            return new NoteView { root = root, rim = outer, inner = inner, label = label, arrow=arrow };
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
