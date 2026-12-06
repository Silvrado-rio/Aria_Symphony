using System;
using System.Linq;
using System.Reflection;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

public static class VerifyFollowingTarget
{
    static int checks;
    static void Check(bool condition, string message) { checks++; if (!condition) throw new Exception(message); }

    public static string Run()
    {
        checks = 0;
        EditorApplication.isPaused = true;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        game.ShowMenu(); game.SelectCharacter(2); game.StartRun();
        world.SetSkillVisuals(game.Session, 0);
        var plane = world.transform.Find("Aircraft");
        var target = plane.Find("TimingTarget");
        foreach (bool boosted in new[] { false, true })
        for (int lane = 0; lane < 3; lane++)
        {
            for (int frame = 0; frame < 90; frame++) world.Render(1f/60, 25, lane, boosted, 0);
            Check(target.parent==plane && Math.Abs(target.position.x-plane.position.x)<.0001f &&
                Math.Abs(target.position.z-plane.position.z-FlightWorld.JudgementZ)<.0001f &&
                Math.Abs(target.position.y-FlightWorld.TimingHeight)<.0001f, "Circle is not attached ahead of the aircraft");
            Check(Math.Abs(Vector3.Dot(target.forward,Vector3.up))>.999f && target.GetComponentsInChildren<LineRenderer>().Length==1,
                "Timing cue must be one horizontal circle");
            var camera = world.FlightCamera;
            var center = camera.WorldToViewportPoint(target.position);
            Check(camera.transform.position.y>=12.4f && camera.transform.forward.y<-.4f && center.z>0 &&
                center.x>.08f && center.x<.92f && center.y>.15f && center.y<.8f, "Raised camera does not frame the circle");
            var nose = camera.WorldToViewportPoint(plane.TransformPoint(new Vector3(0,.17f,2)));
            var back = camera.WorldToViewportPoint(target.position-Vector3.forward*1.02f);
            Check(back.y>nose.y, "Aircraft nose obscures the back of the timing circle");
        }
        bool followedEveryFrame = true;
        for (int frame=0;frame<24;frame++)
        {
            world.Render(1f/60,25,0,false,0);
            followedEveryFrame &= Math.Abs(target.position.x-plane.position.x)<.0001f;
        }
        Check(followedEveryFrame,"Circle lags behind lateral movement");
        for (int frame=0;frame<90;frame++) world.Render(1f/60,25,1,false,0);
        for (int kind=0;kind<5;kind++)
        {
            int authoredLane = kind==2 ? 0 : kind==3 ? 2 : 1;
            var chart = new SongChart { duration=10, notes=new[] {new ChartNote {time=3,lane=authoredLane,type=kind}} };
            world.ShowNotes(chart,new[] {Judgement.Pending},3);
            var note = world.transform.Find("NoteView0");
            Check(Math.Abs(note.position.x-target.position.x)<.001f && Math.Abs(note.position.z-target.position.z)<.001f && Math.Abs(note.position.y-(kind==4?FlightWorld.TimingHeight:1.10f))<.001f,"Note type "+kind+" does not arrive at the circle center on its beat");
            if (kind==4)
            {
                var line=note.Find("DirectionArrow").GetComponent<LineRenderer>();
                var left=line.transform.TransformPoint(line.GetPosition(0));
                var right=line.transform.TransformPoint(line.GetPosition(1));
                Check(left.x<=-3.2f && right.x>=3.2f && Math.Abs(left.y-target.position.y)<.001f && Math.Abs(left.z-target.position.z)<.001f,
                    "Space does not cross the same circle plane in all lanes");
            }
        }
        Check(!world.GetComponentsInChildren<Transform>(true).Any(t=>t.name.StartsWith("LaneReceptor") || t.name=="JudgementLine" || t.name.StartsWith("HitWave")),
            "Static lane circles, white bar or competing hit rings remain");
        game.ShowMenu(); EditorApplication.isPaused=false;
        return checks+" following-target checks passed: attached flat circle, camera framing in all lanes/boost states, five note types and no static markers.";
    }

    public static string Stage(int lane=1, bool boosted=false, int kind=4, float lead=.25f)
    {
        EditorApplication.isPaused=true;
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var world=UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        var ui=UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        game.ShowMenu(); game.SelectDifficulty(0); game.SelectCharacter(boosted?0:2); game.StartRun();
        int start=boosted?game.CurrentChart.energyCapacity:0;
        int index=Array.FindIndex(game.CurrentChart.notes,start,n=>n.type==kind && n.time>8);
        double time=game.CurrentChart.notes[index].time-lead;
        for(int i=0;i<index;i++) game.Session.Resolve(i,Judgement.Perfect,game.CurrentChart.notes[i].time);
        while(game.Lane!=lane) game.Move(lane>game.Lane?1:-1);
        typeof(FlightGame).GetField("dspStart",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,AudioSettings.dspTime-time);
        for(int i=0;i<120;i++)
        {
            world.SetSkillVisuals(game.Session,time);
            world.Render(1f/60,game.Session.SpeedAt(time),lane,boosted,.2f);
            ui.UpdateHud(game.Session,time,game.MusicSource.clip.length,1f/60);
        }
        world.ShowNotes(game.CurrentChart,game.Session.Results,time);
        foreach(var group in ui.GetComponentsInChildren<CanvasGroup>(true)) if(group.name!="SkillAnnouncement") group.alpha=1;
        return "Staged flat timing circle: lane "+lane+", boost "+boosted+", note type "+kind+", lead "+lead+"s. Editor paused.";
    }
}
