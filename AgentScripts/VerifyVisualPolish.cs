using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

// Editor-only scenarios: staged captures are separate from the real-time playthrough.
public static class VerifyVisualPolish
{
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    public static string Stage(int pilot = 0, int scenario = 0)
    {
        if (!EditorApplication.isPlaying) throw new Exception("Enter Play Mode first.");
        EditorApplication.isPaused = true;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        game.ShowMenu();
        game.SelectCharacter(pilot);
        game.SelectDifficulty(0);
        game.StartRun();
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        var ui = UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        ui.GetComponent<Canvas>().enabled = true;
        var session = game.Session;
        double time = 24;
        if (session.IsActiveSkill)
        {
            for (int i = 0; i < game.CurrentChart.energyCapacity; i++) session.Resolve(i, Judgement.Perfect, game.CurrentChart.notes[i].time);
            time = session.BoostStartedAt + .8;
        }
        for (int i = 0; i < game.CurrentChart.notes.Length; i++)
            if (game.CurrentChart.notes[i].time < time && session.Results[i] == Judgement.Pending)
                session.Resolve(i, Judgement.Perfect, game.CurrentChart.notes[i].time);
        typeof(FlightGame).GetField("dspStart", Private).SetValue(game, AudioSettings.dspTime - time);
        game.MusicSource.time = (float)time;
        for (int i = 0; i < 75; i++)
        {
            world.SetSkillVisuals(session, time);
            world.Render(1f / 60, session.SpeedAt(time), 1, session.AutoActive(time), .35f);
            ui.UpdateHud(session, time, game.MusicSource.clip.length, 1f / 60);
        }
        world.ShowNotes(game.CurrentChart, session.Results, time);
        foreach (var group in ui.GetComponentsInChildren<CanvasGroup>(true))
            if (group.name != "SkillAnnouncement") group.alpha = 1;
        if (scenario == 1)
        {
            world.Impact(1, Judgement.Perfect);
            ui.Feedback(Judgement.Perfect);
            world.Render(.06f, session.SpeedAt(time), 1, session.AutoActive(time), .65f);
        }
        else if (scenario == 2)
        {
            world.Impact(1, Judgement.Miss);
            ui.Feedback(Judgement.Miss);
            world.Render(.08f, session.SpeedAt(time), 1, false, 0);
            ui.UpdateHud(session, time, game.MusicSource.clip.length, .08f);
        }
        else if (scenario == 3)
        {
            int pending = Array.FindIndex(session.Results, x => x == Judgement.Pending);
            typeof(FlightGame).GetMethod("Resolve", Private).Invoke(game, new object[] { pending, Judgement.Miss, time });
            world.SetSkillVisuals(session, time);
            world.Render(.06f, session.SpeedAt(time), 1, false, .4f);
            ui.UpdateHud(session, time, game.MusicSource.clip.length, .06f);
        }
        return "Staged " + session.Skill + ", scenario " + scenario + "; Editor paused for capture. This is not a playthrough.";
    }

    public static string Closeup()
    {
        Stage(2, 0);
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        UnityEngine.Object.FindAnyObjectByType<FlightUI>().GetComponent<Canvas>().enabled = false;
        var camera = world.FlightCamera;
        camera.transform.position = new Vector3(4.2f, 3.2f, -6.3f);
        camera.transform.LookAt(new Vector3(0, .5f, .2f));
        camera.fieldOfView = 42;
        return "Aircraft close-up staged; next Stage restores the gameplay camera and HUD.";
    }

    public static string StageResults()
    {
        EditorApplication.isPaused = false;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var ui = UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        ui.GetComponent<Canvas>().enabled = true;
        game.ShowMenu();
        game.SelectCharacter(1);
        game.SelectDifficulty(1);
        game.StartRun();
        for (int i = 0; i < game.CurrentChart.notes.Length; i++)
            game.Session.Resolve(i, Judgement.Perfect, game.CurrentChart.notes[i].time);
        typeof(FlightGame).GetMethod("CompleteRun", Private).Invoke(game, null);
        return "Staged completed Hard results for layout capture; full-song proof is in the separate driver report.";
    }

