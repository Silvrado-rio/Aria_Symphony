using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AriaSymphony
{
    public sealed partial class FlightUI : MonoBehaviour
    {
        [SerializeField] GameObject menu;
        [SerializeField] GameObject hud;
        [SerializeField] GameObject pause;
        [SerializeField] GameObject results;
        [SerializeField] UnityEngine.UI.Button[] characters;
        [SerializeField] UnityEngine.UI.Button[] difficulties;
        [SerializeField] UnityEngine.UI.Button start;
        [SerializeField] UnityEngine.UI.Button pauseButton;
        [SerializeField] UnityEngine.UI.Button resume;
        [SerializeField] UnityEngine.UI.Button restart;
        [SerializeField] UnityEngine.UI.Button leavePause;
        [SerializeField] UnityEngine.UI.Button retry;
        [SerializeField] UnityEngine.UI.Button leaveResults;
        [SerializeField] Slider musicVolume;
        [SerializeField] Slider effectsVolume;
        [SerializeField] TextMeshProUGUI score;
        [SerializeField] TextMeshProUGUI combo;
        [SerializeField] TextMeshProUGUI judgement;
        [SerializeField] TextMeshProUGUI skillName;
        [SerializeField] TextMeshProUGUI skillStatus;
        [SerializeField] TextMeshProUGUI speed;
        [SerializeField] TextMeshProUGUI songLabel;
        [SerializeField] TextMeshProUGUI rank;
        [SerializeField] TextMeshProUGUI resultScore;
        [SerializeField] TextMeshProUGUI resultSubtitle;
        [SerializeField] TextMeshProUGUI[] resultCounts;
        [SerializeField] TextMeshProUGUI resultMiss;
        [SerializeField] TextMeshProUGUI resultCombo;
        [SerializeField] TextMeshProUGUI readyLabel;
        [SerializeField] UnityEngine.UI.Image energyFill;
        [SerializeField] UnityEngine.UI.Image progressFill;
        [SerializeField] TextMeshProUGUI[] selectedBadges;
        [SerializeField] Texture2D[] portraits;
        [SerializeField] UnityEngine.UI.RawImage pilotImage;
        [SerializeField] TMP_FontAsset font;
        float judgementLife;
        FlightGame owner;
        FlightScreenEffects screenEffects;
        CanvasGroup[] screenGroups;
        CanvasGroup toast;
        TextMeshProUGUI toastTitle;
        TextMeshProUGUI toastDetail;
        UnityEngine.UI.Image toastAccent;
        UnityEngine.UI.RawImage toastPortrait;
        TextMeshProUGUI songClock;
        TextMeshProUGUI milestone;
        float toastLife;
        float milestoneLife;
        float comboPop;
        float reveal = 1;
        float resultReveal = 2;
        int lastCombo;
        int finalScore;
        bool skillWasActive;
        bool encoreWasReady;
        readonly System.Collections.Generic.List<NoteControlIcon> controlIcons = new System.Collections.Generic.List<NoteControlIcon>();

        public static readonly string[] SkillNames = { "AUTO-NOTE", "JUDGMENT UP", "RHYTHM ASSIST", "ENCORE" };
        public static readonly string[] PilotNames = { "ARIA", "KAEL", "LYRA", "NOVA" };
        public static readonly string[] Descriptions = {
            "Semua jalur otomatis Perfect selama 10 detik. Pesawat tetap kamu kendalikan.",
            "Selama 20 detik, Hit naik ke Good dan Good naik ke Perfect. Tetap bermain manual.",
            "Toleransi Hit dan Good lebih lebar sepanjang lagu. Rentang Perfect tetap.",
            "Selamatkan satu not terlewat menjadi Hit. Siap lagi setelah 10 detik."
        };

        public void Bind(FlightGame game)
        {
            owner = game;
            BuildReferenceMenus();
            BuildPresentation();
            for (int i = 0; i < characters.Length; i++) { int index = i; characters[i].onClick.AddListener(() => game.SelectCharacter(index)); }
            for (int i = 0; i < difficulties.Length; i++) { int index = i; difficulties[i].onClick.AddListener(() => game.SelectDifficulty(index)); }
            start.onClick.AddListener(game.StartRun);
            pauseButton.onClick.AddListener(game.TogglePause);
            resume.onClick.AddListener(game.TogglePause);
            restart.onClick.AddListener(game.StartRun);
            retry.onClick.AddListener(game.StartRun);
            leavePause.onClick.AddListener(game.ShowMenu);
            leaveResults.onClick.AddListener(game.ShowMenu);
            musicVolume.SetValueWithoutNotify(game.MusicVolume);
            effectsVolume.SetValueWithoutNotify(game.EffectsVolume);
            musicVolume.onValueChanged.AddListener(game.SetMusicVolume);
            effectsVolume.onValueChanged.AddListener(game.SetEffectsVolume);
            Select(game.SelectedCharacter, game.SelectedDifficulty);
        }

        public void Select(int character, int difficulty)
        {
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i].GetComponent<UnityEngine.UI.Image>().color = i == character ? AriaPalette.Raised : AriaPalette.Panel;
                selectedBadges[i].gameObject.SetActive(i==character);
                characters[i].GetComponent<UnityEngine.UI.Outline>().enabled=i==character;
            }
            for (int i = 0; i < difficulties.Length; i++) difficulties[i].GetComponent<UnityEngine.UI.Image>().color = i == difficulty ? AriaPalette.Violet : AriaPalette.Raised;
            RefreshSongDetails();
            pilotImage.texture = portraits[character];
            skillName.text = SkillNames[character];
            energyFill.transform.parent.gameObject.SetActive(character != (int)SkillKind.RhythmAssist);
        }

        public void Show(FlightState state)
        {
            menu.SetActive(state == FlightState.Menu);
            hud.SetActive(state == FlightState.Playing || state == FlightState.Paused);
            pause.SetActive(state == FlightState.Paused);
            results.SetActive(state == FlightState.Results);
            readyLabel.gameObject.SetActive(false);
            if(state == FlightState.Paused) RefreshPause();
            if(state == FlightState.Menu && dashboardPage != null) ShowMenuPage("Dashboard");
            if (screenGroups == null) return;
            reveal = 0;
            if (screenGroups != null)
                foreach (var group in screenGroups) group.alpha = 0;
            if (state == FlightState.Menu || state == FlightState.Results)
            {
                skillWasActive = false;
                encoreWasReady = false;
                toastLife = milestoneLife = 0;
                lastCombo = 0;
                screenEffects.ResetEffect();
            }
            if (state == FlightState.Playing && owner != null && owner.Session != null && owner.Session.Resolved == 0)
            {
                skillWasActive = false;
                encoreWasReady = owner.Session.Skill == SkillKind.Encore;
                lastCombo = 0;
                toastLife = milestoneLife = 0;
                judgementLife = comboPop = 0;
                judgement.text = "";
                screenEffects.ResetEffect();
            }
        }

        void Update()
        {
            if (screenGroups == null) return;
            if(owner.State == FlightState.Menu)
                foreach(var record in spinningRecords) if(record.gameObject.activeInHierarchy) record.Rotate(0,0,-9*Time.unscaledDeltaTime);
            float delta = Mathf.Min(Time.unscaledDeltaTime, .1f);
            reveal = Mathf.Min(1, reveal + delta * 4);
            foreach (var group in screenGroups) group.alpha = 1 - Mathf.Pow(1 - reveal, 3);
            if (owner.State == FlightState.Results)
            {
                resultReveal = Mathf.Min(2, resultReveal + delta);
                float t = Mathf.Clamp01(resultReveal / 1.1f);
                resultScore.text = Mathf.RoundToInt(finalScore * (1 - Mathf.Pow(1 - t, 3))).ToString("N0");
                float pop = Mathf.Sin(Mathf.Clamp01(resultReveal / .65f) * Mathf.PI) * .10f;
                rank.rectTransform.localScale = Vector3.one * (1 + pop);
            }
        }

        public void UpdateHud(RhythmSession session, double time, float duration, float delta)
        {
            foreach (var icon in controlIcons) icon.Tick(delta);
            score.text = session.Score.ToString("N0");
            combo.text = session.Combo.ToString();
            if (session.Combo != lastCombo)
            {
                comboPop = session.Combo > lastCombo ? 1 : 0;
                if (session.Combo > 0 && session.Combo % 25 == 0)
                {
                    milestone.text = session.Combo + " COMBO";
                    milestoneLife = 1.3f;
                }
                lastCombo = session.Combo;
            }
            comboPop = Mathf.Max(0, comboPop - delta * 5);
            combo.rectTransform.localScale = Vector3.one * (1 + Mathf.Sin(comboPop * Mathf.PI) * .10f);
            songLabel.text = session.Chart.title.ToUpperInvariant() + "  /  " + session.Chart.difficulty.ToUpperInvariant();
            speed.text = (session.SpeedAt(time) / session.Chart.startSpeed).ToString("0.00") + "x";
            progressFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01((float)time / duration), 1);
            judgementLife = Mathf.Max(0, judgementLife - delta);
            judgement.color = AriaPalette.Alpha(judgement.color, Mathf.Clamp01(judgementLife * 4));
            judgement.rectTransform.localScale = Vector3.one * (1 + Mathf.Max(0, judgementLife - .30f) * .5f);
            if (session.IsActiveSkill)
            {
                bool active = session.BoostActive(time);
                energyFill.rectTransform.anchorMax = new Vector2(active ? (float)(session.SkillRemaining(time) / session.BoostDuration) : (float)session.Energy / session.Chart.energyCapacity, 1);
                energyFill.color = active ? AriaPalette.Gold : AriaPalette.Cyan;
                skillStatus.text = active ? (session.SkillRemaining(time) < 2 ? (session.Skill == SkillKind.AutoNote ? "BERSIAP KEMBALI MANUAL" : "EFEK SEGERA BERAKHIR") : "AKTIF  /  " + session.SkillRemaining(time).ToString("0.0") + "s") : session.Energy + " / " + session.Chart.energyCapacity + "  ENERGI";
            }
            else if (session.Skill == SkillKind.Encore)
            {
                float remaining = Mathf.Max(0, (float)(session.EncoreReadyAt - Math.Max(0,time)));
                energyFill.rectTransform.anchorMax = new Vector2(1 - remaining / 10, 1);
                energyFill.color = AriaPalette.Violet;
                skillStatus.text = remaining > 0 ? "ISI ULANG  /  " + remaining.ToString("0.0") + "s" : "SIAP MENYELAMATKAN NOT";
            }
            else
            {
                energyFill.rectTransform.anchorMax = Vector2.one;
                energyFill.color = AriaPalette.Mint;
                skillStatus.text = "PASIF  /  SELALU AKTIF";
            }
            readyLabel.gameObject.SetActive(time < 0);
            readyLabel.text = "SIAP TERBANG";
            bool activeSkill = session.BoostActive(time);
            if (activeSkill && !skillWasActive)
                Toast(SkillNames[(int)session.Skill], session.Skill == SkillKind.AutoNote ? "SEMUA JALUR PERFECT  /  10 DETIK" : "PENILAIAN MENINGKAT  /  20 DETIK", (int)session.Skill);
            else if (!activeSkill && skillWasActive)
                Toast(session.Skill == SkillKind.AutoNote ? "KEMBALI MANUAL" : "JUDGMENT UP SELESAI", "LANJUTKAN IRAMAMU", (int)session.Skill);
            skillWasActive = activeSkill;
            bool encoreReady = session.Skill == SkillKind.Encore && time >= session.EncoreReadyAt;
            if (encoreReady && !encoreWasReady && time > 1)
                Toast("ENCORE SIAP", "SATU NOT DAPAT DISELAMATKAN", (int)SkillKind.Encore);
            encoreWasReady = encoreReady;
            toastLife = Mathf.Max(0, toastLife - delta);
            toast.alpha = Mathf.Min(1, toastLife * 3.5f);
            milestoneLife = Mathf.Max(0, milestoneLife - delta);
            milestone.color = AriaPalette.Alpha(AriaPalette.Gold, Mathf.Min(1, milestoneLife * 3));
            milestone.rectTransform.localScale = Vector3.one * (1 + Mathf.Max(0, milestoneLife - 1) * .15f);
            int elapsed = Mathf.Max(0, (int)time);
            int total = (int)duration;
            songClock.text = string.Format("{0:00}:{1:00}  /  {2:00}:{3:00}", elapsed / 60, elapsed % 60, total / 60, total % 60);
            screenEffects.Render(delta, session.AutoActive(time));
        }

        public void Feedback(Judgement result, bool rescued = false)
        {
            judgement.text = result == Judgement.Miss ? "MISS" : result == Judgement.Hit ? "HIT" : result == Judgement.Good ? "GOOD" : "PERFECT";
            judgement.color = result == Judgement.Miss ? AriaPalette.Rose : result == Judgement.Perfect ? AriaPalette.Gold : AriaPalette.Cyan;
            judgementLife = .52f;
            if (result == Judgement.Miss) screenEffects.Miss();
            if (rescued) Toast("ENCORE", "NOT DISELAMATKAN", (int)SkillKind.Encore);
        }

        public void ControlPressed(int type)
        {
            foreach (var icon in controlIcons) if (icon.Kind == type) icon.Pulse();
        }

        public void ShowResults(RhythmSession session)
        {
            Show(FlightState.Results);
            finalScore = session.Score;
            resultReveal = 0;
            rank.text = session.Rank;
            rank.color = session.Rank == "EX" || session.Rank == "SSS" ? AriaPalette.Gold : AriaPalette.Cyan;
            resultScore.text = session.Score.ToString("N0");
            resultSubtitle.text = session.Chart.title.ToUpperInvariant() + "\n" + session.Chart.difficulty.ToUpperInvariant() + "  /  " + PilotNames[(int)session.Skill] + "  /  " + SkillNames[(int)session.Skill];
            int[] counts = { session.Perfects, session.Goods, session.Hits, session.Misses };
            for (int i = 0; i < counts.Length; i++) resultCounts[i].text = counts[i].ToString();
            resultMiss.text = session.MissPercent.ToString("0.00") + "% MISS";
            resultCombo.text = session.MaxCombo + " MAX COMBO";
        }

        void Toast(string title, string detail, int pilot)
        {
            toastTitle.text = title;
            toastDetail.text = detail;
            toastPortrait.texture = portraits[pilot];
            Color accent = pilot == 0 ? AriaPalette.Cyan : pilot == 2 ? AriaPalette.Mint : AriaPalette.Violet;
            toastAccent.color = accent;
            toastTitle.color = accent;
            toastLife = 2;
            toast.alpha = 1;
        }

        void BuildPresentation()
        {
            screenGroups = new[] { menu.AddComponent<CanvasGroup>(), hud.AddComponent<CanvasGroup>(), pause.AddComponent<CanvasGroup>(), results.AddComponent<CanvasGroup>() };
            var edgeObject = new GameObject("FlightEdgeEffects", typeof(RectTransform), typeof(CanvasRenderer));
            Place(edgeObject, hud.transform, 0, 0, 1600, 900);
            edgeObject.transform.SetAsFirstSibling();
            screenEffects = edgeObject.AddComponent<FlightScreenEffects>();
            screenEffects.raycastTarget = false;
            Panel(hud.transform, "DeckAccent", 24, 20, 180, 2, AriaPalette.Cyan);
            Text(hud.transform, "TOTAL POIN", 1120, 28, 260, 18, 10, AriaPalette.Muted).alignment = TextAlignmentOptions.Right;
            score.alignment = TextAlignmentOptions.Right;
            score.fontSize = 33;
            combo.fontSize = 68;
            combo.alignment = TextAlignmentOptions.Center;
            judgement.fontSize = 34;
            Place(judgement.gameObject, hud.transform, 1080, 630, 300, 60);
            songClock = Text(hud.transform, "00:00", 1155, 87, 240, 20, 11, AriaPalette.Muted);
            songClock.alignment = TextAlignmentOptions.Right;
            milestone = Text(hud.transform, "", 550, 250, 500, 38, 23, AriaPalette.Alpha(AriaPalette.Gold, 0), FontStyles.Bold);
            milestone.alignment = TextAlignmentOptions.Center;
            var toastPanel = Panel(hud.transform, "SkillAnnouncement", 530, 152, 540, 88, AriaPalette.Alpha(AriaPalette.Panel, .94f));
            toast = toastPanel.AddComponent<CanvasGroup>();
            toast.blocksRaycasts = false;
            toast.alpha = 0;
            toastAccent = Panel(toastPanel.transform, "SkillAccent", 0, 0, 3, 88, AriaPalette.Cyan).GetComponent<UnityEngine.UI.Image>();
            toastPortrait = Picture(toastPanel.transform, portraits[0], 16, 14, 60, 60);
            toastTitle = Text(toastPanel.transform, "", 94, 17, 430, 30, 23, AriaPalette.Cyan, FontStyles.Bold);
            toastDetail = Text(toastPanel.transform, "", 96, 53, 420, 22, 12, AriaPalette.Muted);
            Panel(results.transform, "ReportAccent", 80, 125, 160, 2, AriaPalette.Cyan);

            foreach (var text in hud.GetComponentsInChildren<TextMeshProUGUI>(true))
                if (text.text == "A  KIRI    KANAN  D" || text.text == "J   HIJAU" || text.text == "K   BIRU") text.gameObject.SetActive(false);
            foreach (var text in menu.GetComponentsInChildren<TextMeshProUGUI>(true))
                if (text.text.StartsWith("A / D") && text.text.Contains("not panah"))
                {
                    text.text = "A / D  panah & pindah    J  hijau    K  biru    SPASI  garis kuning    ESC  jeda";
                    text.fontSize = 15;
                }
            ControlLegend(66, "KIRI", new[] { 2, 0, 4 }, new[] { "A", "J", "SPASI" });
            ControlLegend(1354, "KANAN", new[] { 3, 1, 4 }, new[] { "D", "K", "SPASI" });
            var pilot=pilotImage.transform.parent;
            Place(pilot.gameObject,hud.transform,30,310,110,120);
            Place(pilotImage.gameObject,pilot,7,7,96,96);
            foreach(var label in pilot.GetComponentsInChildren<TextMeshProUGUI>())label.gameObject.SetActive(false);
            holdLabel=Text(hud.transform,"",520,758,560,44,27,AriaPalette.NoteYellow,FontStyles.Bold);
            holdLabel.alignment=TextAlignmentOptions.Center;
            holdLabel.gameObject.SetActive(false);
        }

        void ControlLegend(float x, string title, int[] types, string[] keys)
        {
            var legend=Panel(hud.transform,"Controls"+title,x,432,180,442,AriaPalette.Alpha(AriaPalette.Panel,.35f));
            for(int i=0;i<types.Length;i++)
            {
                var iconObject=new GameObject("ControlIcon"+keys[i],typeof(RectTransform),typeof(CanvasRenderer));
                Place(iconObject,legend.transform,36,i*142+4,108,108);
                var icon=iconObject.AddComponent<NoteControlIcon>();icon.Configure(types[i]);controlIcons.Add(icon);
                var key=Panel(legend.transform,"Key"+keys[i],52,i*142+112,76,26,AriaPalette.Raised);
                Text(key.transform,keys[i],0,1,76,25,keys[i]=="SPASI"?13:18,AriaPalette.Ink,FontStyles.Bold).alignment=TextAlignmentOptions.Center;
            }
        }

        // Called once by the scene builder. The resulting Canvas and references are saved.
        public void Construct(Camera camera, TMP_FontAsset fontAsset, Texture2D jacket, Texture2D[] characterArt)
        {
            font = fontAsset;
            portraits = characterArt;
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();

            menu = Screen("FlightDeck", AriaPalette.Alpha(AriaPalette.Space, .88f));
            Text(menu.transform,"ORBITAL RHYTHM FLIGHT",64,54,640,25,16,AriaPalette.Cyan);
            Text(menu.transform,"ARIA\nSYMPHONY",60,96,680,190,82,AriaPalette.Ink,FontStyles.Bold);
            Text(menu.transform,"Ikuti irama. Temukan kecepatanmu.",66,309,660,40,24,AriaPalette.Muted);
            var song = Panel(menu.transform,"SongCard",752,64,784,306,AriaPalette.Panel);
            Picture(song.transform,jacket,16,16,274,274);
            Text(song.transform,"01  /  PILIHAN LAGU",314,26,430,28,15,AriaPalette.Cyan);
            Text(song.transform,"WITH GLORY\nI SHALL FALL",310,66,450,112,35,AriaPalette.Ink,FontStyles.Bold);
            Text(song.transform,"Wuthering Waves  /  03:53",314,188,420,28,17,AriaPalette.Muted);
            difficulties = new[] { Button(song.transform,"NORMAL",314,240,204,46,AriaPalette.Violet), Button(song.transform,"HARD",530,240,220,46,AriaPalette.Raised) };
            Text(menu.transform,"PILIH PILOT",64,414,500,25,17,AriaPalette.Ink,FontStyles.Bold);
            Text(menu.transform,"SATU KARAKTER  /  SATU SKILL",1110,414,426,25,14,AriaPalette.Muted);
            characters = new UnityEngine.UI.Button[4];
            selectedBadges = new TextMeshProUGUI[4];
            for (int i = 0; i < 4; i++)
            {
                characters[i] = Button(menu.transform,"",64+i*372,458,356,262,AriaPalette.Panel);
                var parent = characters[i].transform;
                var outline=characters[i].gameObject.AddComponent<UnityEngine.UI.Outline>();
                outline.effectColor=AriaPalette.Cyan;
                outline.effectDistance=new Vector2(1.5f,1.5f);
                var bar = Panel(parent,"Accent",0,0,356,3,i % 2 == 0 ? AriaPalette.Cyan : AriaPalette.Violet);
                Picture(parent,portraits[i],16,20,126,126);
                Text(parent,PilotNames[i],158,25,182,34,25,AriaPalette.Ink,FontStyles.Bold);
                Text(parent,i < 2 ? "AKTIF OTOMATIS" : "PASIF",158,64,184,22,12,AriaPalette.Muted);
                Text(parent,SkillNames[i],158,101,184,42,16,i%2==0?AriaPalette.Cyan:AriaPalette.Violet,FontStyles.Bold);
                selectedBadges[i]=Text(parent,"TERPILIH",158,143,184,18,10,AriaPalette.Gold,FontStyles.Bold);
                Text(parent,Descriptions[i],18,168,320,76,16,AriaPalette.Muted);
            }
            Text(menu.transform,"A / D  panah & pindah    J  hijau    K  biru    SPASI  garis kuning    ESC  jeda",64,759,1110,32,15,AriaPalette.Muted);
            start = Button(menu.transform,"MULAI TERBANG   >",1200,790,336,65,AriaPalette.Cyan,AriaPalette.Space,22);
            Text(menu.transform,"MUSIK",64,814,90,22,13,AriaPalette.Muted);
            musicVolume = VolumeSlider(menu.transform,150,816,210);
            Text(menu.transform,"EFEK",416,814,75,22,13,AriaPalette.Muted);
            effectsVolume = VolumeSlider(menu.transform,486,816,210);

            hud = Screen("FlightHUD",AriaPalette.Alpha(AriaPalette.Space,0));
            Panel(hud.transform,"TopBar",24,20,1552,98,AriaPalette.Alpha(AriaPalette.Panel,.90f));
            songLabel = Text(hud.transform,"WITH GLORY I SHALL FALL",48,42,890,34,22,AriaPalette.Ink,FontStyles.Bold);
            Text(hud.transform,"ARIA SYMPHONY  /  ORBITAL FLIGHT",49,81,800,20,12,AriaPalette.Muted);
            score = Text(hud.transform,"0",1110,47,280,48,35,AriaPalette.Ink,FontStyles.Bold);
            pauseButton = Button(hud.transform,"II",1454,44,90,50,AriaPalette.Raised,AriaPalette.Ink,24);
            var progress = Panel(hud.transform,"SongProgress",24,121,1552,3,AriaPalette.Raised);
            progressFill = Fill(progress.transform,AriaPalette.Cyan);
            var skill = Panel(hud.transform,"SkillPanel",30,150,310,142,AriaPalette.Alpha(AriaPalette.Panel,.90f));
            skillName = Text(skill.transform,"AUTO-NOTE",20,18,270,26,19,AriaPalette.Ink,FontStyles.Bold);
            skillStatus = Text(skill.transform,"ENERGI",20,58,270,25,13,AriaPalette.Muted);
            var energy = Panel(skill.transform,"Energy",20,108,270,7,AriaPalette.Raised);
            energyFill = Fill(energy.transform,AriaPalette.Cyan);
            combo = Text(hud.transform,"0",1270,157,260,96,76,AriaPalette.Gold,FontStyles.Bold);
            Text(hud.transform,"COMBO",1280,253,220,30,18,AriaPalette.Muted);
            speed = Text(hud.transform,"1.00x",1280,298,220,35,23,AriaPalette.Cyan);
            var portraitPanel=Panel(hud.transform,"Pilot",30,644,154,190,AriaPalette.Alpha(AriaPalette.Panel,.9f));
            pilotImage = Picture(portraitPanel.transform,portraits[0],7,7,140,140);
            Text(portraitPanel.transform,"PILOT",18,157,120,20,12,AriaPalette.Muted);
            judgement = Text(hud.transform,"",540,558,520,85,52,AriaPalette.Gold,FontStyles.Bold);
            judgement.alignment = TextAlignmentOptions.Center;
            readyLabel = Text(hud.transform,"SIAP TERBANG",480,360,640,80,43,AriaPalette.Ink,FontStyles.Bold);
            readyLabel.alignment=TextAlignmentOptions.Center;
            Text(hud.transform,"A  KIRI    KANAN  D",250,818,340,33,18,AriaPalette.Gold);
            Text(hud.transform,"J   HIJAU",640,830,200,30,18,AriaPalette.Mint);
            Text(hud.transform,"K   BIRU",880,830,200,30,18,AriaPalette.Cyan);

            pause = Screen("Pause",AriaPalette.Alpha(AriaPalette.Space,.94f));
            pause.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
            Text(pause.transform,"JEDA",540,196,520,100,68,AriaPalette.Ink,FontStyles.Bold).alignment=TextAlignmentOptions.Center;
            Text(pause.transform,"Musik dan seluruh skill ikut berhenti.",470,316,660,36,22,AriaPalette.Muted).alignment=TextAlignmentOptions.Center;
            resume = Button(pause.transform,"LANJUTKAN",550,410,500,64,AriaPalette.Cyan,AriaPalette.Space,22);
            restart = Button(pause.transform,"ULANG LAGU",550,492,500,64,AriaPalette.Raised);
            leavePause = Button(pause.transform,"KEMBALI KE FLIGHT DECK",550,574,500,64,AriaPalette.Raised);

            results = Screen("Results",AriaPalette.Alpha(AriaPalette.Space,.96f));
            Text(results.transform,"FLIGHT REPORT",80,82,800,35,18,AriaPalette.Cyan);
            Text(results.transform,"PERJALANAN SELESAI",480,150,1000,64,40,AriaPalette.Ink,FontStyles.Bold);
            rank = Text(results.transform,"SSS",70,252,390,230,150,AriaPalette.Gold,FontStyles.Bold);
            Text(results.transform,"RANK",86,510,350,35,20,AriaPalette.Muted);
            resultSubtitle = Text(results.transform,"",480,230,1020,80,21,AriaPalette.Muted);
            Text(results.transform,"TOTAL POIN",480,351,950,25,15,AriaPalette.Muted);
            resultScore = Text(results.transform,"0",476,389,1040,90,64,AriaPalette.Ink,FontStyles.Bold);
            resultCounts = new TextMeshProUGUI[4];
            string[] labels={"PERFECT","GOOD","HIT","MISS"};
            Color[] colors={AriaPalette.Gold,AriaPalette.Cyan,AriaPalette.Violet,AriaPalette.Rose};
            for(int i=0;i<4;i++)
            {
                var stat=Panel(results.transform,"Stat"+i,480+i*254,520,234,112,AriaPalette.Panel);
                Text(stat.transform,labels[i],18,15,200,23,14,colors[i]);
                resultCounts[i]=Text(stat.transform,"0",16,47,200,50,36,AriaPalette.Ink,FontStyles.Bold);
            }
            resultMiss=Text(results.transform,"0% MISS",480,670,490,40,24,AriaPalette.Cyan);
            resultCombo=Text(results.transform,"0 MAX COMBO",1010,670,490,40,24,AriaPalette.Muted);
            retry=Button(results.transform,"ULANG LAGU",480,760,480,66,AriaPalette.Cyan,AriaPalette.Space,22);
            leaveResults=Button(results.transform,"FLIGHT DECK",990,760,486,66,AriaPalette.Raised);
            Show(FlightState.Menu);
            Select(0,0);
        }

        GameObject Screen(string name, Color color)
        {
            var go = new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));
            go.transform.SetParent(transform,false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f); rect.pivot=new Vector2(.5f,.5f);
            rect.anchoredPosition=Vector2.zero; rect.sizeDelta=new Vector2(1600,900);
            var image=go.GetComponent<UnityEngine.UI.Image>(); image.color=color; image.raycastTarget=false;
            return go;
        }

        RectTransform Place(GameObject go,Transform parent,float x,float y,float width,float height)
        {
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();
            rect.anchorMin=rect.anchorMax=new Vector2(0,1); rect.pivot=new Vector2(0,1);
            rect.anchoredPosition=new Vector2(x,-y); rect.sizeDelta=new Vector2(width,height);
            return rect;
        }

        GameObject Panel(Transform parent,string name,float x,float y,float w,float h,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));
            Place(go,parent,x,y,w,h);
            var image=go.GetComponent<UnityEngine.UI.Image>(); image.color=color; image.raycastTarget=false;
            return go;
        }

        TextMeshProUGUI Text(Transform parent,string value,float x,float y,float w,float h,int size,Color color,FontStyles style=FontStyles.Normal)
        {
            var go=new GameObject("Text",typeof(RectTransform));
            Place(go,parent,x,y,w,h);
            var text=go.AddComponent<TextMeshProUGUI>();
            text.font=font; text.text=value; text.fontSize=size; text.fontStyle=style;
            text.color=color; text.raycastTarget=false; text.textWrappingMode=TextWrappingModes.Normal;
            return text;
        }

        UnityEngine.UI.Button Button(Transform parent,string label,float x,float y,float w,float h,Color color,Color? ink=null,int size=18)
        {
            var go=Panel(parent,"Button"+label,x,y,w,h,color);
            go.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
            var button=go.AddComponent<UnityEngine.UI.Button>();
            var colors=button.colors; colors.normalColor=AriaPalette.Ink; colors.highlightedColor=AriaPalette.Cyan; colors.pressedColor=AriaPalette.Violet; colors.selectedColor=AriaPalette.Ink; colors.fadeDuration=.12f; button.colors=colors;
            if(!string.IsNullOrEmpty(label)) Text(go.transform,label,12,(h-size*1.5f)*.5f,w-24,size*1.7f,size,ink??AriaPalette.Ink,FontStyles.Bold).alignment=TextAlignmentOptions.Center;
            return button;
        }

        UnityEngine.UI.RawImage Picture(Transform parent,Texture2D texture,float x,float y,float w,float h)
        {
            var go=new GameObject("Artwork",typeof(RectTransform),typeof(UnityEngine.UI.RawImage));
            Place(go,parent,x,y,w,h);
            var image=go.GetComponent<UnityEngine.UI.RawImage>(); image.texture=texture; image.raycastTarget=false;
            return image;
        }

        UnityEngine.UI.Image Fill(Transform parent,Color color)
        {
            var go=new GameObject("Fill",typeof(RectTransform),typeof(UnityEngine.UI.Image));
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
            var image=go.GetComponent<UnityEngine.UI.Image>(); image.color=color; image.raycastTarget=false;
            return image;
        }

        Slider VolumeSlider(Transform parent,float x,float y,float width)
        {
            var go=Panel(parent,"VolumeSlider",x,y,width,22,AriaPalette.Raised);
            go.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
            var fill=Fill(go.transform,AriaPalette.Cyan);
            var handle=Panel(go.transform,"Handle",0,-2,10,26,AriaPalette.Ink).GetComponent<RectTransform>();
            var slider=go.AddComponent<Slider>(); slider.fillRect=fill.rectTransform; slider.handleRect=handle; slider.targetGraphic=handle.GetComponent<UnityEngine.UI.Image>();
            slider.minValue=0; slider.maxValue=1; slider.value=.7f;
            return slider;
        }
    }
}
