using System;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>Small maths used everywhere. Same names and same numbers as in the browser version.</summary>
    public static class M
    {
        public const float TAU = Mathf.PI * 2f, PI = Mathf.PI;

        public static Vector3 V(float x, float y, float z)
        {
            return new Vector3(x, y, z);
        }

        public static float Clamp(float x, float a = 0f, float b = 1f)
        {
            return x < a ? a : x > b ? b : x;
        }

        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        /// <summary>Smooth step from 0 to 1 between a and b (a may be larger than b).</summary>
        public static float SS(float a, float b, float x)
        {
            float t = Clamp((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        /// <summary>Moves a towards b, the same way at any frame rate.</summary>
        public static float Damp(float a, float b, float k, float dt)
        {
            return Lerp(a, b, 1f - Mathf.Exp(-k * dt));
        }

        public static float Rad(float d)
        {
            return d * Mathf.Deg2Rad;
        }

        public static float Sin(float x)
        {
            return Mathf.Sin(x);
        }

        public static float Cos(float x)
        {
            return Mathf.Cos(x);
        }

        public static float Rnd()
        {
            return Mathf.Min(UnityEngine.Random.value, .999999f);
        }

        public static float Hypot(float a, float b)
        {
            return Mathf.Sqrt(a * a + b * b);
        }

        public static float Hypot(float a, float b, float c)
        {
            return Mathf.Sqrt(a * a + b * b + c * c);
        }

        static float S2L(float c)
        {
            return c <= .04045f ? c / 12.92f : Mathf.Pow((c + .055f) / 1.055f, 2.4f);
        }

        /// <summary>"#ffb43a" as linear light, times k.</summary>
        public static Vector3 Rgb(string hex, float k = 1f)
        {
            int n = Convert.ToInt32(hex.Substring(1), 16);
            return new Vector3(S2L((n >> 16 & 255) / 255f) * k, S2L((n >> 8 & 255) / 255f) * k, S2L((n & 255) / 255f) * k);
        }

        public static Color Ui(string hex, float a = 1f)
        {
            int n = Convert.ToInt32(hex.Substring(1), 16);
            return new Color((n >> 16 & 255) / 255f, (n >> 8 & 255) / 255f, (n & 255) / 255f, a);
        }

        public static float Hash2(int x, int y)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263;
                h = (h ^ (int)((uint)h >> 13)) * 1274126177;
                return (float)((uint)(h ^ (int)((uint)h >> 16)) / 4294967296.0);
            }
        }

        public static float Noise2(float x, float y)
        {
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
            float u = x - i, v = y - j, a = u * u * (3f - 2f * u), b = v * v * (3f - 2f * v);
            return Lerp(Lerp(Hash2(i, j), Hash2(i + 1, j), a), Lerp(Hash2(i, j + 1), Hash2(i + 1, j + 1), a), b);
        }

        /// <summary>Rotation about x, then y, then z (R = Rx * Ry * Rz), in radians.</summary>
        public static Quaternion XYZ(float x, float y, float z)
        {
            float c1 = Mathf.Cos(x / 2), c2 = Mathf.Cos(y / 2), c3 = Mathf.Cos(z / 2), s1 = Mathf.Sin(x / 2), s2 = Mathf.Sin(y / 2), s3 = Mathf.Sin(z / 2);
            return new Quaternion(s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 + s1 * s2 * c3, c1 * c2 * c3 - s1 * s2 * s3);
        }

        /// <summary>R = Ry * Rx * Rz, for heads.</summary>
        public static Quaternion YXZ(float x, float y, float z)
        {
            float c1 = Mathf.Cos(x / 2), c2 = Mathf.Cos(y / 2), c3 = Mathf.Cos(z / 2), s1 = Mathf.Sin(x / 2), s2 = Mathf.Sin(y / 2), s3 = Mathf.Sin(z / 2);
            return new Quaternion(s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3);
        }

        /// <summary>A placement: position, rotation (x, y, z in radians) and scale.</summary>
        public static Matrix4x4 At(float x = 0, float y = 0, float z = 0, float rx = 0, float ry = 0, float rz = 0, float s = 1f)
        {
            return Matrix4x4.TRS(new Vector3(x, y, z), XYZ(rx, ry, rz), new Vector3(s, s, s));
        }

        /// <summary>The same with a scale for every direction.</summary>
        public static Matrix4x4 At(float x, float y, float z, float rx, float ry, float rz, float sx, float sy, float sz)
        {
            return Matrix4x4.TRS(new Vector3(x, y, z), XYZ(rx, ry, rz), new Vector3(sx, sy, sz));
        }

        /// <summary>The game counts z towards the viewer, Unity away from him.</summary>
        public static Vector3 Flip(Vector3 v)
        {
            return new Vector3(v.x, v.y, -v.z);
        }
    }

    /// <summary>Random numbers that are the same every time.</summary>
    public class Rng
    {
        int s;

        public Rng(int seed)
        {
            s = seed;
        }

        public float F()
        {
            unchecked
            {
                s += 0x6D2B79F5;
                int t = (s ^ (int)((uint)s >> 15)) * (1 | s);
                t = (t + (t ^ (int)((uint)t >> 7)) * (61 | t)) ^ t;
                return Mathf.Min((float)((uint)(t ^ (int)((uint)t >> 14)) / 4294967296.0), .9999999f);
            }
        }

        public float R(float a, float b)
        {
            return a + (b - a) * F();
        }

        public int I(int n)
        {
            return Mathf.Min(n - 1, Mathf.FloorToInt(F() * n));
        }
    }
}
