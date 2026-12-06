using System;
using UnityEngine;

namespace AriaSymphony
{
    public sealed class FlightSong
    {
        public string Id { get; }
        public AudioClip Audio { get; }
        public Texture2D Cover { get; }
        public SongChart[] Charts { get; }
        public string Title => Charts[0].title;
        public string Artist => Charts[0].artist;
        public FlightSong(string id,AudioClip audio,Texture2D cover,TextAsset normal,TextAsset hard)
        {
            if(audio==null || cover==null || normal==null || hard==null)throw new InvalidOperationException("Aset lagu belum lengkap: "+id);
            Id=id;Audio=audio;Cover=cover;
            Charts=new[]{JsonUtility.FromJson<SongChart>(normal.text),JsonUtility.FromJson<SongChart>(hard.text)};
            foreach(var chart in Charts)
            {
                chart.Validate();
                if(Math.Abs(chart.duration-audio.length)>.15f)throw new InvalidOperationException("Durasi chart dan audio berbeda: "+id);
            }
        }
    }
}
