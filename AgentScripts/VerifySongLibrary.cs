using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AriaSymphony;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class VerifySongLibrary
{
    static int checks;
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static FlightGame Game=>UnityEngine.Object.FindAnyObjectByType<FlightGame>();
    static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
    static void At(double time)=>typeof(FlightGame).GetField("dspStart",Private).SetValue(Game,AudioSettings.dspTime-time);
    static void Tick(double time){At(time);typeof(FlightGame).GetMethod("Update",Private).Invoke(Game,null);}
    public static string Run()
    {
        checks=0;EditorApplication.isPaused=true;
        var g=Game;var ui=UnityEngine.Object.FindAnyObjectByType<FlightUI>();var world=UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        g.ShowMenu();Check(g.SongCount==3,"Expected three songs");
        string oldKey="Aria.PhraseChart2.Normal";
        var keys=new System.Collections.Generic.HashSet<string>();
        string[] titles={"With Glory I Shall Fall","Dancing Through Fantasies","Till Dawn"};
        for(int song=0;song<3;song++)
        {
            g.ShowMenu();
            string buttonName=song==0?"SelectSong":"SelectSong"+song;
            ui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name==buttonName).onClick.Invoke();
            Check(g.SelectedSong==song,"Dashboard disc opens wrong song");
            g.SelectDifficulty(0);
            Check(g.CurrentSong.Title==titles[song]&&g.MusicSource.clip==g.CurrentSong.Audio,"Wrong audio or title selected");
            Check(g.CurrentSong.Cover!=null,"Missing cover");
            Check(keys.Add(g.RecordKey),"Records collide between songs");
            if(song==0)Check(g.RecordKey==oldKey,"Existing first-song records changed key");
            var clip=g.CurrentSong.Audio;var audio=new float[4096*clip.channels];
            Check(clip.GetData(audio,clip.samples/3)&&audio.Any(x=>Math.Abs(x)>.001f),"Decoded audio has no signal");
            for(int difficulty=0;difficulty<2;difficulty++)for(int skill=0;skill<4;skill++)
            {
                g.ShowMenu();g.SelectDifficulty(difficulty);g.SelectCharacter(skill);g.StartRun();
                Check(Math.Abs(g.CurrentChart.duration-clip.length)<.15&&g.MusicSource.clip==clip,"Chart/audio duration mismatch");
                int selected=g.SelectedSong;g.SelectSong((song+1)%3);
                Check(g.SelectedSong==selected,"Song changed while playing");
                var events=g.CurrentChart.notes.SelectMany((n,i)=>n.IsHold?new[]{(time:n.time,index:i,tail:false),(time:n.EndTime,index:i,tail:true)}:new[]{(time:n.time,index:i,tail:false)}).OrderBy(e=>e.time);
                foreach(var e in events)
                {
                    var n=g.CurrentChart.notes[e.index];
                    if(e.tail){Tick(e.time+.002);g.SetSpaceHeld(false);continue;}
                    if(!n.IsDirection&&!n.IsSpace)
                    {
                        while(g.Lane!=n.lane)g.Move(n.lane>g.Lane?1:-1);
                        for(int frame=0;frame<30;frame++)world.Render(1f/60,20,n.lane,false,0);
                    }
                    At(n.time+.001);
                    if(n.IsDirection)g.Move(n.Direction);
                    else if(n.IsHold)g.SetSpaceHeld(true);
                    else g.PressNote(n.type);
                    Tick(n.time+.002);
                }
                Check(g.Session.Resolved==g.CurrentChart.notes.Length&&g.Session.Perfects==g.Session.Resolved&&g.Session.Score==g.Session.Resolved*100,"Chart driver failed: "+song+"/"+difficulty+"/"+skill);
            }
            g.ShowMenu();ui.ShowMenuPage("Song");
            Check(ui.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Any(t=>t.gameObject.activeInHierarchy&&t.text==titles[song]),"Details did not refresh song title");
            Check(ui.GetComponentsInChildren<OrbitalGraphic>(true).Any(o=>o.gameObject.activeInHierarchy&&o.artwork==g.CurrentSong.Cover),"Details did not refresh disc cover");
            g.StartRun();g.TogglePause();
            Check(ui.GetComponentsInChildren<RawImage>(true).Any(i=>i.gameObject.activeInHierarchy&&i.texture==g.CurrentSong.Cover),"Pause uses wrong song art");
        }
        // Every successful grade shares the requested small yellow reward; Miss remains distinct.
        var sparks=world.GetComponentsInChildren<ParticleSystem>(true).Single(p=>p.name=="HitSparks");
        foreach(var grade in new[]{Judgement.Hit,Judgement.Good,Judgement.Perfect})
        {
            world.ClearFeedback();world.Impact(1,grade);
            var particles=new ParticleSystem.Particle[64];int count=sparks.GetParticles(particles);
            Check(count==12,"Success did not emit one bounded reward burst");
            Color tint=particles[0].startColor;
            Check(tint.r>.9f&&tint.g>.6f&&tint.b<.4f,"Success spark is not yellow");
            Check(particles[0].startSize3D.y/particles[0].startSize3D.x>=4&&particles[0].startLifetime<.4f,"Reward is not thin and brief");
        }
        world.ClearFeedback();world.Impact(1,Judgement.Miss);
        var miss=new ParticleSystem.Particle[32];sparks.GetParticles(miss);Color missTint=miss[0].startColor;
        Check(missTint.b>.4f,"Miss incorrectly uses yellow reward");
        foreach(double offset in new[]{.21,.10,0})
        {
            g.ShowMenu();g.SelectSong(0);g.SelectDifficulty(0);g.SelectCharacter(2);g.StartRun();
            int index=Array.FindIndex(g.CurrentChart.notes,n=>n.type==0);
            for(int i=0;i<index;i++)g.Session.Resolve(i,Judgement.Perfect,g.CurrentChart.notes[i].time);
            world.ClearFeedback();
            for(int f=0;f<30;f++)world.Render(1f/60,14,1,false,0);
            At(g.CurrentChart.notes[index].time+offset);g.PressNote(0);
            Check(g.Session.Results[index]==g.Session.JudgeTiming(offset),"Ordinary input returned wrong grade");
            Check(sparks.particleCount==12,"Successful input did not trigger yellow reward once");
            int score=g.Session.Score;g.PressNote(0);
            Check(g.Session.Score==score&&sparks.particleCount==12,"Duplicate input created another reward");
        }
        world.ClearFeedback();g.ShowMenu();g.SelectSong(0);g.SelectDifficulty(0);EditorApplication.isPaused=false;
        return checks+" song-library/reward checks passed; all six charts with four skills resolved all Perfect through ordinary input methods.";
    }
    public static async Task<string> Audio()
    {
        EditorApplication.isPaused=false;
        for(int song=1;song<3;song++)
        {
            var g=Game;g.ShowMenu();g.SelectSong(song);g.SelectDifficulty(0);g.StartRun();
            await Task.Delay(1200);
            if(!g.MusicSource.isPlaying||g.MusicSource.time<.1||g.MusicSource.pitch!=1)throw new Exception("New song playback failed");
            g.TogglePause();float paused=g.MusicSource.time;
            await Task.Delay(220);
            if(Math.Abs(g.MusicSource.time-paused)>.03)throw new Exception("Song did not pause");
            g.TogglePause();await Task.Delay(220);
            if(g.MusicSource.time<=paused+.05)throw new Exception("Song did not resume");
        }
        Game.ShowMenu();Game.SelectSong(0);
        return "Both new AudioSources played at pitch 1, paused and resumed through live player frames.";
    }
    public static string Stage(int song=0,string page="Dashboard",bool spark=false)
    {
        EditorApplication.isPaused=true;
        var g=Game;var ui=UnityEngine.Object.FindAnyObjectByType<FlightUI>();var world=UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        g.ShowMenu();g.SelectSong(song);g.SelectDifficulty(0);g.SelectCharacter(2);
        if(page=="Gameplay"||page=="Pause")
        {
            g.StartRun();int index=Array.FindIndex(g.CurrentChart.notes,n=>n.type==0&&n.time>8);
            double time=g.CurrentChart.notes[index].time;
            for(int i=0;i<index;i++)g.Session.Resolve(i,Judgement.Perfect,g.CurrentChart.notes[i].time);
            int lane=g.CurrentChart.notes[index].lane;
            while(g.Lane!=lane)g.Move(lane>g.Lane?1:-1);
            world.SetSkillVisuals(g.Session,time);
            for(int i=0;i<90;i++)world.Render(1f/60,g.Session.SpeedAt(time),lane,false,0);
            At(time);world.ShowNotes(g.CurrentChart,g.Session.Results,time);
            ui.UpdateHud(g.Session,time,g.CurrentSong.Audio.length,1f/60);
            if(spark){g.PressNote(0);world.Render(.13f,g.Session.SpeedAt(time),lane,false,0);world.ShowNotes(g.CurrentChart,g.Session.Results,time);}
            if(page=="Pause")g.TogglePause();
        }
        else ui.ShowMenuPage(page);
        foreach(var group in ui.GetComponentsInChildren<CanvasGroup>(true))if(group.name!="SkillAnnouncement")group.alpha=1;
        Canvas.ForceUpdateCanvases();return "Staged song "+song+" / "+page+" / spark "+spark+". Visual evidence only.";
    }
}
