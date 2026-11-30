using System;
using System.Threading.Tasks;
using AriaSymphony;
using UnityEngine;

public static class VerifyRuntimeSkills
{
    public static async Task<string> Run()
    {
        var game=UnityEngine.Object.FindAnyObjectByType<FlightGame>();
        game.ShowMenu(); game.SelectDifficulty(0); game.SelectCharacter(2); game.StartRun();
        double first=game.CurrentChart.notes[0].time;
        await Until(()=>game.SongTime>=first+.22);
        game.PressNote(game.CurrentChart.notes[0].type);
        if(game.Session.Results[0]!=Judgement.Hit) throw new Exception("Rhythm Assist late Hit failed");
        game.Move(1);
        if(game.Lane!=2) throw new Exception("Free movement failed");
        game.ShowMenu(); game.SelectCharacter(3); game.StartRun();
        await Until(()=>game.Session.Resolved>=2);
        if(game.Session.Results[0]!=Judgement.Hit || game.Session.Results[1]!=Judgement.Miss)
            throw new Exception("Encore did not rescue first note and preserve next cooldown Miss");
        if(game.Session.EncoreReadyAt<=game.SongTime) throw new Exception("Encore cooldown not active");
        game.ShowMenu();
        return "PASS: manual late Hit with Rhythm Assist; free lane movement; live Encore rescue/cooldown; menu transition.";
    }
    static async Task Until(Func<bool> condition)
    {
        double deadline=Time.realtimeSinceStartupAsDouble+12;
        while(!condition())
        {
            if(Time.realtimeSinceStartupAsDouble>deadline) throw new TimeoutException("Runtime verification did not advance");
            await Task.Delay(8);
        }
    }
}
