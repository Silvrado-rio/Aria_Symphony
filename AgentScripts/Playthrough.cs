using System;
using System.IO;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

// Editor-only verification driver, outside Assets and excluded from the player.
public static class Playthrough
{
    static FlightGame game;
    static int next;
    static bool sawBoost;
    static bool sawReturnToManual;
    static double observedBoostEnd;
    static double startedAt;
    static int manualArrows;
    static bool capturedArrow;
    static string recordKey, savedRank;
    static bool hadRecord;
    static int savedScore;
    static float savedAccuracy;

    public static string Begin(int character=0,int difficulty=0)
    {
        game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        if(game==null || !EditorApplication.isPlaying) throw new Exception("Enter Play Mode first.");
        Directory.CreateDirectory("Temp/UIReview");
        game.ShowMenu();
        game.SelectCharacter(character);
        game.SelectDifficulty(difficulty);
        recordKey=game.RecordKey;
        hadRecord=PlayerPrefs.HasKey(recordKey+".Score");savedScore=PlayerPrefs.GetInt(recordKey+".Score");
        savedAccuracy=PlayerPrefs.GetFloat(recordKey+".Accuracy");savedRank=PlayerPrefs.GetString(recordKey+".Rank");
        game.StartRun();
        EditorApplication.update-=Tick;
        next=0; sawBoost=false; sawReturnToManual=false; observedBoostEnd=0;
        startedAt=EditorApplication.timeSinceStartup;
        manualArrows=0; capturedArrow=false;
        EditorApplication.update+=Tick;
        return "Verification flight started through normal movement and note-input methods.";
    }

    static void Tick()
    {
        if(game==null || !EditorApplication.isPlaying) { EditorApplication.update-=Tick; return; }
        if(game.State==FlightState.Results)
        {
            var session=game.Session;
            var report=new Report{skill=session.Skill.ToString(),difficulty=game.CurrentChart.difficulty,
                notes=session.Results.Length,resolved=session.Resolved,score=session.Score,perfect=session.Perfects,
                good=session.Goods,hit=session.Hits,miss=session.Misses,rank=session.Rank,
                sawBoost=sawBoost,sawReturnToManual=sawReturnToManual,
                manualArrows=manualArrows,maxCombo=session.MaxCombo,
                wallSeconds=EditorApplication.timeSinceStartup-startedAt};
            Directory.CreateDirectory("Temp/Verification");
            File.WriteAllText("Builds/MenuHoldReview/playthrough-"+game.CurrentChart.difficulty+".json",JsonUtility.ToJson(report,true));
            if(hadRecord){PlayerPrefs.SetInt(recordKey+".Score",savedScore);PlayerPrefs.SetFloat(recordKey+".Accuracy",savedAccuracy);PlayerPrefs.SetString(recordKey+".Rank",savedRank);}
            else{PlayerPrefs.DeleteKey(recordKey+".Score");PlayerPrefs.DeleteKey(recordKey+".Accuracy");PlayerPrefs.DeleteKey(recordKey+".Rank");}
            PlayerPrefs.Save();
            EditorApplication.update-=Tick;
            return;
        }
        if(game.State!=FlightState.Playing || game.SongTime<0) return;
        double time=game.SongTime;
        var notes=game.CurrentChart.notes;
        if(game.Session.BoostActive(time)) { sawBoost=true; observedBoostEnd=game.Session.BoostEndsAt; }
        if(sawBoost && time>=observedBoostEnd) sawReturnToManual=true;
        if(game.SpaceHeld && (game.Session.HoldingIndex<0 || time>=notes[game.Session.HoldingIndex].EndTime))game.SetSpaceHeld(false);
        while(next<notes.Length && (game.Session.Results[next]!=Judgement.Pending || game.Session.HoldingIndex==next)) next++;
        if(next>=notes.Length) return;
        var note=notes[next];
        if(note.IsDirection && !capturedArrow && note.time-time<.9 && note.time-time>.2)
        {
            ScreenCapture.CaptureScreenshot("Builds/MenuHoldReview/arrow-gameplay.png");
            capturedArrow=true;
        }
        if(!note.IsDirection && !note.IsSpace && note.time-time<.32)
        {
            for(int step=0;step<2 && game.Lane!=note.lane;step++) game.Move(note.lane>game.Lane?1:-1);
        }
        if(time>=note.time)
        {
            if(note.IsDirection)
            {
                int score=game.Session.Score;
                game.PressNote(0); game.PressNote(1);
                if(game.Session.Score!=score) throw new Exception("J/K consumed an arrow note");
                game.Move(note.Direction);
                if(game.Session.Results[next]!=Judgement.Pending)
                {
                    if(game.Lane!=note.lane) throw new Exception("Arrow reached wrong destination");
                    manualArrows++;
                }
            }
            else if(note.IsHold)game.SetSpaceHeld(true);
            else game.PressNote(note.type);
        }
    }

    [Serializable]
    sealed class Report
    {
        public string skill,difficulty,rank;
        public int notes,resolved,score,perfect,good,hit,miss,manualArrows,maxCombo;
        public bool sawBoost,sawReturnToManual;
        public double wallSeconds;
    }
}
