using System;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

// Drives the intro normally, then deliberately leaves the first arrow untouched.
public static class VerifyAutoArrow
{
    static FlightGame game;
    static int next;
    static double deadline;
    public static string Begin()
    {
        game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        game.ShowMenu(); game.SelectDifficulty(0); game.SelectCharacter(0); game.StartRun();
        next=0; deadline=EditorApplication.timeSinceStartup+40;
        EditorApplication.update+=Tick;
        return "Auto-arrow check running through the 20-second center intro.";
    }
    static void Tick()
    {
        if(game==null || !EditorApplication.isPlaying) { EditorApplication.update-=Tick; return; }
        if(EditorApplication.timeSinceStartup>deadline)
        {
            EditorApplication.update-=Tick;
            throw new Exception("Auto-arrow check timed out");
        }
        var notes=game.CurrentChart.notes;
        int arrow=Array.FindIndex(notes,n=>n.IsDirection);
        if(game.SongTime>notes[arrow].time+.1)
        {
            EditorApplication.update-=Tick;
            bool passed=game.Session.Results[arrow]==Judgement.Perfect && game.Lane==1 && game.Session.AutoActive(notes[arrow].time);
            System.IO.File.WriteAllText("Temp/Verification/auto-arrow.txt",passed ? "PASS: untouched arrow graded Perfect during Auto-note; plane stayed center; boost active." : "FAIL: automatic arrow changed lane or was not Perfect.");
            game.ShowMenu();
            if(!passed) throw new Exception("Auto-arrow check failed");
            return;
        }
        while(next<arrow && game.Session.Results[next]!=Judgement.Pending) next++;
        if(next<arrow && game.SongTime>=notes[next].time) game.PressNote(notes[next].type);
    }
}
