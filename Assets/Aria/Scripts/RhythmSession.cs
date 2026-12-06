using System;

namespace AriaSymphony
{
    public enum SkillKind { AutoNote, JudgmentUp, RhythmAssist, Encore }
    public enum Judgement { Pending, Miss, Hit, Good, Perfect }
    public enum FlightState { Menu, Playing, Paused, Results }

    [Serializable]
    public sealed class ChartNote
    {
        public float time;
        public int lane;
        public int type;
        public float duration;
        public bool IsHold => IsSpace && duration > 0;
        public float EndTime => time + duration;
        // 0 = J, 1 = K, 2 = A/left, 3 = D/right, 4 = Space (all lanes).
        public bool IsDirection => type == 2 || type == 3;
        public bool IsSpace => type == 4;
        public int Direction => type == 2 ? -1 : type == 3 ? 1 : 0;
        public int DisplayLane => IsSpace ? 1 : IsDirection ? lane - Direction : lane;
    }

    [Serializable]
    public sealed class SongChart
    {
        public string title;
        public string artist;
        public string difficulty;
        public string provenance;
        public float bpm;
        public float offset;
        public float duration;
        public float startSpeed = 15;
        public float maxSpeed = 27;
        public float boostMultiplier = 1.32f;
        public int notesToMaxSpeed = 12;
        public int energyCapacity = 24;
        public ChartNote[] notes;

        public void Validate()
        {
            if (notes == null || notes.Length == 0 || energyCapacity < notesToMaxSpeed || notesToMaxSpeed < 1 || startSpeed <= 0 || maxSpeed < startSpeed)
                throw new ArgumentException("Chart atau profil kecepatan tidak valid.");
            float previous = -1;
            foreach (var note in notes)
            {
                if (note.time < previous || note.time < 0 || note.time >= duration || note.lane < 0 || note.lane > 2 || note.type < 0 || note.type > 4 || note.DisplayLane < 0 || note.DisplayLane > 2 || float.IsNaN(note.time) || float.IsInfinity(note.time) || float.IsNaN(note.duration) || float.IsInfinity(note.duration) || note.duration < 0 || (note.duration > 0 && (!note.IsSpace || note.EndTime >= duration)))
                    throw new ArgumentException("Urutan, posisi, jenis, atau waktu not tidak valid.");
                previous = note.time;
            }
        }
    }

    // Deterministic rules. Audio time is supplied by the playback owner, including pause.
    public sealed class RhythmSession
    {
        public SongChart Chart { get; }
        public SkillKind Skill { get; }
        public Judgement[] Results { get; }
        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public int Misses { get; private set; }
        public int Hits { get; private set; }
        public int Goods { get; private set; }
        public int Perfects { get; private set; }
        public int Resolved => Misses + Hits + Goods + Perfects;
        public int HoldingIndex { get; private set; } = -1;
        public bool HoldAutomatic { get; private set; }
        Judgement holdGrade;
        public int Energy { get; private set; }
        public int SpeedProgress { get; private set; }
        public int ConsecutiveMisses { get; private set; }
        public double BoostStartedAt { get; private set; } = -100;
        public double BoostEndsAt { get; private set; } = -100;
        public double EncoreReadyAt { get; private set; }
        public bool IsActiveSkill => Skill == SkillKind.AutoNote || Skill == SkillKind.JudgmentUp;
        public float BaseSpeed => Chart.startSpeed + (Chart.maxSpeed - Chart.startSpeed) * Math.Min(1f, (float)SpeedProgress / Chart.notesToMaxSpeed);
        public double MissPercent => Misses * 100.0 / Results.Length;
        public float PerfectWindow => .055f;
        public float GoodWindow => Skill == SkillKind.RhythmAssist ? .155f : .115f;
        public float HitWindow => Skill == SkillKind.RhythmAssist ? .270f : .180f;
        public float BoostDuration => Skill == SkillKind.AutoNote ? 10 : 20;

