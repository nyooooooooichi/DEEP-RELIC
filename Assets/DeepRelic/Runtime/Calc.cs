using System;

namespace DeepRelic
{
    // Keep the game and layout executable without the Unity runtime.
    public static class Calc
    {
        public const float PI = (float)Math.PI;
        public static float Pow(float x, int n) => (float)Math.Pow(x, n);
        public static float Sqrt(float x) => (float)Math.Sqrt(x);
        public static float Cos(float x) => (float)Math.Cos(x);
        public static float Sin(float x) => (float)Math.Sin(x);
        public static float Atan2(float y, float x) => (float)Math.Atan2(y, x);
        public static int FloorToInt(float x) => (int)Math.Floor(x);
        public static int CeilToInt(float x) => (int)Math.Ceiling(x);
        public static int RoundToInt(float x) => (int)Math.Round(x, MidpointRounding.AwayFromZero);
        public static float Abs(float x) => Math.Abs(x);
        public static int Min(int a, int b) => Math.Min(a, b);
        public static float Min(float a, float b) => Math.Min(a, b);
        public static int Max(int a, int b) => Math.Max(a, b);
        public static float Max(float a, float b) => Math.Max(a, b);
        public static float Clamp(float n, float lo, float hi) => Min(hi, Max(lo, n));
        public static int Clamp(int n, int lo, int hi) => Min(hi, Max(lo, n));
    }
}
