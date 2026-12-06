using System;
using System.Linq;
using System.Reflection;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

public static class VerifyNoteControls
{
    static readonly BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    static int checks;
    static void Check(bool condition, string message) { checks++; if (!condition) throw new Exception(message); }

    static int Prepare(int pilot, int lane, int minimumIndex=0)
    {
        EditorApplication.isPaused = true;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        if (game == null) throw new InvalidOperationException("Open Assets/Scenes/AriaSymphony.unity before running the check.");
        game.ShowMenu(); game.SelectDifficulty(0); game.SelectCharacter(pilot); game.StartRun();
        int index = Array.FindIndex(game.CurrentChart.notes, minimumIndex, note => note.IsSpace && !note.IsHold);
        for (int i = 0; i < index; i++) game.Session.Resolve(i, Judgement.Perfect, pilot==0 ? game.CurrentChart.notes[index].time-.5 : game.CurrentChart.notes[i].time);
        while (game.Lane != lane) game.Move(lane > game.Lane ? 1 : -1);
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        for (int i = 0; i < 30; i++) world.Render(1f/60, game.CurrentChart.startSpeed, lane, false, 0);
        return index;
    }

    static void At(double time)
    {
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        typeof(FlightGame).GetField("dspStart", Private).SetValue(game, AudioSettings.dspTime-time);
    }

    public static string Run()
    {
        checks = 0;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        for (int lane = 0; lane < 3; lane++)
        {
            int index = Prepare(2, lane);
            At(game.CurrentChart.notes[index].time);
            int before = game.Session.Score;
            game.PressNote(0); game.PressNote(1);
            Check(game.Session.Results[index] == Judgement.Pending, "J/K consumed the Space bar");
            game.PressNote(4);
            Check(game.Session.Results[index] == Judgement.Perfect && game.Session.Score == before+100, "Space failed in lane " + lane);
            Check(Math.Abs(world.LanePosition-lane)<.02f && game.Lane==lane, "Space moved the aircraft");
            game.PressNote(4);
            Check(game.Session.Score == before+100, "Duplicate Space input scored twice");
        }
        int autoIndex = Prepare(0, 2, game.CurrentChart.energyCapacity);
        double autoTime = game.CurrentChart.notes[autoIndex].time;
        Check(game.Session.AutoActive(autoTime), "Test Space bar is outside Auto-note");
        At(autoTime+.01);
        typeof(FlightGame).GetMethod("Update", Private).Invoke(game, null);
        Check(game.Session.Results[autoIndex] == Judgement.Perfect && game.Lane==2, "Auto-note did not take Space without steering");
        int encoreIndex = Prepare(3, 0);
        At(game.CurrentChart.notes[encoreIndex].time + game.Session.HitWindow + .01);
        int encoreScore = game.Session.Score;
        typeof(FlightGame).GetMethod("Update", Private).Invoke(game, null);
        Check(game.Session.Results[encoreIndex] == Judgement.Hit && game.Session.Score==encoreScore+40, "Encore failed to rescue Space exactly once");
        var ui = UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        var icons = ui.GetComponentsInChildren<NoteControlIcon>(true);
        Check(icons.Length==6 && icons.Count(icon=>icon.Kind==4)==2, "Expected three controls on each side and two Space legends");
        Check(Enumerable.Range(0,4).All(type=>icons.Count(icon=>icon.Kind==type)==1), "Arrow/music legends are missing");
        Check(icons.All(icon=>icon.GetComponent<CanvasRenderer>()!=null), "Control icons need CanvasRenderers");
        Check(Math.Abs(world.transform.Find("Aircraft/TimingTarget").position.z-FlightWorld.JudgementZ)<.001f, "Timing circle is not on the judgement plane");
        game.ShowMenu();
        EditorApplication.isPaused = false;
        return checks+" note-control checks passed: Space in all lanes, wrong keys, duplicate taps, no steering, Auto-note, Encore, legends and target plane.";
    }

    public static string Stage(int kind=4)
    {
        int index = Prepare(2, 1);
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        var ui = UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        if (kind != 4) index = Array.FindIndex(game.CurrentChart.notes, note => note.type==kind && note.time>8);
        double time = game.CurrentChart.notes[index].time - .75;
        game.StartRun();
        for (int i = 0; i < game.CurrentChart.notes.Length; i++)
            if (game.CurrentChart.notes[i].time < time-.3) game.Session.Resolve(i, Judgement.Perfect, game.CurrentChart.notes[i].time);
        At(time);
        for (int i = 0; i < 60; i++)
        {
            world.SetSkillVisuals(game.Session, time);
            world.Render(1f/60, game.Session.SpeedAt(time), 1, false, .3f);
            ui.UpdateHud(game.Session, time, game.MusicSource.clip.length, 1f/60);
        }
        world.ShowNotes(game.CurrentChart, game.Session.Results, time);
        foreach (var group in ui.GetComponentsInChildren<CanvasGroup>(true))
            if (group.name != "SkillAnnouncement") group.alpha = 1;
        return "Staged note type " + kind + " for visual review; Editor paused.";
    }
}