        public RhythmSession(SongChart chart, SkillKind skill)
        {
            chart.Validate();
            Chart = chart;
            Skill = skill;
            Results = new Judgement[chart.notes.Length];
        }

        public bool BoostActive(double time) => IsActiveSkill && time >= BoostStartedAt && time < BoostEndsAt;
        public bool AutoActive(double time) => Skill == SkillKind.AutoNote && BoostActive(time);
        public float SpeedAt(double time) => BaseSpeed * (AutoActive(time) ? Chart.boostMultiplier : 1);
        public double SkillRemaining(double time) => Math.Max(0, BoostEndsAt - time);

        public Judgement JudgeTiming(double error)
        {
            double distance = Math.Abs(error);
            return distance <= PerfectWindow ? Judgement.Perfect : distance <= GoodWindow ? Judgement.Good : distance <= HitWindow ? Judgement.Hit : Judgement.Miss;
        }

        public bool BeginHold(int index, double time, bool automatic = false)
        {
            if (HoldingIndex >= 0 || index < 0 || index >= Results.Length || Results[index] != Judgement.Pending || !Chart.notes[index].IsHold) return false;
            var grade = automatic ? Judgement.Perfect : JudgeTiming(time - Chart.notes[index].time);
            if (grade == Judgement.Miss) return false;
            HoldingIndex = index;
            HoldAutomatic = automatic;
            holdGrade = grade;
            return true;
        }

        // One hold is one scored note. A pause never advances this supplied song clock.
        public bool PollHold(double time, bool held, out int index, out Judgement grade)
        {
            index = HoldingIndex;
            grade = Judgement.Pending;
            if (index < 0) return false;
            double end = Chart.notes[index].EndTime;
            if (time < end && (held || HoldAutomatic)) return false;
            grade = time >= end - .10 ? holdGrade : Judgement.Miss;
            HoldingIndex = -1;
            HoldAutomatic = false;
            return true;
        }

        public bool Resolve(int index, Judgement raw, double time)
        {
            if (index < 0 || index >= Results.Length || Results[index] != Judgement.Pending || raw == Judgement.Pending)
                return false;
            bool active = BoostActive(time);
            Judgement result = raw;
            if (Skill == SkillKind.AutoNote && active)
                result = Judgement.Perfect;
            else if (raw == Judgement.Miss && Skill == SkillKind.Encore && time >= EncoreReadyAt)
            {
                result = Judgement.Hit;
                EncoreReadyAt = time + 10;
            }
            else if (Skill == SkillKind.JudgmentUp && active)
            {
                if (raw == Judgement.Hit) result = Judgement.Good;
                else if (raw == Judgement.Good) result = Judgement.Perfect;
            }

            Results[index] = result;
            if (result == Judgement.Miss)
            {
                Misses++;
                Combo = 0;
                ConsecutiveMisses++;
                if (ConsecutiveMisses >= 2) SpeedProgress = 0;
                return true;
            }

            ConsecutiveMisses = 0;
            Combo++;
            MaxCombo = Math.Max(MaxCombo, Combo);
            SpeedProgress = Math.Min(Chart.notesToMaxSpeed, SpeedProgress + 1);
            if (result == Judgement.Hit) { Hits++; Score += 40; }
            else if (result == Judgement.Good) { Goods++; Score += 70; }
            else { Perfects++; Score += 100; }

            if (IsActiveSkill && !active)
            {
                Energy++;
                if (Energy >= Chart.energyCapacity)
                {
                    Energy = 0;
                    BoostStartedAt = time;
                    BoostEndsAt = time + BoostDuration;
                }
            }
            return true;
        }

        public string Rank
        {
            get
            {
                // Integer boundaries prevent display rounding from changing a grade.
                if (Perfects == Results.Length) return "EX";
                if (Misses == 0) return "SSS";
                long missed = (long)Misses * 100;
                if (missed <= (long)Results.Length * 5) return "A";
                if (missed <= (long)Results.Length * 10) return "B";
                if (missed <= (long)Results.Length * 25) return "C";
                return "D";
            }
        }
    }
}
