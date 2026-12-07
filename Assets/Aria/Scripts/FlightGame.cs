using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AriaSymphony
{
    public sealed class FlightGame : MonoBehaviour
    {
        [SerializeField] AudioClip song;
        [SerializeField] TextAsset normalChart;
        [SerializeField] TextAsset hardChart;
        [SerializeField] FlightWorld world;
        [SerializeField] FlightUI ui;
        FlightSong[] songs;
        public int SelectedSong { get; private set; }
        public int SongCount => songs.Length;
        public FlightSong CurrentSong => songs[SelectedSong];
        public FlightSong SongAt(int index) => songs[index];
        AudioSource music;
        AudioSource effects;
        AudioClip tapSound;
        AudioClip menuMusic;
        AudioClip clickSound;
        AudioClip finishSound;
        bool previewing;
        float menuFade;
        float previewStart;
        const float PreviewDuration = 25;
        double dspStart;
        double pausedDsp;
        double stoppedTime;
        int lane = 1;
        bool spaceHeld;
        public bool SpaceHeld => spaceHeld;
        public FlightState State { get; private set; } = FlightState.Menu;
        public RhythmSession Session { get; private set; }
        public int SelectedCharacter { get; private set; }
        public int SelectedDifficulty { get; private set; }
        public SongChart CurrentChart => CurrentSong.Charts[SelectedDifficulty];
        public double SongTime => State == FlightState.Playing ? AudioSettings.dspTime - dspStart : stoppedTime;
        public float MusicVolume { get; private set; }
        public float EffectsVolume { get; private set; }
        public int Lane => lane;
        public AudioSource MusicSource => music;

        void Awake()
        {
            if (song == null || normalChart == null || hardChart == null || world == null || ui == null)
                throw new InvalidOperationException("Scene Aria Symphony belum lengkap. Jalankan scene builder.");
            songs = new[] {
                new FlightSong("WithGlory",song,Resources.Load<Texture2D>("Art/SongCover"),normalChart,hardChart),
                LoadSong("DancingThroughFantasies"), LoadSong("TillDawn")
            };
            MusicVolume = PlayerPrefs.GetFloat("Aria.MusicVolume", .65f);
            EffectsVolume = PlayerPrefs.GetFloat("Aria.EffectsVolume", .24f);
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.spatialBlend = 0;
            music.clip = song;
            music.volume = MusicVolume;
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            effects.spatialBlend = 0;
            effects.volume = EffectsVolume;
            tapSound = Resources.Load<AudioClip>("Audio/NoteHit");
            menuMusic = Resources.Load<AudioClip>("Audio/MenuMagicSpace");
            if (tapSound == null || menuMusic == null)
                throw new InvalidOperationException("Audio hit dan musik menu belum tersedia.");
            clickSound = Tone("FlightDeckClick", .035f, 480, 660);
            finishSound = Tone("FlightComplete", .48f, 523, 1046);
            world.Initialize();
            ui.Bind(this);
            ui.Show(State);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame && (State == FlightState.Playing || State == FlightState.Paused)) TogglePause();
            if (State == FlightState.Paused) return;
            float delta = Mathf.Min(Time.unscaledDeltaTime, .1f);
            if (State != FlightState.Playing)
            {
                if (State == FlightState.Menu) UpdateMenuMusic(delta);
                world.SetSkillVisuals(null, 0);
                world.Render(delta, 10, 1, false, 0);
                return;
            }
            double time = SongTime;
            if (keyboard != null)
            {
                if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) Move(-1);
                if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) Move(1);
                if (keyboard.jKey.wasPressedThisFrame) PressNote(0);
                if (keyboard.kKey.wasPressedThisFrame) PressNote(1);
                if (keyboard.spaceKey.wasPressedThisFrame) SetSpaceHeld(true);
                if (keyboard.spaceKey.wasReleasedThisFrame) SetSpaceHeld(false);
            }
            if (Session.PollHold(time, spaceHeld, out int heldIndex, out Judgement holdResult)) Resolve(heldIndex, holdResult, time);
            var notes = Session.Chart.notes;
            for (int i = 0; i < notes.Length; i++)
            {
                if (Session.Results[i] != Judgement.Pending || Session.HoldingIndex == i) continue;
                if (notes[i].time > time) break;
                if (Session.AutoActive(notes[i].time))
                {
                    if (notes[i].IsHold) Session.BeginHold(i, notes[i].time, true);
                    else Resolve(i, Judgement.Perfect, notes[i].time);
                }
                else if (time > notes[i].time + Session.HitWindow) Resolve(i, Judgement.Miss, time);
            }
            float pulse = Mathf.Pow(Mathf.Max(0, Mathf.Cos((float)(time - CurrentChart.offset) * CurrentChart.bpm / 60 * Mathf.PI * 2)), 12);
            world.SetSkillVisuals(Session, time);
            world.Render(delta, Session.SpeedAt(time), lane, Session.AutoActive(time), pulse);
            world.ShowNotes(CurrentChart, Session.Results, time, Session.HoldingIndex);
            ui.UpdateHold(Session, time);
            ui.UpdateHud(Session, time, CurrentSong.Audio.length, delta);
            if (time >= CurrentSong.Audio.length + .1) CompleteRun();
        }

        static FlightSong LoadSong(string id) => new FlightSong(id,Resources.Load<AudioClip>("Audio/"+id),Resources.Load<Texture2D>("Art/"+id),Resources.Load<TextAsset>("Charts/"+id+"/Normal"),Resources.Load<TextAsset>("Charts/"+id+"/Hard"));

        public void SelectSong(int index)
        {
            if(State!=FlightState.Menu || index<0 || index>=songs.Length)return;
            SelectedSong=index;
            PlayMenuMusic(true);
            effects.PlayOneShot(clickSound);
            ui.Select(SelectedCharacter,SelectedDifficulty);
        }

        public void SelectCharacter(int index)
        {
            if (State != FlightState.Menu || index < 0 || index > 3) return;
            SelectedCharacter = index;
            effects.PlayOneShot(clickSound);
            ui.Select(SelectedCharacter,SelectedDifficulty);
        }

        public void SelectDifficulty(int index)
        {
            if (State != FlightState.Menu || index < 0 || index > 1) return;
            SelectedDifficulty = index;
            effects.PlayOneShot(clickSound);
            ui.Select(SelectedCharacter,SelectedDifficulty);
        }

        public void StartRun()
        {
            music.Stop();
            music.loop = false;
            music.volume = MusicVolume;
            effects.Stop();
            Session = new RhythmSession(CurrentChart,(SkillKind)SelectedCharacter);
            world.ResetFlight();
            lane = 1;
            spaceHeld = false;
            stoppedTime = 0;
            dspStart = AudioSettings.dspTime + .75;
            music.clip = CurrentSong.Audio;
            music.pitch = 1;
            music.timeSamples = 0;
            music.PlayScheduled(dspStart);
            State = FlightState.Playing;
            ui.Select(SelectedCharacter,SelectedDifficulty);
            ui.Show(State);
        }

        public void Move(int direction)
        {
            if (State != FlightState.Playing) return;
            ui.ControlPressed(direction < 0 ? 2 : 3);
            double now = SongTime;
            int candidate = -1;
            double nearest = Session.HitWindow + .001;
            bool automatic = Session.AutoActive(now);
            for (int i = 0; i < CurrentChart.notes.Length; i++)
            {
                var note = CurrentChart.notes[i];
                if (note.time > now + Session.HitWindow) break;
                if (!note.IsDirection || note.Direction != direction) continue;
                if (Session.Results[i] != Judgement.Pending && !automatic) continue;
                double error = Math.Abs(note.time - now);
                if (error <= nearest) { candidate = i; nearest = error; }
            }
            if (candidate >= 0)
            {
                lane = CurrentChart.notes[candidate].lane;
                if (!automatic) Resolve(candidate,Session.JudgeTiming(nearest),now);
                else effects.PlayOneShot(clickSound,.35f);
            }
            else lane = Mathf.Clamp(lane + direction,0,2);
        }

        public void SetSpaceHeld(bool held)
        {
            if (State != FlightState.Playing) return;
            bool pressed = held && !spaceHeld;
            spaceHeld = held;
            if (pressed) PressNote(4);
        }

        public void PressNote(int type)
        {
            if (State != FlightState.Playing || SongTime < 0 || (type != 0 && type != 1 && type != 4)) return;
            ui.ControlPressed(type);
            double now = SongTime;
            if (Session.AutoActive(now))
            {
                effects.PlayOneShot(clickSound,.35f);
                return;
            }
            int candidate = -1;
            double nearest = Session.HitWindow + .001;
            for (int i = 0; i < CurrentChart.notes.Length; i++)
            {
                var note=CurrentChart.notes[i];
                if (note.time > now + Session.HitWindow) break;
                if (Session.Results[i] != Judgement.Pending || note.type != type) continue;
                if (!note.IsSpace && Math.Abs(world.LanePosition - note.lane) > .62f) continue;
                double error = Math.Abs(note.time-now);
                if (error <= nearest) { candidate=i; nearest=error; }
            }
            if (candidate >= 0)
            {
                if (CurrentChart.notes[candidate].IsHold) Session.BeginHold(candidate, now);
                else Resolve(candidate,Session.JudgeTiming(nearest),now);
            }
        }

        void Resolve(int index,Judgement raw,double time)
        {
            if (!Session.Resolve(index,raw,time)) return;
            var result=Session.Results[index];
            bool rescued = raw == Judgement.Miss && result == Judgement.Hit && Session.Skill == SkillKind.Encore;
            ui.Feedback(result, rescued);
            var note = CurrentChart.notes[index];
            if (note.IsSpace) world.ImpactSpace(result, rescued);
            else world.Impact(note.DisplayLane, result, rescued);
            if (result != Judgement.Miss) effects.PlayOneShot(tapSound,.8f);
        }

        public void TogglePause()
        {
            if (State == FlightState.Playing)
            {
                stoppedTime=SongTime;
                pausedDsp=AudioSettings.dspTime;
                music.Pause();
                effects.Stop();
                State=FlightState.Paused;
            }
            else if (State == FlightState.Paused)
            {
                dspStart += AudioSettings.dspTime-pausedDsp;
                // A pause during the pre-roll needs a new scheduled start.
                if (stoppedTime < 0) music.PlayScheduled(dspStart);
                else music.UnPause();
                State=FlightState.Playing;
            }
            else return;
            if (State == FlightState.Playing && Keyboard.current != null) spaceHeld = Keyboard.current.spaceKey.isPressed;
            ui.Show(State);
        }

        public void ShowMenu()
        {
            music.Stop();
            effects.Stop();
            spaceHeld=false;
            State=FlightState.Menu;
            stoppedTime=0;
            world.HideNotes();
            world.ClearFeedback();
            ui.Show(State);
            ui.Select(SelectedCharacter,SelectedDifficulty);
        }

        void CompleteRun()
        {
            double now=SongTime;
            for(int i=0;i<Session.Results.Length;i++)
                if(Session.Results[i]==Judgement.Pending) Session.Resolve(i,Judgement.Miss,now);
            stoppedTime=now;
            music.Stop();
            world.HideNotes();
            State=FlightState.Results;
            SaveRecord();
            ui.ShowResults(Session);
            effects.PlayOneShot(finishSound,.7f);
        }

        public string RecordKey => "Aria.PhraseChart2." + (SelectedSong==0 ? "" : CurrentSong.Id+".") + CurrentChart.difficulty;
        void SaveRecord()
        {
            string key = RecordKey;
            PlayerPrefs.SetInt(key + ".Score", Math.Max(PlayerPrefs.GetInt(key + ".Score", 0), Session.Score));
            string[] ranks = { "D", "C", "B", "A", "SSS", "EX" };
            if (Array.IndexOf(ranks, Session.Rank) > Array.IndexOf(ranks, PlayerPrefs.GetString(key + ".Rank", "")))
                PlayerPrefs.SetString(key + ".Rank", Session.Rank);
            float accuracy = (float)Session.Score / (Session.Results.Length * 100) * 100;
            PlayerPrefs.SetFloat(key + ".Accuracy", Math.Max(PlayerPrefs.GetFloat(key + ".Accuracy", 0), accuracy));
            PlayerPrefs.Save();
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume=Mathf.Clamp01(value);
            music.volume=MusicVolume * (State == FlightState.Menu ? .55f * menuFade : 1);
            PlayerPrefs.SetFloat("Aria.MusicVolume",MusicVolume);
        }

        public void SetEffectsVolume(float value)
        {
            EffectsVolume=Mathf.Clamp01(value);
            effects.volume=EffectsVolume;
            PlayerPrefs.SetFloat("Aria.EffectsVolume",EffectsVolume);
        }

        public void PlayMenuMusic(bool preview)
        {
            if (State != FlightState.Menu) return;
            var clip = preview ? CurrentSong.Audio : menuMusic;
            if (music.clip == clip && music.isPlaying) return;
            music.Stop();
            previewing = preview;
            previewStart = Mathf.Min(35, clip.length * .2f);
            music.clip = clip;
            music.loop = !preview;
            music.pitch = 1;
            music.time = preview ? previewStart : 0;
            menuFade = 0;
            music.volume = 0;
            music.Play();
        }

        void UpdateMenuMusic(float delta)
        {
            float target = 1;
            if (previewing)
            {
                float remaining = previewStart + PreviewDuration - music.time;
                target = Mathf.Clamp01(remaining / .4f);
                if (remaining <= 0)
                {
                    music.time = previewStart;
                    menuFade = 0;
                    target = 1;
                }
            }
            menuFade = Mathf.MoveTowards(menuFade, target, delta / .4f);
            music.volume = MusicVolume * .55f * menuFade;
        }

        static AudioClip Tone(string name,float seconds,float low,float high)
        {
            const int rate=44100;
            var data=new float[(int)(rate*seconds)];
            float phase=0;
            for(int i=0;i<data.Length;i++)
            {
                float t=(float)i/rate;
                phase += Mathf.Lerp(low,high,t/seconds)*2*Mathf.PI/rate;
                float envelope=Mathf.Min(1,t/.005f)*Mathf.Min(1,(seconds-t)/.005f)*Mathf.Exp(-t/seconds*4);
                data[i]=Mathf.Sin(phase)*envelope*.32f;
            }
            var clip=AudioClip.Create(name,data.Length,1,rate,false);
            clip.SetData(data,0);
            return clip;
        }

        void OnDestroy()
        {
            if(clickSound!=null) Destroy(clickSound);
            if(finishSound!=null) Destroy(finishSound);
        }
    }
}
