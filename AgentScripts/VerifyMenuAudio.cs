using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AriaSymphony;
using UnityEditor;
using UnityEngine;

public static class VerifyMenuAudio
{
    static int checks;
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool ok, string message) { checks++; if (!ok) throw new Exception(message); }
    static float Peak(AudioSource source)
    {
        var samples = new float[1024]; source.GetOutputData(samples, 0);
        return samples.Max(x => Math.Abs(x));
    }
    public static async Task<string> Run()
    {
        checks = 0;
        EditorApplication.isPaused = false;
        var game = UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        var ui = UnityEngine.Object.FindAnyObjectByType<FlightUI>();
        var music = game.MusicSource;
        var fx = (AudioSource)typeof(FlightGame).GetField("effects", Private).GetValue(game);
        float originalMusic = game.MusicVolume, originalEffects = game.EffectsVolume;
        try
        {
            game.SetMusicVolume(.65f); game.SetEffectsVolume(.5f);
            game.ShowMenu(); await Task.Delay(2200);
            Check(music.clip.name == "MenuMagicSpace" && music.loop && music.isPlaying, "Collection is silent or uses a gameplay track");
            Check(music.time > .2f && Peak(music) > .0001f, "Menu audio did not advance/output samples");
            Check(Math.Abs(music.volume - .65f * .55f) < .01f, "Menu gain ignores Music setting");
            for (int i = 0; i < game.SongCount; i++)
            {
                string name = i == 0 ? "SelectSong" : "SelectSong" + i;
                ui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b => b.name == name).onClick.Invoke();
                await Task.Delay(520);
                Check(ui.MenuPage == "Song" && music.clip == game.CurrentSong.Audio && music.isPlaying && !music.loop, "Disc does not start selected preview");
                Check(music.time > 35.1f && music.time < 37 && Peak(music) > .0001f, "Preview has no advancing signal");
                float before = music.time;
                game.SelectDifficulty(1); ui.ShowMenuPage("Pilots"); game.SelectCharacter(2); ui.ShowMenuPage("Song");
                await Task.Delay(150);
                Check(music.time > before, "Difficulty or pilot navigation restarts preview");
                music.time = 59.98f; await Task.Delay(150);
                Check(music.time >= 35 && music.time < 36, "Preview did not wrap its 25-second segment");
                game.StartRun();
                Check(game.SongTime < 0 && music.time < .1 && !music.loop && music.clip == game.CurrentSong.Audio, "Preview seek leaked into gameplay");
                Check(Math.Abs(music.volume - game.MusicVolume) < .001f && music.pitch == 1, "Gameplay gain/pitch changed");
                await Task.Delay(1050);
                Check(music.isPlaying && music.time > .1 && Math.Abs(music.time - game.SongTime) < .12, "Scheduled gameplay audio lost chart alignment");
                game.TogglePause(); float paused = music.time;
                await Task.Delay(150);
                Check(!music.isPlaying && Math.Abs(music.time - paused) < .03, "Pause did not freeze audio");
                game.TogglePause(); await Task.Delay(170);
                Check(music.isPlaying && music.time > paused + .05, "Resume did not continue gameplay audio");
                game.ShowMenu(); await Task.Delay(450);
                Check(music.clip.name == "MenuMagicSpace" && music.isPlaying && music.loop, "Leaving gameplay did not restore instrumental");
            }
            game.SetMusicVolume(0); await Task.Delay(80);
            Check(music.volume == 0, "Music mute failed");
            game.SelectSong(1); ui.ShowMenuPage("Song"); await Task.Delay(100);
            Check(music.volume == 0, "Preview bypassed mute");
            Check(game.GetComponents<AudioSource>().Length == 2, "Audio sources accumulated during navigation");
            var hit = Resources.Load<AudioClip>("Audio/NoteHit");
            Check(hit != null && hit.length > .11 && hit.length < .13 && hit.channels == 1, "Hit clip is missing or too long");
            // Resolve each grade through the shared scoring/feedback entry point, then sample the live FX output.
            foreach (var grade in new[] { Judgement.Hit, Judgement.Good, Judgement.Perfect, Judgement.Miss })
            {
                game.ShowMenu(); game.SelectCharacter(2); game.StartRun(); fx.Stop();
                int index = Array.FindIndex(game.CurrentChart.notes, n => !n.IsHold);
                typeof(FlightGame).GetMethod("Resolve", Private).Invoke(game, new object[] { index, grade, (double)game.CurrentChart.notes[index].time });
                float peak = 0;
                for (int n = 0; n < 8; n++) { await Task.Delay(10); peak = Math.Max(peak, Peak(fx)); }
                Check(grade == Judgement.Miss ? peak < .0001f : peak > .0001f, "Successful-hit output/Miss isolation failed: " + grade);
                fx.Stop();
                int score = game.Session.Score;
                typeof(FlightGame).GetMethod("Resolve", Private).Invoke(game, new object[] { index, grade, (double)game.CurrentChart.notes[index].time });
                await Task.Delay(30);
                Check(game.Session.Score == score && Peak(fx) < .0001f, "Duplicate note repeated sound or score");
            }
            return checks + " live audio checks passed: menu/three previews, segment loop, scheduling, pause/resume, mute, successful grades and duplicate isolation.";
        }
        finally
        {
            game.SetMusicVolume(originalMusic); game.SetEffectsVolume(originalEffects);
            game.ShowMenu(); game.SelectSong(0); game.SelectDifficulty(0); ui.ShowMenuPage("Dashboard");
        }
    }
}
