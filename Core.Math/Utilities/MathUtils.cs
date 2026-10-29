namespace Core.Math.Utilities
{
    public static class MathUtils
    {
        public const float Epsilon = 1e-6f;
        public const float PI = 3.14159274f;
        public const float TwoPI = PI * 2f;
        public const float PIOver2 = PI / 2f;
        public const float PIOver4 = PI / 4f;
        public const float PIOver8 = PI / 8f;

        public const float DegToRad = 0.0174532924f;
        private const float RadToDeg = 57.2957795f;

        public static float DegreesToRadians(float degrees)
        {
            return degrees * DegToRad;
        }
        public static float RadiansToDegrees(float radians)
        {
            return radians * RadToDeg;
        }

        public static float Min(float a, float b) => a < b ? a : b;
        public static int Min(int a, int b) => a < b ? a : b;
        public static uint Min(uint a, uint b) => a < b ? a : b;
        public static float Max(float a, float b) => a > b ? a : b;
        public static int Max(int a, int b) => a > b ? a : b;
        public static uint Max(uint a, uint b) => a > b ? a : b;
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) 
                return min;

            if (value > max) 
                return max;

            return value;
        }
        public static byte Clamp(byte value, byte min, byte max)
        {
            if (value < min)
                return min;

            if (value > max)
                return max;

            return value;
        }
        public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp(t, 0f, 1f);
        public static float InverseLerp(float a, float b, float value) => (b - a) != 0 ? Clamp((value - a) / (b - a), 0f, 1f) : 0f;
        public static float SmoothStep(float min, float max, float value)
        {
            float t = Clamp((value - min) / (max - min), 0f, 1f);

            return t * t * (3f - 2f * t);
        }
        public static float CopySign(float magnitude, float sign)
        {
            float absMagnitude = Abs(magnitude);

            return sign >= 0 ? absMagnitude : -absMagnitude;
        }

        public static float Sin(float angle) => MathF.Sin(angle);
        public static float Cos(float angle) => MathF.Cos(angle);
        public static float Tan(float angle) => MathF.Tan(angle);
        public static float Acos(float value) => MathF.Acos(value);
        public static float Asin(float value) => MathF.Asin(value);
        public static float Atan(float value) => MathF.Atan(value);
        public static float Atan2(float y, float x) => MathF.Atan2(y, x);
        public static float Sign(float value) => MathF.Sign(value);
        public static float Sqrt(float value) => MathF.Sqrt(value);
        public static float Pow(float value, float power) => MathF.Pow(value, power);
        public static float Abs(float value) => MathF.Abs(value);
        public static float Floor(float value) => MathF.Floor(value);
        public static float Log(float value) => (float)MathF.Log(value);
        public static float Log(float value, float basis) => (float)MathF.Log(value, basis);
        public static float Ceiling(float value) => MathF.Ceiling(value);
        public static float Round(float value) => MathF.Round(value);
    }
}