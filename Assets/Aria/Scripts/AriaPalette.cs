using UnityEngine;

namespace AriaSymphony
{
    // Luminous orbital runway, ceramic aircraft, cyan/violet musical signals.
    public static class AriaPalette
    {
        public static readonly Color Space = Hex("080D24");
        public static readonly Color Panel = Hex("101B36");
        public static readonly Color Raised = Hex("1B2C4A");
        public static readonly Color Track = Hex("14243D");
        public static readonly Color Cyan = Hex("64DEFF");
        public static readonly Color Mint = Hex("75F0BD");
        public static readonly Color Violet = Hex("AB93FF");
        public static readonly Color Gold = Hex("FFE0A0");
        public static readonly Color Ink = Hex("E9F4FF");
        public static readonly Color Muted = Hex("93A9C6");
        public static readonly Color Rose = Hex("FF86A6");
        public static readonly Color NoteGreen = Hex("62EDA7");
        public static readonly Color NoteBlue = Hex("69AEFF");
        public static readonly Color NoteYellow = Hex("FFD665");
        static Color Hex(string value) { ColorUtility.TryParseHtmlString("#" + value, out var color); return color; }
        public static Color Alpha(Color color, float alpha) { color.a = alpha; return color; }
    }
}
