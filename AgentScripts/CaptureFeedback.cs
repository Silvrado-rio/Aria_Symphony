using UnityEditor;
using UnityEngine;
using AriaSymphony;

public static class CaptureFeedback
{
    static FlightGame game;
    static int score;
    public static string Arm()
    {
        game=Object.FindAnyObjectByType<FlightGame>();
        score=game.Session.Score;
        EditorApplication.update+=Tick;
        return "Capture armed for the next successful note.";
    }
    static void Tick()
    {
        if(game==null || game.State!=FlightState.Playing) { EditorApplication.update-=Tick; return; }
        if(game.Session.Score==score) return;
        ScreenCapture.CaptureScreenshot("Temp/UIReview/feedback-final.png");
        EditorApplication.update-=Tick;
    }
}
