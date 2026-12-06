using System;
using System.Reflection;
using System.Threading.Tasks;
using AriaSymphony;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class VerifyHoldKeyboard
{
    public static async Task<string> Run()
    {
        EditorApplication.isPaused=false;
        var previous=Keyboard.current;
        var keyboard=InputSystem.AddDevice<Keyboard>("HoldVerificationKeyboard");
        var oldBehavior=InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        int checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
        ChartNote StartHold()
        {
            game.ShowMenu();game.SelectCharacter(2);game.SelectDifficulty(0);game.StartRun();
            int index=Array.FindIndex(game.CurrentChart.notes,n=>n.IsHold);var note=game.CurrentChart.notes[index];
            for(int i=0;i<index;i++)game.Session.Resolve(i,Judgement.Perfect,game.CurrentChart.notes[i].time);
            typeof(FlightGame).GetField("dspStart",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,AudioSettings.dspTime-note.time);
            keyboard.MakeCurrent();InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Space));
            return note;
        }
        try
        {
            var note=StartHold();int index=Array.IndexOf(game.CurrentChart.notes,note);
            await Task.Delay(180);
            Check(game.Session.HoldingIndex==index,"Space down did not start hold in the player loop");
            Check(game.Session.Results[index]==Judgement.Pending,"Sustained key state resolved before tail");
            await Task.Delay(1100);
            Check(game.Session.Results[index]==Judgement.Perfect,"Keyboard hold did not complete");
            int score=game.Session.Score;InputSystem.QueueStateEvent(keyboard,new KeyboardState());await Task.Delay(70);
            Check(game.Session.Score==score,"Keyboard key-up duplicated scoring");
            note=StartHold();index=Array.IndexOf(game.CurrentChart.notes,note);await Task.Delay(180);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());await Task.Delay(80);
            Check(game.Session.Results[index]==Judgement.Miss,"Keyboard early release did not miss");
            return checks+" Input System keyboard-state checks passed through real player frames (virtual device, not native physical play).";
        }
        finally
        {
            InputSystem.settings.editorInputBehaviorInPlayMode=oldBehavior;
            InputSystem.RemoveDevice(keyboard);if(previous!=null)previous.MakeCurrent();game.ShowMenu();EditorApplication.isPaused=false;
        }
    }
    public static async Task<string> Rotation()
    {
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();game.ShowMenu();EditorApplication.isPaused=false;
        var ui=UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        var field=typeof(FlightUI).GetField("spinningRecords",BindingFlags.NonPublic|BindingFlags.Instance);
        var records=(System.Collections.Generic.List<RectTransform>)field.GetValue(ui);
        float before=records[0].localEulerAngles.z;
        await Task.Delay(450);
        float angle=Mathf.Abs(Mathf.DeltaAngle(before,records[0].localEulerAngles.z));
        if(angle<.1f||angle>20)throw new Exception("Visible record did not rotate smoothly");
        return "Dashboard record rotated "+angle.ToString("0.00")+" degrees in 450 ms.";
    }
}
