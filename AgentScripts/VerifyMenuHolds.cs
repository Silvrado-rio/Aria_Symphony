using System;
using System.Linq;
using System.Reflection;
using AriaSymphony;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class VerifyMenuHolds
{
    static int checks;
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static void Check(bool pass,string message){checks++;if(!pass)throw new Exception(message);}
    static SongChart Chart()=>new SongChart {duration=12,notes=new[]{new ChartNote{time=2,type=4,lane=1,duration=2},new ChartNote{time=6,type=0,lane=1}},energyCapacity=20,notesToMaxSpeed=10};
    public static string Rules()
    {
        checks=0;
        var s=new RhythmSession(Chart(),SkillKind.RhythmAssist);
        Check(!s.BeginHold(0,1),"Far-early press must not start a hold");
        Check(s.BeginHold(0,2),"Timed hold head failed");
        Check(s.Score==0&&s.Results[0]==Judgement.Pending,"Hold must not score at its head");
        Check(!s.BeginHold(0,2.01),"Duplicate hold head accepted");
        Check(!s.PollHold(3,true,out _,out _),"Hold completed before tail");
        Check(!s.PollHold(3,true,out _,out _),"Frozen clock advanced hold");
        Check(s.PollHold(4,true,out int i,out Judgement grade)&&i==0&&grade==Judgement.Perfect,"Hold tail failed");
        s.Resolve(i,grade,4);Check(s.Score==100&&s.Combo==1&&s.Resolved==1,"Hold counted as more than one note");
        Check(!s.PollHold(4.1,false,out _,out _)&&!s.Resolve(0,Judgement.Perfect,4.1),"Hold scored twice");
        s=new RhythmSession(Chart(),SkillKind.RhythmAssist);s.BeginHold(0,2.10);
        Check(s.PollHold(2.5,false,out i,out grade)&&grade==Judgement.Miss,"Early release must miss");s.Resolve(i,grade,2.5);
        Check(s.Misses==1&&s.Score==0,"Early release counted incorrectly");
        s=new RhythmSession(Chart(),SkillKind.Encore);s.BeginHold(0,2);s.PollHold(2.5,false,out i,out grade);s.Resolve(i,grade,2.5);
        Check(s.Hits==1&&s.Score==40&&s.EncoreReadyAt==12.5,"Encore must rescue a failed hold once");
        s=new RhythmSession(Chart(),SkillKind.AutoNote);s.BeginHold(0,2,true);
        Check(!s.PollHold(3,false,out _,out _),"Automatic hold requires a physical key");
        Check(s.PollHold(4,false,out i,out grade)&&grade==Judgement.Perfect,"Automatic hold lost at tail");
        s=new RhythmSession(Chart(),SkillKind.RhythmAssist);s.BeginHold(0,2.1);s.PollHold(4,true,out i,out grade);
        Check(grade==Judgement.Good,"Hold head judgement was not retained");
        var invalid=Chart();invalid.notes[0].duration=20;
        bool rejected=false;try{invalid.Validate();}catch(ArgumentException){rejected=true;}
        Check(rejected,"Hold beyond song accepted");
        invalid=Chart();invalid.notes[0].type=0;rejected=false;try{invalid.Validate();}catch(ArgumentException){rejected=true;}
        Check(rejected,"Non-Space hold accepted");
        return checks+" hold rule checks passed.";
    }
    static void At(FlightGame game,double time)=>typeof(FlightGame).GetField("dspStart",Private).SetValue(game,AudioSettings.dspTime-time);
    static void Tick(FlightGame game,double time){At(game,time);typeof(FlightGame).GetMethod("Update",Private).Invoke(game,null);}
    public static string Runtime()
    {
        checks=0;EditorApplication.isPaused=true;
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var ui=UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        var world=UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        game.ShowMenu();
        Check(ui.MenuPage=="Dashboard","Initial page must be dashboard");
        var select=ui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name=="SelectSong");
        Canvas.ForceUpdateCanvases();
        var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        var rect=select.GetComponent<RectTransform>();
        pointer.position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
        var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        ui.GetComponent<GraphicRaycaster>().Raycast(pointer,hits);
        Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<UnityEngine.UI.Button>()==select,"Record is not reachable by pointer raycast");
        UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
        Check(ui.MenuPage=="Song","Song record does not open details");
        ui.ShowMenuPage("Pilots");
        var pilots=ui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Where(b=>b.name.StartsWith("PilotCard")).ToArray();
        Check(pilots.Length==4,"Pilot card count is wrong");pilots[2].onClick.Invoke();
        Check(game.SelectedCharacter==2,"Pilot selection failed");
        var confirm=ui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name=="ButtonKONFIRMASI    >");
        confirm.onClick.Invoke();Check(ui.MenuPage=="Song","Pilot confirmation does not return to song");
        Check(ui.GetComponentsInChildren<OrbitalGraphic>(true).Any(g=>g.artwork!=null&&g.artwork.name=="SongCover"),"Supplied song art is missing");
        var icons=ui.GetComponentsInChildren<NoteControlIcon>(true);
        Check(icons.Length==6&&icons.All(g=>g.rectTransform.rect.width>=100),"HUD controls were not enlarged");
        var left=icons.Where(g=>g.transform.parent.name=="ControlsKIRI").Select(g=>g.Kind).ToArray();
        Check(left.SequenceEqual(new[]{2,0,4}),"Left hints must be A/J/Space");
        Check(icons.Where(g=>g.transform.parent.name=="ControlsKANAN").Select(g=>g.Kind).SequenceEqual(new[]{3,1,4}),"Right hints must be D/K/Space");
        Check(NoteGlyph.OutlinePoint(0,24).y < -NoteGlyph.OutlinePoint(0,0).y,"Green pick must point downward");
        Check(NoteGlyph.OutlinePoint(1,24).y > Math.Abs(NoteGlyph.OutlinePoint(1,0).y),"Blue pick must point upward");
        for(int lane=0;lane<3;lane++)
        {
            game.ShowMenu();game.SelectCharacter(2);game.SelectDifficulty(0);game.StartRun();
            int index=Array.FindIndex(game.CurrentChart.notes,n=>n.IsHold);
            var note=game.CurrentChart.notes[index];
            for(int n=0;n<index;n++)game.Session.Resolve(n,Judgement.Perfect,game.CurrentChart.notes[n].time);
            while(game.Lane!=lane)game.Move(lane>game.Lane?1:-1);
            for(int f=0;f<60;f++)world.Render(1f/60,14,lane,false,0);
            At(game,note.time);game.SetSpaceHeld(true);
            Check(game.Session.HoldingIndex==index&&game.Session.Results[index]==Judgement.Pending,"Hold head failed in lane "+lane);
            game.PressNote(4);Check(game.Session.HoldingIndex==index,"Repeated press changed hold");
            Tick(game,note.time+.4);Check(game.Session.Results[index]==Judgement.Pending,"Hold resolved before tail");
            int before=game.Session.Score;
            Tick(game,note.EndTime+.002);
            Check(game.Session.Results[index]==Judgement.Perfect&&game.Session.Score==before+100&&game.Lane==lane,"Hold completion/score/lane incorrect");
            game.SetSpaceHeld(false);Tick(game,note.EndTime+.01);Check(game.Session.Score==before+100,"Release double-scored hold");
        }
        game.ShowMenu();game.SelectCharacter(2);game.StartRun();
        int hold=Array.FindIndex(game.CurrentChart.notes,n=>n.IsHold);var h=game.CurrentChart.notes[hold];
        for(int n=0;n<hold;n++)game.Session.Resolve(n,Judgement.Perfect,game.CurrentChart.notes[n].time);
        At(game,h.time);game.SetSpaceHeld(true);Tick(game,h.time+.2);game.SetSpaceHeld(false);Tick(game,h.time+.21);
        Check(game.Session.Results[hold]==Judgement.Miss,"Runtime early release did not miss");
        game.StartRun();At(game,h.time);game.SetSpaceHeld(true);game.TogglePause();
        double frozen=game.SongTime;Check(game.State==FlightState.Paused&&game.Session.HoldingIndex==hold,"Pause lost hold");
        Check(ui.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="PartnerDetails"&&t.gameObject.activeInHierarchy),"Pause partner panel not visible");
        Check(game.SongTime==frozen,"Pause song clock changed");game.TogglePause();
        Check(game.Session.HoldingIndex==hold,"Resume discarded hold");
        // A synthetic all-note driver checks both authored charts and all skills without wall-clock waiting.
        for(int difficulty=0;difficulty<2;difficulty++)for(int skill=0;skill<4;skill++)
        {
            game.ShowMenu();game.SelectDifficulty(difficulty);game.SelectCharacter(skill);game.StartRun();
            var events=game.CurrentChart.notes.SelectMany((note,index)=>note.IsHold
                ? new[]{(time:note.time,index:index,tail:false),(time:note.EndTime,index:index,tail:true)}
                : new[]{(time:note.time,index:index,tail:false)}).OrderBy(e=>e.time);
            foreach(var entry in events)
            {
                var note=game.CurrentChart.notes[entry.index];
                if(entry.tail){Tick(game,entry.time+.003);game.SetSpaceHeld(false);continue;}
                if(!note.IsDirection&&!note.IsSpace)
                {
                    while(game.Lane!=note.lane)game.Move(note.lane>game.Lane?1:-1);
                    for(int f=0;f<30;f++)world.Render(1f/60,20,note.lane,false,0);
                }
                At(game,note.time+.002);
                if(note.IsDirection)game.Move(note.Direction);
                else if(note.IsHold)game.SetSpaceHeld(true);
                else game.PressNote(note.type);
                Tick(game,note.time+.003);
            }
            Check(game.Session.Resolved==game.CurrentChart.notes.Length&&game.Session.Misses==0&&game.Session.Score==game.CurrentChart.notes.Length*100,"Chart/skill driver left unresolved notes: "+difficulty+"/"+skill);
        }
        game.ShowMenu();EditorApplication.isPaused=false;
        return checks+" menu/hold runtime checks passed, including all lanes, early release, pause and both charts with all four skills.";
    }
    public static string Stage(string page="Dashboard",bool hold=false)
    {
        EditorApplication.isPaused=true;
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();var ui=UnityEngine.Object.FindAnyObjectByType<FlightUI>();var world=UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        game.ShowMenu();game.SelectCharacter(2);game.SelectDifficulty(0);
        if(page=="Gameplay"||page=="Pause")
        {
            game.StartRun();int index=Array.FindIndex(game.CurrentChart.notes,n=>hold?n.IsHold:n.type==0&&n.time>20);
            double time=game.CurrentChart.notes[index].time-.55;
            for(int i=0;i<index;i++)game.Session.Resolve(i,Judgement.Perfect,game.CurrentChart.notes[i].time);
            int lane=game.CurrentChart.notes[index].DisplayLane;
            while(game.Lane!=lane)game.Move(lane>game.Lane?1:-1);
            world.SetSkillVisuals(game.Session,time);
            for(int i=0;i<90;i++)world.Render(1f/60,game.Session.SpeedAt(time),lane,false,.2f);
            At(game,time);world.ShowNotes(game.CurrentChart,game.Session.Results,time);ui.UpdateHud(game.Session,time,game.MusicSource.clip.length,1f/60);
            if(page=="Pause")game.TogglePause();
        }
        else ui.ShowMenuPage(page);
        foreach(var group in ui.GetComponentsInChildren<CanvasGroup>(true))if(group.name!="SkillAnnouncement")group.alpha=1;
        Canvas.ForceUpdateCanvases();return "Staged "+page+"; visual evidence only.";
    }
}
