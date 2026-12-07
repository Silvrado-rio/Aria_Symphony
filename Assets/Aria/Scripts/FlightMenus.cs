using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AriaSymphony
{
    public sealed partial class FlightUI
    {
        GameObject dashboardPage, songPage, pilotPage, settingsPage, informationPage;
        TextMeshProUGUI recordScore, recordAccuracy, recordRank, detailDifficulty, detailCount, pilotChoice;
        TextMeshProUGUI pausedClock, pausedPilot, pausedSkill, pausedDifficulty, holdLabel;
        RawImage selectedPortrait, pausedPortrait;
        readonly List<RectTransform> spinningRecords = new List<RectTransform>();
        Texture2D songCover;
        OrbitalGraphic detailRecordCover;
        RawImage detailSongCover, pausedSongCover;
        TextMeshProUGUI detailSongTitle, detailSongArtist, detailLargeTitle, pausedSongTitle, pausedSongArtist;
        public string MenuPage { get; private set; } = "Dashboard";
        static readonly Color Orchid = new Color(.88f,.35f,1);
        static readonly Color Night = new Color(.035f,.027f,.09f,.92f);

        OrbitalGraphic Orbital(Transform parent,string name,float x,float y,float size,OrbitalGraphic.Style style,Texture2D art=null)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));
            Place(go,parent,x,y,size,size);
            var g=go.AddComponent<OrbitalGraphic>();g.style=style;g.artwork=art;g.raycastTarget=false;
            return g;
        }
        void Backdrop(Transform parent)
        {
            var bg=Orbital(parent,"OrbitalBackdrop",0,0,1600,OrbitalGraphic.Style.Backdrop);
            bg.rectTransform.sizeDelta=new Vector2(1600,900);
        }
        RectTransform Record(Transform parent,Texture2D art,float x,float y,float size,bool spin=true)
        {
            var plate=Orbital(parent,"VinylRecord",x,y,size,OrbitalGraphic.Style.Record).rectTransform;
            // Center pivot lets the record and its artwork turn without orbiting out of their slot.
            plate.pivot=new Vector2(.5f,.5f);plate.anchoredPosition=new Vector2(x+size*.5f,-y-size*.5f);
            Orbital(plate,"RecordCover",size*.20f,size*.20f,size*.60f,OrbitalGraphic.Style.Artwork,art);
            if(spin) Orbital(plate,"Spindle",size*.45f,size*.45f,size*.10f,OrbitalGraphic.Style.Record);
            if(spin)spinningRecords.Add(plate);
            return plate;
        }
        void MenuHeader(Transform parent,string title,string subtitle)
        {
            Text(parent,"ARIA SYMPHONY",48,34,760,45,30,AriaPalette.Ink,FontStyles.Bold);
            Text(parent,subtitle,50,82,860,25,14,new Color(.72f,.68f,.86f));
            if(!string.IsNullOrEmpty(title))Text(parent,title,56,140,1150,58,38,AriaPalette.Ink,FontStyles.Bold);
        }
        void BuildReferenceMenus()
        {
            foreach(Transform child in menu.transform)child.gameObject.SetActive(false);
            foreach(Transform child in pause.transform)child.gameObject.SetActive(false);
            menu.GetComponent<UnityEngine.UI.Image>().color=Night;
            songCover=Resources.Load<Texture2D>("Art/SongCover");
            Backdrop(menu.transform);
            dashboardPage=Panel(menu.transform,"Dashboard",0,0,1600,900,Color.clear);
            songPage=Panel(menu.transform,"SongDetails",0,0,1600,900,Color.clear);
            pilotPage=Panel(menu.transform,"PilotSelection",0,0,1600,900,Color.clear);
            MenuHeader(dashboardPage.transform,"","SOAR TO THE BEAT  /  PILIH LAGU");
            Button(dashboardPage.transform,"PENGATURAN",1140,34,240,48,Night,AriaPalette.Ink,17).onClick.AddListener(()=>settingsPage.SetActive(true));
            var informationButton=Button(dashboardPage.transform,"i",1400,30,56,56,Night,AriaPalette.Ink,24);
            informationButton.gameObject.name="InformationButton";
            informationButton.GetComponent<UnityEngine.UI.Image>().color=Color.clear;
            var informationCircle=Orbital(informationButton.transform,"InformationCircle",0,0,56,OrbitalGraphic.Style.Information);
            informationCircle.transform.SetAsFirstSibling();
            informationButton.targetGraphic=informationCircle;
            informationButton.onClick.AddListener(()=>informationPage.SetActive(true));
            Button(dashboardPage.transform,"KELUAR",1476,34,90,48,Night,AriaPalette.Ink,14).onClick.AddListener(Application.Quit);
            for(int i=0;i<owner.SongCount;i++)
            {
                int index=i;
                var entry=owner.SongAt(i);
                float x=50+i*520;
                Text(dashboardPage.transform,(i+1).ToString("00"),x+25,234,100,66,46,Orchid,FontStyles.Bold);
                var songButton=Button(dashboardPage.transform,"",x+40,306,380,380,Color.clear);
                songButton.gameObject.name=i==0?"SelectSong":"SelectSong"+i;
                Record(songButton.transform,entry.Cover,0,0,380);
                songButton.onClick.AddListener(()=>{owner.SelectSong(index);ShowMenuPage("Song");});
                Text(dashboardPage.transform,entry.Title.ToUpperInvariant(),x,708,460,78,27,AriaPalette.Ink,FontStyles.Bold).alignment=TextAlignmentOptions.Center;
                Text(dashboardPage.transform,entry.Artist.ToUpperInvariant()+"  /  "+DurationLabel(entry.Audio.length),x,792,460,26,15,new Color(.80f,.74f,.90f)).alignment=TextAlignmentOptions.Center;
            }
            Text(dashboardPage.transform,owner.SongCount+" LAGU  /  DUA TINGKAT KESULITAN",50,852,650,25,13,new Color(.72f,.68f,.86f));

            MenuHeader(songPage.transform,"","SOAR TO THE BEAT  /  DETAIL LAGU");
            Button(songPage.transform,"<  KOLEKSI",48,140,190,45,Night).onClick.AddListener(()=>ShowMenuPage("Dashboard"));
            var detailRecord=Record(songPage.transform,songCover,225,267,480);
            detailRecordCover=detailRecord.Find("RecordCover").GetComponent<OrbitalGraphic>();
            Button(songPage.transform,"<",120,468,70,66,Night,AriaPalette.Ink,29).onClick.AddListener(()=>owner.SelectSong((owner.SelectedSong+owner.SongCount-1)%owner.SongCount));
            Button(songPage.transform,">",750,468,70,66,Night,AriaPalette.Ink,29).onClick.AddListener(()=>owner.SelectSong((owner.SelectedSong+1)%owner.SongCount));
            detailLargeTitle=Text(songPage.transform,"",150,758,560,92,30,AriaPalette.Ink,FontStyles.Bold);
            detailLargeTitle.alignment=TextAlignmentOptions.Center;
            var details=Panel(songPage.transform,"SongDetailPanel",970,126,582,720,Night);
            detailSongCover=Picture(details.transform,songCover,22,22,538,230);
            var shade=Panel(details.transform,"CoverShade",22,168,538,84,new Color(.025f,.02f,.065f,.80f));
            detailSongTitle=Text(shade.transform,"",16,10,506,35,25,AriaPalette.Ink,FontStyles.Bold);
            detailSongArtist=Text(shade.transform,"",18,49,500,25,14,AriaPalette.Muted);
            difficulties=new[]{Button(details.transform,"NORMAL",24,274,258,50,Orchid),Button(details.transform,"HARD",298,274,258,50,AriaPalette.Raised)};
            detailDifficulty=Text(details.transform,"",26,346,526,26,16,Orchid,FontStyles.Bold);
            detailCount=Text(details.transform,"",26,382,526,44,15,AriaPalette.Muted);
            string[] labels={"REKOR POIN","AKURASI TERBAIK","RANK TERBAIK"};
            var values=new TextMeshProUGUI[3];
            for(int i=0;i<3;i++)
            {
                Text(details.transform,labels[i],26,449+i*63,270,26,17,AriaPalette.Ink);
                values[i]=Text(details.transform,"—",300,443+i*63,250,38,26,i==2?AriaPalette.Gold:AriaPalette.Ink,FontStyles.Bold);
                values[i].alignment=TextAlignmentOptions.Right;
                Panel(details.transform,"RecordDivider",26,489+i*63,526,1,new Color(.48f,.28f,.65f,.65f));
            }
            recordScore=values[0];recordAccuracy=values[1];recordRank=values[2];
            start=Button(details.transform,"MULAI TERBANG    >",24,642,532,56,Orchid,AriaPalette.Space,21);
            var choose=Button(songPage.transform,"PILIH PILOT",719,687,207,151,Night,AriaPalette.Ink,16);
            selectedPortrait=Picture(choose.transform,portraits[0],63,8,80,80);
            foreach(var text in choose.GetComponentsInChildren<TextMeshProUGUI>())Place(text.gameObject,choose.transform,8,106,191,30);
            choose.onClick.AddListener(()=>ShowMenuPage("Pilots"));

            MenuHeader(pilotPage.transform,"PILIH PARTNER TERBANG","EMPAT PILOT  /  SATU PILOT, SATU SKILL");
            Button(pilotPage.transform,"<  LAGU",1350,40,200,48,Night).onClick.AddListener(()=>ShowMenuPage("Song"));
            characters=new UnityEngine.UI.Button[4];selectedBadges=new TextMeshProUGUI[4];
            for(int i=0;i<4;i++)
            {
                var card=Button(pilotPage.transform,"",48+i*382,246,358,478,Night);
                card.gameObject.name="PilotCard"+PilotNames[i];characters[i]=card;
                var outline=card.gameObject.AddComponent<UnityEngine.UI.Outline>();outline.effectColor=Orchid;outline.effectDistance=new Vector2(3,3);
                Panel(card.transform,"Accent",0,0,358,3,i%2==0?Orchid:AriaPalette.Cyan);
                Record(card.transform,portraits[i],64,28,230,false);
                Text(card.transform,PilotNames[i],24,278,310,38,28,Orchid,FontStyles.Bold);
                Text(card.transform,SkillNames[i],24,324,310,27,17,AriaPalette.Ink,FontStyles.Bold);
                Text(card.transform,Descriptions[i],24,364,310,78,17,new Color(.80f,.78f,.90f));
                selectedBadges[i]=Text(card.transform,"TERPILIH",24,449,310,24,14,AriaPalette.Mint,FontStyles.Bold);
            }
            pilotChoice=Text(pilotPage.transform,"",50,797,900,38,22,AriaPalette.Ink);
            Button(pilotPage.transform,"KONFIRMASI    >",1190,790,356,62,Orchid,AriaPalette.Space,22).onClick.AddListener(()=>ShowMenuPage("Song"));

            settingsPage=Panel(menu.transform,"SettingsModal",0,0,1600,900,new Color(.015f,.01f,.04f,.96f));
            Text(settingsPage.transform,"PENGATURAN AUDIO",450,236,760,64,38,AriaPalette.Ink,FontStyles.Bold);
            Text(settingsPage.transform,"MUSIK",450,354,250,34,19,AriaPalette.Muted);musicVolume=VolumeSlider(settingsPage.transform,760,357,380);
            Text(settingsPage.transform,"EFEK",450,436,250,34,19,AriaPalette.Muted);effectsVolume=VolumeSlider(settingsPage.transform,760,439,380);
            Button(settingsPage.transform,"SELESAI",560,560,480,60,Orchid,AriaPalette.Space,22).onClick.AddListener(()=>settingsPage.SetActive(false));
            informationPage=Panel(menu.transform,"InformationModal",0,0,1600,900,new Color(.015f,.01f,.04f,.96f));
            Panel(informationPage.transform,"InformationCard",264,128,1072,696,new Color(.035f,.027f,.09f));
            Text(informationPage.transform,"TENTANG ARIA SYMPHONY",300,152,1000,60,36,AriaPalette.Ink,FontStyles.Bold);
            Panel(informationPage.transform,"InformationDivider",300,228,1000,2,Orchid);
            Text(informationPage.transform,"CARA BERMAIN",300,266,460,35,22,Orchid,FontStyles.Bold);
            Text(informationPage.transform,"A / D : arahkan pesawat dan ambil panah\nJ : not hijau     K : not biru\nSPASI : tekan atau tahan garis kuning\nESC : jeda / lanjutkan\n\nTekan saat not mencapai lingkaran putih di depan pesawat. Untuk pita panjang, tahan sampai ekornya melewati lingkaran.",300,318,460,270,20,AriaPalette.Muted);
            Text(informationPage.transform,"PEMBUAT",820,266,480,35,22,Orchid,FontStyles.Bold);
            string[] creators={"1. Rionaldi Suhandafa","2. Rimba Nevada","3. Muhammad Naufal Dzakwan"};
            string[] studentIds={"245150200111045","245150201111013","245150207111098"};
            for(int i=0;i<creators.Length;i++)
            {
                Text(informationPage.transform,creators[i],820,318+i*88,480,34,22,AriaPalette.Ink,FontStyles.Bold);
                Text(informationPage.transform,studentIds[i],820,353+i*88,480,28,19,AriaPalette.Muted);
            }
            var disclaimer=Panel(informationPage.transform,"AIDisclaimer",300,620,1000,66,new Color(.18f,.10f,.29f));
            Text(disclaimer.transform,"Dalam pembuatan game ini dibantu dengan AI",22,18,956,32,22,AriaPalette.Ink);
            Button(informationPage.transform,"MENGERTI",560,734,480,60,Orchid,AriaPalette.Space,22).onClick.AddListener(()=>informationPage.SetActive(false));
            settingsPage.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
            informationPage.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
            settingsPage.SetActive(false);informationPage.SetActive(false);

            Backdrop(pause.transform);
            Text(pause.transform,"STAGE OVERVIEW",390,109,820,70,42,AriaPalette.Ink,FontStyles.Bold).alignment=TextAlignmentOptions.Center;
            Panel(pause.transform,"HeaderLine",208,188,1184,2,Orchid);
            var stage=Panel(pause.transform,"StageDetails",208,246,562,304,Night);
            pausedSongCover=Picture(stage.transform,songCover,0,48,562,256);
            Panel(stage.transform,"StageShade",0,48,562,256,new Color(.02f,.015f,.05f,.40f));
            Panel(stage.transform,"TitleBand",0,0,562,48,new Color(.30f,.22f,.49f));
            Text(stage.transform,"DETAIL LAGU",18,8,520,35,25,AriaPalette.Ink,FontStyles.Bold);
            pausedSongTitle=Text(stage.transform,"",18,68,530,45,28,AriaPalette.Ink,FontStyles.Bold);
            pausedSongArtist=Text(stage.transform,"",20,117,520,30,18,AriaPalette.Ink);
            pausedDifficulty=Text(stage.transform,"",20,250,230,30,22,AriaPalette.Ink,FontStyles.Bold);
            pausedClock=Text(stage.transform,"",250,250,290,30,23,AriaPalette.Ink,FontStyles.Bold);pausedClock.alignment=TextAlignmentOptions.Right;
            var partner=Panel(pause.transform,"PartnerDetails",834,246,562,304,Night);
            Panel(partner.transform,"TitleBand",0,0,562,48,new Color(.30f,.22f,.49f));
            Text(partner.transform,"DETAIL PILOT",18,8,520,35,25,AriaPalette.Ink,FontStyles.Bold);
            pausedPortrait=Picture(partner.transform,portraits[0],24,101,138,138);
            pausedPilot=Text(partner.transform,"",190,84,344,38,27,AriaPalette.Ink,FontStyles.Bold);
            pausedSkill=Text(partner.transform,"",190,142,342,140,20,AriaPalette.Muted);
            Panel(pause.transform,"FooterLine",208,600,1184,2,Orchid);
            leavePause=Button(pause.transform,"<  KEMBALI",286,666,286,67,Night,AriaPalette.Ink,20);
            restart=Button(pause.transform,"ULANG LAGU",657,666,286,67,Night,AriaPalette.Ink,20);
            resume=Button(pause.transform,"LANJUTKAN   >",1028,666,286,67,Orchid,AriaPalette.Space,20);
            Text(pause.transform,"Musik, not tahan, dan durasi skill berhenti selama jeda.",390,777,820,30,16,AriaPalette.Muted).alignment=TextAlignmentOptions.Center;
            ShowMenuPage("Dashboard");
        }
        public void ShowMenuPage(string page)
        {
            MenuPage=page;
            dashboardPage.SetActive(page=="Dashboard");songPage.SetActive(page=="Song");pilotPage.SetActive(page=="Pilots");
            RefreshSongDetails();
            owner.PlayMenuMusic(page != "Dashboard");
        }
        void RefreshSongDetails()
        {
            if(owner==null || detailCount==null)return;
            var chart=owner.CurrentChart;
            var entry=owner.CurrentSong;
            detailRecordCover.SetArtwork(entry.Cover);
            SetCover(detailSongCover,entry.Cover);
            detailSongTitle.text=entry.Title;
            detailLargeTitle.text=entry.Title.ToUpperInvariant();
            detailSongArtist.text=entry.Artist+"  /  "+DurationLabel(entry.Audio.length);
            int holds=0;foreach(var note in chart.notes)if(note.IsHold)holds++;
            detailDifficulty.text=chart.difficulty.ToUpperInvariant()+"  /  "+(owner.SelectedDifficulty==0?"ALIRAN SANTAI":"AKSEN LEBIH RAPAT");
            detailCount.text=chart.notes.Length+" NOT  /  "+holds+" TAHAN\n"+(owner.SelectedDifficulty==0?"Frasa pendek, jeda lebih panjang.":"Jeda lebih singkat dengan pasangan not setengah ketukan.");
            string key=owner.RecordKey;bool played=PlayerPrefs.HasKey(key+".Score");
            recordScore.text=played?PlayerPrefs.GetInt(key+".Score").ToString("N0"):"—";
            recordAccuracy.text=played?PlayerPrefs.GetFloat(key+".Accuracy").ToString("0.00")+"%":"—";
            recordRank.text=played?PlayerPrefs.GetString(key+".Rank"):"—";
            selectedPortrait.texture=portraits[owner.SelectedCharacter];
            pilotChoice.text=PilotNames[owner.SelectedCharacter]+"  /  "+SkillNames[owner.SelectedCharacter];
        }
        void RefreshPause()
        {
            if(pausedClock==null||owner.Session==null)return;
            int now=Mathf.Max(0,(int)owner.SongTime), total=(int)owner.CurrentChart.duration;
            pausedClock.text=string.Format("{0:00}:{1:00} / {2:00}:{3:00}",now/60,now%60,total/60,total%60);
            pausedDifficulty.text=owner.CurrentChart.difficulty.ToUpperInvariant();
            SetCover(pausedSongCover,owner.CurrentSong.Cover);
            pausedSongTitle.text=owner.CurrentSong.Title;
            pausedSongArtist.text=owner.CurrentSong.Artist;
            pausedPortrait.texture=portraits[owner.SelectedCharacter];pausedPilot.text=PilotNames[owner.SelectedCharacter];
            pausedSkill.text=SkillNames[owner.SelectedCharacter]+"\n\n"+Descriptions[owner.SelectedCharacter];
        }
        static void SetCover(RawImage image,Texture2D texture)
        {
            image.texture=texture;
            float source=(float)texture.width/texture.height;
            float frame=image.rectTransform.rect.width/image.rectTransform.rect.height;
            image.uvRect=source>frame ? new Rect((1-frame/source)*.5f,0,frame/source,1) : new Rect(0,(1-source/frame)*.5f,1,source/frame);
        }
        static string DurationLabel(float duration)
        {
            int seconds=Mathf.FloorToInt(duration);
            return string.Format("{0:00}:{1:00}",seconds/60,seconds%60);
        }
        public void UpdateHold(RhythmSession session,double time)
        {
            if(holdLabel==null)return;
            bool holding=session.HoldingIndex>=0;
            holdLabel.gameObject.SetActive(holding);
            if(holding)holdLabel.text=(session.HoldAutomatic?"AUTO TAHAN  ":"TAHAN SPASI  ")+Mathf.Max(0,session.Chart.notes[session.HoldingIndex].EndTime-(float)time).ToString("0.0")+"s";
        }
    }
}
