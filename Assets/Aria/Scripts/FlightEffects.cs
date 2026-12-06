using System;
using UnityEngine;

namespace AriaSymphony
{
    // Presentation only. The owner supplies delta so pause freezes every effect.
    public sealed class FlightEffects
    {
        readonly ParticleSystem sparks;
        readonly ParticleSystem exhaust;
        readonly LineRenderer[] receptors = new LineRenderer[3];
        readonly LineRenderer[] aura = new LineRenderer[3];
        readonly Burst[] bursts = new Burst[12];
        readonly System.Random random = new System.Random(1045);
        readonly float[] laneFlash = new float[3];
        readonly Color[] laneColors = new Color[3];
        readonly Transform root;
        readonly Transform aircraft;
        readonly Camera camera;
        readonly Material signal;
        int burstIndex;
        float clock;
        float exhaustRemainder;
        float rescueLife;
        SkillKind skill;
        bool playing;
        bool active;
        bool wasActive;
        bool encoreReady;
        float auraBlend;

        sealed class Burst
        {
            public LineRenderer ring;
            public LineRenderer detail;
            public Color color;
            public float age = 2;
            public bool miss;
        }

        public FlightEffects(Transform parent, Transform aircraft, Camera camera, Material signal, Material particle)
        {
            root = new GameObject("FlightEffects").transform;
            root.SetParent(parent, false);
            this.aircraft = aircraft;
            this.camera = camera;
            this.signal = signal;
            sparks = Particles("HitSparks", particle, 384);
            exhaust = Particles("IonExhaust", particle, 256);
            for (int i = 0; i < 3; i++)
            {
                receptors[i] = Ring("LaneReceptor" + i, root, 1, .035f);
                receptors[i].transform.localPosition = new Vector3((i - 1) * 3.2f, .035f, FlightWorld.JudgementZ);
                receptors[i].transform.localRotation = Quaternion.Euler(90, 0, 0);
                aura[i] = Ring("SkillOrbit" + i, root, 1, .028f);
                aura[i].gameObject.SetActive(false);
                laneColors[i] = AriaPalette.Cyan;
            }
            for (int i = 0; i < bursts.Length; i++)
            {
                var ring = Ring("HitWave" + i, root, .64f, .055f);
                var detail = Ring("HitHalo" + i, ring.transform, .8f, .018f);
                ring.gameObject.SetActive(false);
                bursts[i] = new Burst { ring = ring, detail = detail };
            }
        }