    public static string CheckEffects()
    {
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        int systems = world.GetComponentsInChildren<ParticleSystem>(true).Length;
        int objects = world.GetComponentsInChildren<Transform>(true).Length;
        int score = game.Session.Score;
        for (int i = 0; i < 30; i++) world.Impact(i % 3, i % 4 == 0 ? Judgement.Miss : Judgement.Perfect);
        Assert(world.GetComponentsInChildren<ParticleSystem>(true).Length == systems, "Particle system count grew");
        Assert(world.GetComponentsInChildren<Transform>(true).Length == objects, "Effect object count grew");
        Assert(game.Session.Score == score, "Presentation modified scoring");
        var sparks = world.GetComponentsInChildren<ParticleSystem>(true).Single(x => x.name == "HitSparks");
        Assert(sparks.particleCount > 0 && sparks.particleCount <= sparks.main.maxParticles, "Sparks missing or unbounded");
        for (int i = 0; i < 12; i++) world.Render(.1f, 15, 1, false, 0);
        Assert(sparks.particleCount == 0, "Impact particles did not expire");
        Assert(!world.GetComponentsInChildren<LineRenderer>(true).Any(x => x.name.StartsWith("HitWave")), "Extra impact rings compete with the timing circle");
        game.StartRun();
        Assert(sparks.particleCount == 0, "Restart kept previous sparks");
        Assert(!world.GetComponentsInChildren<LineRenderer>(true).Any(x => x.name.StartsWith("SkillOrbit") && x.gameObject.activeSelf), "Restart kept skill aura");
        Assert(game.Session.Resolved == 0 && game.Session.Score == 0, "Restart kept previous results");
        return "9 effect checks passed: fixed object/system count, score isolation, bounded sparks, expiry, no extra hit rings, clean restart and aura reset.";
    }

    public static async Task<string> CheckPause()
    {
        EditorApplication.isPaused = false;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        game.StartRun();
        await Task.Delay(1000);
        world.Impact(1, Judgement.Perfect);
        game.TogglePause();
        double time = game.SongTime;
        var sparks = world.GetComponentsInChildren<ParticleSystem>(true).Single(x => x.name == "HitSparks");
        var particles = new ParticleSystem.Particle[384];
        int count = sparks.GetParticles(particles);
        Assert(count > 0, "No particles at pause");
        float remaining = particles[0].remainingLifetime;
        Vector3 plane = world.transform.Find("Aircraft").localPosition;
        await Task.Delay(350);
        int after = sparks.GetParticles(particles);
        Assert(game.SongTime == time, "Song time advanced during pause");
        Assert(after == count && particles[0].remainingLifetime == remaining, "Particles advanced during pause");
        Assert(world.transform.Find("Aircraft").localPosition == plane, "Aircraft animated during pause");
        game.TogglePause();
        await Task.Delay(100);
        sparks.GetParticles(particles);
        Assert(game.SongTime > time && particles[0].remainingLifetime < remaining, "Effects/audio did not resume");
        game.ShowMenu();
        return "Pause/resume passed: song clock, aircraft and particles freeze and resume together.";
    }

    public static string CheckShaders()
    {
        foreach (string name in new[] { "Aria/Planet", "Aria/Atmosphere", "Aria/Particle", "Aria/Runway", "Aria/OrbitalSky" })
        {
            var shader = Shader.Find(name);
            Assert(shader != null && shader.isSupported, "Shader unavailable: " + name);
            var messages = ShaderUtil.GetShaderMessages(shader);
            Assert(!messages.Any(x => x.severity.ToString() == "Error"), "Shader compile error: " + name);
        }
        return "All five visual shaders supported with no shader compiler errors.";
    }

    static void Assert(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
