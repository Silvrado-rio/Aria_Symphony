using System;
using System.Reflection;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

public static class VerifyLocalRecords
{
    public static string Run()
    {
        EditorApplication.isPaused=true;
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        game.ShowMenu();game.SelectDifficulty(0);
        string key=game.RecordKey;bool had=PlayerPrefs.HasKey(key+".Score");
        int score=PlayerPrefs.GetInt(key+".Score");float accuracy=PlayerPrefs.GetFloat(key+".Accuracy");string rank=PlayerPrefs.GetString(key+".Rank");
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var field=typeof(FlightGame).GetField("<Session>k__BackingField",flags);var old=field.GetValue(game);
        try
        {
            PlayerPrefs.DeleteKey(key+".Score");PlayerPrefs.DeleteKey(key+".Accuracy");PlayerPrefs.DeleteKey(key+".Rank");
            var allHit=new RhythmSession(game.CurrentChart,SkillKind.RhythmAssist);
            for(int i=0;i<allHit.Results.Length;i++)allHit.Resolve(i,Judgement.Hit,game.CurrentChart.notes[i].time);
            field.SetValue(game,allHit);typeof(FlightGame).GetMethod("SaveRecord",flags).Invoke(game,null);
            if(PlayerPrefs.GetString(key+".Rank")!="SSS")throw new Exception("Zero-Miss SSS not saved");
            var oneMiss=new RhythmSession(game.CurrentChart,SkillKind.RhythmAssist);
            for(int i=0;i<oneMiss.Results.Length;i++)oneMiss.Resolve(i,i==0?Judgement.Miss:Judgement.Perfect,game.CurrentChart.notes[i].time);
            field.SetValue(game,oneMiss);typeof(FlightGame).GetMethod("SaveRecord",flags).Invoke(game,null);
            if(PlayerPrefs.GetString(key+".Rank")!="SSS"||PlayerPrefs.GetInt(key+".Score")!=oneMiss.Score)throw new Exception("Best rank must be independent of best score");
            if(Math.Abs(PlayerPrefs.GetFloat(key+".Accuracy")-99.16667f)>.01f)throw new Exception("Weighted accuracy saved incorrectly");
            return "3 local-record checks passed: SSS, independent best rank/score, weighted accuracy. Previous player records restored.";
        }
        finally
        {
            if(had){PlayerPrefs.SetInt(key+".Score",score);PlayerPrefs.SetFloat(key+".Accuracy",accuracy);PlayerPrefs.SetString(key+".Rank",rank);}
            else{PlayerPrefs.DeleteKey(key+".Score");PlayerPrefs.DeleteKey(key+".Accuracy");PlayerPrefs.DeleteKey(key+".Rank");}
            PlayerPrefs.Save();field.SetValue(game,old);game.ShowMenu();EditorApplication.isPaused=false;
        }
    }
}
