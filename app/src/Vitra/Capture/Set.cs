using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Media;

namespace Vitra.Capture
{
    /// <summary>The options of the capture tools, kept in memory while they are in use: they are asked for at each frame.</summary>
    static class Set
    {
        static readonly Dictionary<string, string> read = new Dictionary<string, string>();
        static bool heard;
        public static Module M { get { return Store.Get("Capture"); } }

        public static string S(string key)
        {
            string v;
            if (!heard) { heard = true; M.Changed += delegate { read.Clear(); }; }
            if (!read.TryGetValue(key, out v)) read[key] = v = M.Get(key) ?? "";
            return v;
        }
        public static void Forget() { read.Clear(); }
        public static bool On(string key) { string v = S(key); return v == "1" || v == "true"; }
        public static double N(string key) { double v; return double.TryParse(S(key), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; }
        public static Color C(string key) { Color c; return Parse(S(key), out c) ? c : Colors.Red; }
        public static void Put(string key, string value) { if (S(key) != value) { M.Set(key, value); read[key] = value; } }
        public static void Put(string key, double value) { Put(key, Math.Round(value).ToString(CultureInfo.InvariantCulture)); }
        public static void Put(string key, bool value) { Put(key, value ? "1" : "0"); }

        public static bool Parse(string text, out Color c)
        {
            c = Colors.Red; uint v; text = (text ?? "").Trim().TrimStart('#');
            if (text.Length == 8) text = text.Substring(2);
            if (text.Length != 6 || !uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v)) return false;
            c = Color.FromRgb((byte)(v >> 16), (byte)(v >> 8), (byte)v); return true;
        }
        public static string Hex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }
        /// <summary>1 as usual; 0 when the animations are off.</summary>
        public static double Pace(double ms) { return On("motion.enabled") ? ms * 100 / Math.Max(20, N("motion.speed")) : 0; }
    }
}
