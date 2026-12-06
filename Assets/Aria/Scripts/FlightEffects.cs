using System;
using UnityEngine;

namespace AriaSymphony
{
    // Presentation only. The owner supplies delta so pause freezes every effect.
    public sealed class FlightEffects
    {
        readonly ParticleSystem sparks;
        readonly ParticleSystem exhaust;
        readonly LineRenderer[] aura = new LineRenderer[3];
        readonly System.Random random = new System.Random(1045);
        readonly Transform root;
        readonly Transform aircraft;
        readonly Material signal;
        float clock;
        float exhaustRemainder;
        float rescueLife;
        SkillKind skill;
        bool playing;
        bool active;
        bool wasActive;
        bool encoreReady;
        float auraBlend;

        public FlightEffects(Transform parent, Transform aircraft, Material signal, Material particle)
        {
            root = new GameObject("FlightEffects").transform;
            root.SetParent(parent, false);
            this.aircraft = aircraft;
            this.signal = signal;
            sparks = Particles("HitSparks", particle, 384);
            var sparkSettings = sparks.main;
            sparkSettings.startSize3D = true;
            var rewardTint = new MaterialPropertyBlock();
            rewardTint.SetColor("_BaseColor", new Color(2, 2, 2, 1));
            sparks.GetComponent<ParticleSystemRenderer>().SetPropertyBlock(rewardTint);
            exhaust = Particles("IonExhaust", particle, 256);
            for (int i = 0; i < 3; i++)
            {
                aura[i] = Ring("SkillOrbit" + i, root, 1, .028f);
                aura[i].gameObject.SetActive(false);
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
            ImpactAt((lane - 1) * 3.2f, judgement, rescued);
        }

        public void ImpactAt(float x, Judgement judgement, bool rescued)
        {
            bool missed = judgement == Judgement.Miss;
            Color color = missed ? AriaPalette.Rose : AriaPalette.NoteYellow;
            var position = new Vector3(x, FlightWorld.TimingHeight + (missed ? 0 : .70f), FlightWorld.JudgementZ);
            Emit(position, color, missed ? 9 : 12, missed ? 1.8f : 4.6f, !missed);
            if (rescued) rescueLife = 1;
        }

        void Emit(Vector3 position, Color color, int count, float speed, bool thin = false)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2;
                float magnitude = .4f + (float)random.NextDouble() * .6f;
                var velocity = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle) * .7f, (float)random.NextDouble() - .5f) * speed * magnitude;
                var emit = new ParticleSystem.EmitParams
                {
                    position = position, velocity = velocity, startColor = color,
                    startLifetime = thin ? .22f + (float)random.NextDouble() * .16f : .3f + (float)random.NextDouble() * .4f,
                    startSize3D = thin ? new Vector3(.06f, .38f, .06f) : Vector3.one * (.10f + (float)random.NextDouble() * .14f),
                    rotation3D = new Vector3(0, 0, angle * Mathf.Rad2Deg)
                };
                sparks.Emit(emit, 1);
            }
            // Emit starts a stopped system. Keep automatic simulation off; Render owns its clock.
            sparks.Pause(false);
        }

        public void Render(float delta, float speed, float boost, float beat)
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
            exhaustRemainder = rescueLife = auraBlend = 0;
            wasActive = active = playing = false;
            foreach (var ring in aura) ring.gameObject.SetActive(false);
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