        ParticleSystem Particles(string name, Material material, int maximum)
        {
            var go = new GameObject(name, typeof(ParticleSystem));
            go.transform.SetParent(root, false);
            var system = go.GetComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.maxParticles = maximum;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = AriaPalette.Cyan;
            main.startLifetime = .6f;
            main.startSpeed = 0;
            var emission = system.emission;
            emission.enabled = false;
            var shape = system.shape;
            shape.enabled = false;
            var color = system.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.65f, .3f), new GradientAlphaKey(0, 1) });
            color.color = gradient;
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortMode = ParticleSystemSortMode.Distance;
            return system;
        }

        public void SetSkill(RhythmSession session, double time)
        {
            playing = session != null;
            active = playing && session.BoostActive(time);
            if (playing)
            {
                skill = session.Skill;
                encoreReady = time >= session.EncoreReadyAt;
            }
            if (active && !wasActive)
                Emit(aircraft.position, skill == SkillKind.AutoNote ? AriaPalette.Cyan : AriaPalette.Violet, 28, 3.8f);
            if (!active && wasActive && playing)
                Emit(aircraft.position, AriaPalette.Cyan, 12, 1.8f);
            wasActive = active;
        }

        public void Impact(int lane, Judgement judgement, bool rescued)
        {
            Color color = rescued ? AriaPalette.Violet : judgement == Judgement.Miss ? AriaPalette.Rose :
                judgement == Judgement.Perfect ? AriaPalette.Gold : judgement == Judgement.Good ? AriaPalette.Cyan : AriaPalette.Mint;
            laneFlash[lane] = 1;
            laneColors[lane] = color;
            var burst = bursts[burstIndex++ % bursts.Length];
            burst.age = 0;
            burst.color = color;
            burst.miss = judgement == Judgement.Miss;
            burst.ring.transform.position = new Vector3((lane - 1) * 3.2f, .8f, FlightWorld.JudgementZ);
            burst.ring.transform.rotation = camera.transform.rotation;
            burst.ring.transform.localScale = Vector3.one;
            burst.ring.gameObject.SetActive(true);
            Emit(burst.ring.transform.position, color, burst.miss ? 9 : rescued ? 28 : 18, burst.miss ? 1.8f : 3.4f);
            if (rescued) rescueLife = 1;
        }

        void Emit(Vector3 position, Color color, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2;
                float magnitude = .4f + (float)random.NextDouble() * .6f;
                var velocity = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle) * .7f, (float)random.NextDouble() - .5f) * speed * magnitude;
                var emit = new ParticleSystem.EmitParams
                {
                    position = position, velocity = velocity, startColor = color,
                    startLifetime = .3f + (float)random.NextDouble() * .4f,
                    startSize = .10f + (float)random.NextDouble() * .14f
                };
                sparks.Emit(emit, 1);
            }
            // Emit starts a stopped system. Keep automatic simulation off; Render owns its clock.
            sparks.Pause(false);
        }

        public void Render(float delta, float speed, float lanePosition, float boost, float beat)
        {
            clock += delta;
            rescueLife = Mathf.Max(0, rescueLife - delta);
            sparks.Simulate(delta, false, false, false);
            exhaust.Simulate(delta, false, false, false);
            // Emit into the moving air, rather than attaching an unchanging beam to the ship.
            exhaustRemainder += delta * (playing ? 95 : 35);
            int count = (int)exhaustRemainder;
            exhaustRemainder -= count;
            for (int i = 0; i < count; i++)
            {
                float side = i % 2 == 0 ? -1 : 1;
                var emit = new ParticleSystem.EmitParams
                {
                    position = aircraft.TransformPoint(new Vector3(side * .55f, .06f, -1.05f)),
                    velocity = new Vector3(side * .05f, -.03f, -speed * .7f),
                    startLifetime = .24f + boost * .16f,
                    startSize = .22f + boost * .12f,
                    startColor = Color.Lerp(AriaPalette.Cyan, AriaPalette.Violet, boost)
                };
                exhaust.Emit(emit, 1);
            }
            exhaust.Pause(false);
            for (int i = 0; i < 3; i++)
            {
                laneFlash[i] = Mathf.Max(0, laneFlash[i] - delta * 2.8f);
                float selected = 1 - Mathf.Clamp01(Mathf.Abs(lanePosition - i));
                var color = Color.Lerp(AriaPalette.Cyan, laneColors[i], laneFlash[i]);
                color.a = .14f + selected * .30f + laneFlash[i] * .45f;
                receptors[i].startColor = receptors[i].endColor = color;
                receptors[i].transform.localScale = new Vector3(1.08f + laneFlash[i] * .15f, .72f, 1);
            }
            foreach (var burst in bursts)
            {
                if (burst.age >= .65f) continue;
                burst.age += delta;
                float t = Mathf.Clamp01(burst.age / .65f);
                if (t >= 1) { burst.ring.gameObject.SetActive(false); continue; }
                float scale = burst.miss ? 1 - t * .6f : 1 + (1 - Mathf.Pow(1 - t, 3)) * 1.65f;
                burst.ring.transform.localScale = Vector3.one * scale;
                burst.ring.startColor = burst.ring.endColor = AriaPalette.Alpha(burst.color * 1.5f, (1 - t) * .9f);
                burst.detail.transform.localRotation = Quaternion.Euler(0, 0, t * 80);
                burst.detail.startColor = burst.detail.endColor = AriaPalette.Alpha(burst.color, (1 - t) * .5f);
            }
            float desired = !playing ? 0 : active ? 1 : skill == SkillKind.RhythmAssist ? .35f : skill == SkillKind.Encore && encoreReady ? .35f : rescueLife;
            auraBlend = Mathf.MoveTowards(auraBlend, desired, delta * 3);
            Color auraColor = skill == SkillKind.JudgmentUp || skill == SkillKind.Encore ? AriaPalette.Violet :
                skill == SkillKind.RhythmAssist ? AriaPalette.Mint : AriaPalette.Cyan;
            for (int i = 0; i < aura.Length; i++)
            {
                bool visible = auraBlend > .01f && (i == 0 || active || rescueLife > 0);
                aura[i].gameObject.SetActive(visible);
                if (!visible) continue;
                aura[i].transform.position = aircraft.position + new Vector3(0, -.35f + i * .06f, 0);
                aura[i].transform.rotation = Quaternion.Euler(82 + i * 8, clock * (i % 2 == 0 ? 38 : -30), 0);
                float scale = 1.35f + i * .35f + beat * .06f + rescueLife * .3f;
                aura[i].transform.localScale = new Vector3(scale, scale * (skill == SkillKind.JudgmentUp ? .75f : 1), scale);
                aura[i].startColor = aura[i].endColor = AriaPalette.Alpha(auraColor * 1.5f, auraBlend * (.35f - i * .07f));
            }
        }

        public void Reset()
        {
            sparks.Clear();
            exhaust.Clear();
            burstIndex = 0;
            exhaustRemainder = rescueLife = auraBlend = 0;
            wasActive = active = playing = false;
            foreach (var burst in bursts) { burst.age = 2; burst.ring.gameObject.SetActive(false); }
            foreach (var ring in aura) ring.gameObject.SetActive(false);
            for (int i = 0; i < 3; i++) laneFlash[i] = 0;
        }

        LineRenderer Ring(string name, Transform parent, float radius, float width)
        {
            var go = new GameObject(name, typeof(LineRenderer));
            go.transform.SetParent(parent, false);
            var line = go.GetComponent<LineRenderer>();
            line.sharedMaterial = signal;
            line.useWorldSpace = false;
            line.loop = true;
            line.widthMultiplier = width;
            line.positionCount = 48;
            line.startColor = line.endColor = AriaPalette.Alpha(AriaPalette.Cyan, .3f);
            for (int i = 0; i < 48; i++)
            {
                float angle = i * Mathf.PI * 2 / 48;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius);
            }
            return line;
        }
    }
}
