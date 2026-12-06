using System;
using AriaSymphony;

public static class VerifyRhythmRules
{
    static int checks;
    static void Check(bool condition,string description) { checks++; if(!condition) throw new Exception(description); }
    static SongChart Chart(int count=100,int ramp=10,int capacity=20)
    {
        var notes=new ChartNote[count];
        for(int i=0;i<count;i++) notes[i]=new ChartNote{time=i+.5f,lane=i%3,type=i%2};
        return new SongChart{title="Rule test",difficulty="Test",duration=count+1,notes=notes,startSpeed=10,maxSpeed=20,notesToMaxSpeed=ramp,energyCapacity=capacity};
    }
    static RhythmSession Graded(int count,int misses,Judgement successful=Judgement.Perfect)
    {
        var session=new RhythmSession(Chart(count),SkillKind.RhythmAssist);
        for(int i=0;i<count;i++) session.Resolve(i,i<misses?Judgement.Miss:successful,i);
        return session;
    }
    public static string Run()
    {
        checks=0;
        Check(Graded(100,0).Rank=="EX","All Perfect must be EX");
        Check(Graded(100,0,Judgement.Hit).Rank=="SSS","All Hit must be SSS");
        Check(Graded(100,0,Judgement.Hit).Score==4000,"Hit score");
        Check(Graded(100,1).Rank=="A","One Miss is never SSS");
        Check(Graded(100,5).Rank=="A","5% boundary");
        Check(Graded(100,6).Rank=="B","Above 5% boundary");
        Check(Graded(100,10).Rank=="B","10% boundary");
        Check(Graded(100,11).Rank=="C","Above 10% boundary");
        Check(Graded(100,25).Rank=="C","25% boundary");
        Check(Graded(100,26).Rank=="D","Above 25% boundary");
        Check(Graded(300,1).Rank=="A","Fractional Miss must not round to SSS");
        var speed=new RhythmSession(Chart(100,4,20),SkillKind.RhythmAssist);
        for(int i=0;i<4;i++) speed.Resolve(i,Judgement.Hit,i);
        Check(speed.BaseSpeed==20,"Successful Hit builds speed equally");
        speed.Resolve(4,Judgement.Miss,4);
        Check(speed.Combo==0 && speed.BaseSpeed==20,"First Miss keeps speed and breaks combo");
        speed.Resolve(5,Judgement.Good,5); speed.Resolve(6,Judgement.Miss,6);
        Check(speed.BaseSpeed==20,"Successful note separates Miss streak");
        speed.Resolve(7,Judgement.Miss,7);
        Check(speed.BaseSpeed==10,"Second consecutive Miss resets speed");
        var auto=new RhythmSession(Chart(),SkillKind.AutoNote);
        for(int i=0;i<20;i++) auto.Resolve(i,Judgement.Hit,i);
        Check(auto.BoostActive(19) && auto.BaseSpeed==20,"First boost starts after maximum base speed");
        Check(Math.Abs(auto.BoostEndsAt-29)<.001,"Auto duration is 10 seconds");
        auto.Resolve(20,Judgement.Miss,20);
        Check(auto.Results[20]==Judgement.Perfect && auto.Energy==0,"Auto Perfect with no recursive energy charge");
        Check(!auto.Resolve(20,Judgement.Hit,20),"Duplicate inputs never score twice");
        Check(auto.Score==900,"Exact score after duplicate input");
        auto.Resolve(21,Judgement.Hit,30);
        Check(auto.Results[21]==Judgement.Hit && auto.Energy==1 && auto.BaseSpeed==20,"Return to manual preserves base speed");
        var judgment=new RhythmSession(Chart(),SkillKind.JudgmentUp);
        for(int i=0;i<20;i++) judgment.Resolve(i,Judgement.Perfect,i);
        judgment.Resolve(20,Judgement.Hit,20); judgment.Resolve(21,Judgement.Good,21); judgment.Resolve(22,Judgement.Miss,22);
        Check(judgment.Results[20]==Judgement.Good,"Judgment Up upgrades exactly once");
        Check(judgment.Results[21]==Judgement.Perfect,"Judgment Up Good to Perfect");
        Check(judgment.Results[22]==Judgement.Miss,"Judgment Up preserves Miss");
        Check(Math.Abs(judgment.BoostEndsAt-39)<.001,"Judgment Up lasts 20 seconds");
        var encore=new RhythmSession(Chart(),SkillKind.Encore);
        encore.Resolve(0,Judgement.Miss,20); encore.Resolve(1,Judgement.Miss,25); encore.Resolve(2,Judgement.Miss,30);
        Check(encore.Results[0]==Judgement.Hit && encore.Results[1]==Judgement.Miss && encore.Results[2]==Judgement.Hit,"Encore recharges in 10 gameplay seconds");
        Check(encore.Misses==1 && encore.Hits==2 && encore.ConsecutiveMisses==0,"Encore updates final statistics and streak");
        var assist=new RhythmSession(Chart(),SkillKind.RhythmAssist);
        Check(assist.JudgeTiming(.24)==Judgement.Hit,"Assist widens Hit");
        Check(auto.JudgeTiming(.24)==Judgement.Miss,"Standard timing remains narrower");
        Check(assist.JudgeTiming(.06)==Judgement.Good && auto.JudgeTiming(.06)==Judgement.Good,"Assist never widens Perfect");
        var intact=Graded(100,0,Judgement.Good);
        Check(intact.Score==7000 && intact.Resolved==100,"Final counts and Good score");
        var left=new ChartNote{time=1,lane=0,type=2};
        var right=new ChartNote{time=2,lane=2,type=3};
        Check(left.IsDirection && left.Direction==-1 && left.DisplayLane==1,"Left arrow shows on source lane and targets left");
        Check(right.IsDirection && right.Direction==1 && right.DisplayLane==1,"Right arrow shows on source lane and targets right");
        var directionChart=Chart(); directionChart.notes[0].type=2; directionChart.notes[0].lane=0;
        var directionSession=new RhythmSession(directionChart,SkillKind.RhythmAssist);
        directionSession.Resolve(0,Judgement.Perfect,.5);
        Check(directionSession.Score==100 && directionSession.Combo==1 && directionSession.SpeedProgress==1,"Direction note contributes to score, combo, and speed");
        bool invalidRejected=false;
        try { var invalid=Chart(); invalid.notes[0].type=2; invalid.notes[0].lane=2; invalid.Validate(); }
        catch(ArgumentException) { invalidRejected=true; }
        Check(invalidRejected,"Impossible arrow destination is rejected");
        var spaceChart=Chart(); spaceChart.notes[0].type=4; spaceChart.notes[0].lane=0;
        spaceChart.Validate();
        Check(spaceChart.notes[0].IsSpace && !spaceChart.notes[0].IsDirection && spaceChart.notes[0].DisplayLane==1,"Space is a centered full-width note, not a direction");
        var space=new RhythmSession(spaceChart,SkillKind.RhythmAssist);
        space.Resolve(0,Judgement.Perfect,.5);
        Check(space.Score==100 && space.Combo==1 && space.SpeedProgress==1,"Space grades once with ordinary score, combo and speed");
        Check(!space.Resolve(0,Judgement.Perfect,.5) && space.Score==100,"Space cannot score twice");
        var autoChart=Chart(); autoChart.notes[20].type=4;
        var autoSpace=new RhythmSession(autoChart,SkillKind.AutoNote);
        for(int i=0;i<20;i++) autoSpace.Resolve(i,Judgement.Perfect,i);
        autoSpace.Resolve(20,Judgement.Miss,20);
        Check(autoSpace.Results[20]==Judgement.Perfect && autoSpace.Energy==0,"Auto-note covers Space without charging energy recursively");
        var judgmentSpace=new RhythmSession(autoChart,SkillKind.JudgmentUp);
        for(int i=0;i<20;i++) judgmentSpace.Resolve(i,Judgement.Perfect,i);
        judgmentSpace.Resolve(20,Judgement.Good,20);
        Check(judgmentSpace.Results[20]==Judgement.Perfect,"Judgment Up covers Space");
        var encoreSpace=new RhythmSession(spaceChart,SkillKind.Encore);
        encoreSpace.Resolve(0,Judgement.Miss,1);
        Check(encoreSpace.Results[0]==Judgement.Hit && encoreSpace.Score==40 && encoreSpace.EncoreReadyAt==11,"Encore rescues one full-width Space note");
        invalidRejected=false;
        try { var invalid=Chart(); invalid.notes[0].type=5; invalid.Validate(); }
        catch(ArgumentException) { invalidRejected=true; }
        Check(invalidRejected,"Unknown note types above Space are rejected");
        return checks+" deterministic gameplay checks passed";
    }
}
