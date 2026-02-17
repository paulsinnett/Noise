using UnityEngine;
using Unity.Mathematics;
using Random = Unity.Mathematics.Random;
using UnityEditor;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;

namespace Noise
{
    public class Unity
    {
        public static float Original(float2 uv)
        {
            return Mathf.PerlinNoise(uv.x, uv.y);
        }

        public static float Denormalised(float2 uv)
        {
            return Mathf.PerlinNoise(uv.x, uv.y) * 1.483f - 0.69f;
        }

        public static float MathSimplex(float2 uv)
        {
            return noise.snoise(uv) * 0.5f + 0.5f;
        }

        public static float MathOriginal(float2 uv)
        {
            return noise.cnoise(uv) * 0.5f + 0.5f;
        }
    }
    namespace Perlin
    {
        class Original
        {
            // https://mrl.cs.nyu.edu/~perlin/doc/oscar.html#noise

            private const int B = 0x100;
            private const int BM = 0xff;

            private const int N = 0x1000;
            private const int NP = 12;   // 2^N
            private const int NM = 0xfff;

            static int [] p = new int[B + B + 2];
            static float3 [] g3 = new float3[B + B + 2];
            static float2 [] g2 = new float2[B + B + 2];
            static float [] g1 = new float[B + B + 2];

            static float s_curve(float t)
            {
                return t * t * (3f - 2f * t);
            }

            static float lerp(float t, float a, float b)
            {
                return a + t * (b - a);
            }

            static float setup(float vec, out int b0, out int b1, out float r0, out float r1)
            {
                float t = vec + N;
                b0 = ((int)t) & BM;
                b1 = (b0 + 1) & BM;
                r0 = t - (int)t;
                r1 = r0 - 1f;
                return t;
            }

            float noise1(float arg)
            {
                int bx0, bx1;
                float rx0, rx1, sx, t, u, v, vec;

                vec = arg;

                t = setup(vec, out bx0, out bx1, out rx0, out rx1);

                sx = s_curve(rx0);

                u = rx0 * g1[p[bx0]];
                v = rx1 * g1[p[bx1]];

                return lerp(sx, u, v);
            }

            public static float Noise2D(float2 uv)
            {
                return noise2(uv) * 0.5f + 0.5f;
            }

            static float noise2(float2 vec)
            {
                int bx0, bx1, by0, by1, b00, b10, b01, b11;
                float rx0, rx1, ry0, ry1, sx, sy, a, b, t, u, v;
                float2 q = new float2();
                int i, j;

                t = setup(vec.x, out bx0, out bx1, out rx0, out rx1);
                t = setup(vec.y, out by0, out by1, out ry0, out ry1);

                i = p[bx0];
                j = p[bx1];

                b00 = p[i + by0];
                b10 = p[j + by0];
                b01 = p[i + by1];
                b11 = p[j + by1];

                sx = s_curve(rx0);
                sy = s_curve(ry0);

                float at2(float rx, float ry) => rx * q.x + ry * q.y;

                q = g2[b00];
                u = at2(rx0, ry0);
                q = g2[b10];
                v = at2(rx1, ry0);
                a = lerp(sx, u, v);

                q = g2[b01];
                u = at2(rx0, ry1);
                q = g2[b11];
                v = at2(rx1, ry1);
                b = lerp(sx, u, v);

                return lerp(sy, a, b);
            }

            float noise3(float3 vec)
            {
                int bx0, bx1, by0, by1, bz0, bz1, b00, b10, b01, b11;
                float rx0, rx1, ry0, ry1, rz0, rz1, sy, sz, a, b, c, d, t, u, v;
                float3 q = new float3();
                int i, j;

                setup(vec.x, out bx0, out bx1, out rx0, out rx1);
                setup(vec.y, out by0, out by1, out ry0, out ry1);
                setup(vec.z, out bz0, out bz1, out rz0, out rz1);

                i = p[bx0];
                j = p[bx1];

                b00 = p[i + by0];
                b10 = p[j + by0];
                b01 = p[i + by1];
                b11 = p[j + by1];

                t = s_curve(rx0);
                sy = s_curve(ry0);
                sz = s_curve(rz0);

                float at3(float rx, float ry, float rz) => rx * q.x + ry * q.y + rz * q.z;

                q = g3[b00 + bz0];
                u = at3(rx0, ry0, rz0);
                q = g3[b10 + bz0];
                v = at3(rx1, ry0, rz0);
                a = lerp(t, u, v);

                q = g3[b01 + bz0];
                u = at3(rx0, ry1, rz0);
                q = g3[b11 + bz0];
                v = at3(rx1, ry1, rz0);
                b = lerp(t, u, v);

                c = lerp(sy, a, b);

                q = g3[b00 + bz1];
                u = at3(rx0, ry0, rz1);
                q = g3[b10 + bz1];
                v = at3(rx1, ry0, rz1);
                a = lerp(t, u, v);

                q = g3[b01 + bz1];
                u = at3(rx0, ry1, rz1);
                q = g3[b11 + bz1];
                v = at3(rx1, ry1, rz1);
                b = lerp(t, u, v);

                d = lerp(sy, a, b);

                return lerp(sz, c, d);
            }

            static Random randomiser = new (1);

            static int random()
            {
                int RAND_MAX = 0x7FFF;
                int r = (int)(randomiser.NextUInt() & RAND_MAX);
                return r;
            }

            static float random(float range)
            {
                return (float)((random() % (int)range + range) - range) / range;
            }

            static Original()
            {
                int i, j, k;

                UnityEngine.Debug.Log("Initializing Perlin Original noise tables");

                for (i = 0; i < B; i++)
                {
                    p[i] = i;
                    g1[i] = random(B);
                    g2[i] = math.normalize(new float2(random(B), random(B)));
                    g3[i] = math.normalize(new float3(random(B), random(B), random(B)));
                }

                while (--i >= 0)
                {
                    k = p[i];
                    p[i] = p[j = random() % B];
                    p[j] = k;
                }

                for (i = 0; i < B + 2; i++)
                {
                    p[B + i] = p[i];
                    g1[B + i] = g1[i];
                    g2[B + i] = g2[i];
                    g3[B + i] = g3[i];
                }
            }
        }

        class Improved
        {

            // public static float Improved3D(float3 uvw)
            // {
            //     return ImprovedNoise(uvw.x, uvw.y, uvw.z);
            // }

            public static float Improved2D(float2 uv)
            {
                return ImprovedNoise(uv.x, uv.y);
            }

            public static float ReferenceNormalized(float2 uv)
            {
                return (ImprovedNoise(uv.x, uv.y) + 1) * 0.5f;
            }


            // Converted to C Sharp from the Java reference code at:
            // https://mrl.cs.nyu.edu/~perlin/noise/

            private static readonly int[] permutation =
            {
                151, 160, 137, 91, 90, 15, 131, 13, 201, 95, 96, 53, 194, 233,
                7, 225, 140, 36, 103, 30, 69, 142, 8, 99, 37, 240, 21, 10, 23,
                190, 6, 148, 247, 120, 234, 75, 0, 26, 197, 62, 94, 252, 219,
                203, 117, 35, 11, 32, 57, 177, 33, 88, 237, 149, 56, 87, 174,
                20, 125, 136, 171, 168, 68, 175, 74, 165, 71, 134, 139, 48, 27,
                166, 77, 146, 158, 231, 83, 111, 229, 122, 60, 211, 133, 230,
                220, 105, 92, 41, 55, 46, 245, 40, 244, 102, 143, 54, 65, 25,
                63, 161, 1, 216, 80, 73, 209, 76, 132, 187, 208, 89, 18, 169,
                200, 196, 135, 130, 116, 188, 159, 86, 164, 100, 109, 198, 173,
                186, 3, 64, 52, 217, 226, 250, 124, 123, 5, 202, 38, 147, 118,
                126, 255, 82, 85, 212, 207, 206, 59, 227, 47, 16, 58, 17, 182,
                189, 28, 42, 223, 183, 170, 213, 119, 248, 152, 2, 44, 154, 163,
                70, 221, 153, 101, 155, 167, 43, 172, 9, 129, 22, 39, 253, 19,
                98, 108, 110, 79, 113, 224, 232, 178, 185, 112, 104, 218, 246,
                97, 228, 251, 34, 242, 193, 238, 210, 144, 12, 191, 179, 162,
                241, 81, 51, 145, 235, 249, 14, 239, 107, 49, 192, 214, 31, 181,
                199, 106, 157, 184, 84, 204, 176, 115, 121, 50, 45, 127, 4, 150,
                254, 138, 236, 205, 93, 222, 114, 67, 29, 24, 72, 243, 141, 128,
                195, 78, 66, 215, 61, 156, 180
            };

            private static int[] p;

            static Improved()
            {
                p = new int[512];
                for (int i = 0; i < 256; i++)
                {
                    p[256 + i] = p[i] = permutation[i];
                }
            }

            public static float ImprovedNoise(float x, float y, float z)
            {
                // FIND UNIT CUBE THAT CONTAINS POINT.
                x = math.modf(x, out float xf);
                int X = (int)xf & 255;
                y = math.modf(y, out float yf);
                int Y = (int)yf & 255;
                z = math.modf(z, out float zf);
                int Z = (int)zf & 255;

                // COMPUTE FADE CURVES FOR EACH OF X,Y,Z.
                float u = fade(x);
                float v = fade(y);
                float w = fade(z);

                // HASH COORDINATES OF THE 8 CUBE CORNERS,
                int A = p[X] + Y;
                int AA = p[A] + Z;
                int AB = p[A + 1] + Z;
                int B = p[X + 1] + Y;
                int BA = p[B] + Z;
                int BB = p[B + 1] + Z;

                // AND ADD BLENDED RESULTS FROM 8 CORNERS OF CUBE
                float g1 = grad(p[AA], x, y, z);
                float g2 = grad(p[BA], x - 1, y, z);
                float nu1 = lerp(u, g1, g2);
                float g3 = grad(p[AB], x, y - 1, z);
                float g4 = grad(p[BB], x - 1, y - 1, z);
                float nu2 = lerp(u, g3, g4);
                float v1 = lerp(v, nu1, nu2);
                g1 = grad(p[AA + 1], x, y, z - 1);
                g2 = grad(p[BA + 1], x - 1, y, z - 1);
                nu1 = lerp(u, g1, g2);
                g3 = grad(p[AB + 1], x, y - 1, z - 1);
                g4 = grad(p[BB + 1], x - 1, y - 1, z - 1);
                nu2 = lerp(u, g3, g4);
                float v2 = lerp(v, nu1, nu2);

                return lerp(w, v1, v2);
            }

            public static float ImprovedNoise(float x, float y)
            {
                // FIND UNIT SQUARE THAT CONTAINS POINT.
                x = math.modf(x, out float xf);
                int X = (int)xf & 255;
                y = math.modf(y, out float yf);
                int Y = (int)yf & 255;

                // COMPUTE FADE CURVES FOR EACH OF X,Y.
                float u = fade(x);
                float v = fade(y);

                // HASH COORDINATES OF THE 4 SQUARE CORNERS,
                int A = p[X] + Y;
                int AA = p[A];
                int AB = p[A + 1];
                int B = p[X + 1] + Y;
                int BA = p[B];
                int BB = p[B + 1];

                // AND ADD BLENDED RESULTS FROM 4 CORNERS OF SQUARE
                float g1 = grad(p[AA], x, y);
                float g2 = grad(p[BA], x - 1, y);
                g1 = lerp(u, g1, g2);
                g2 = grad(p[AB], x, y - 1);
                float g3 = grad(p[BB], x - 1, y - 1);
                g2 = lerp(u, g2, g3);
                return lerp(v, g1, g2);
            }

            static public void DebugGrads(float2 uv)
            {
                // FIND UNIT SQUARE THAT CONTAINS POINT.
                float x = uv.x;
                float y = uv.y;
                x = math.modf(x, out float xf);
                int X = (int)xf & 255;
                y = math.modf(y, out float yf);
                int Y = (int)yf & 255;

                int A = p[X] + Y;
                int AA = p[A];
                int AB = p[A + 1];
                int B = p[X + 1] + Y;
                int BA = p[B];
                int BB = p[B + 1];

                if (Mathf.Abs(grad(p[AA], x, y)) > 1f ||
                    Mathf.Abs(grad(p[BA], x - 1, y)) > 1f ||
                    Mathf.Abs(grad(p[AB], x, y - 1)) > 1f ||
                    Mathf.Abs(grad(p[BB], x - 1, y - 1)) > 1f)
                {
                    UnityEngine.Debug.Log($"Grads at uv=({uv.x}, {uv.y}):");
                    UnityEngine.Debug.Log($"  AA {AA} BA {BA} AB {AB} BB {BB}");
                    DebugGrad(p[AA], x, y);
                    DebugGrad(p[BA], x - 1, y);
                    DebugGrad(p[AB], x, y - 1);
                    DebugGrad(p[BB], x - 1, y - 1);
                }
            }

            static public bool DebugGrads3D(float3 uvw)
            {
                // FIND UNIT CUBE THAT CONTAINS POINT.
                float x = uvw.x;
                float y = uvw.y;
                float z = uvw.z;
                x = math.modf(x, out float xf);
                int X = (int)xf & 255;
                y = math.modf(y, out float yf);
                int Y = (int)yf & 255;
                z = math.modf(z, out float zf);
                int Z = (int)zf & 255;

                int A = p[X] + Y;
                int AA = p[A] + Z;
                int AB = p[A + 1] + Z;
                int B = p[X + 1] + Y;
                int BA = p[B] + Z;
                int BB = p[B + 1] + Z;

                if (Mathf.Abs(grad(p[AA], x, y, z)) > 1f ||
                    Mathf.Abs(grad(p[BA], x - 1, y, z)) > 1f ||
                    Mathf.Abs(grad(p[AB], x, y - 1, z)) > 1f ||
                    Mathf.Abs(grad(p[BB], x - 1, y - 1, z)) > 1f ||
                    Mathf.Abs(grad(p[AA + 1], x, y, z - 1)) > 1f ||
                    Mathf.Abs(grad(p[BA + 1], x - 1, y, z - 1)) > 1f ||
                    Mathf.Abs(grad(p[AB + 1], x, y - 1, z - 1)) > 1f ||
                    Mathf.Abs(grad(p[BB + 1], x - 1, y - 1, z - 1)) > 1f)
                {
                    UnityEngine.Debug.Log($"Grads at uvw=({uvw.x}, {uvw.y}, {uvw.z}):");
                    UnityEngine.Debug.Log($"  AA {AA} BA {BA} AB {AB} BB {BB} AA+1 {AA + 1} BA+1 {BA + 1} AB+1 {AB + 1} BB+1 {BB + 1}");
                    DebugGrad(p[AA], x, y, z);
                    DebugGrad(p[BA], x - 1, y, z);
                    DebugGrad(p[AB], x, y - 1, z);
                    DebugGrad(p[BB], x - 1, y - 1, z);
                    DebugGrad(p[AA + 1], x, y, z - 1);
                    DebugGrad(p[BA + 1], x - 1, y, z - 1);
                    DebugGrad(p[AB + 1], x, y - 1, z - 1);
                    DebugGrad(p[BB + 1], x - 1, y - 1, z - 1);
                    return true;
                }
                return false;
            }

            static private float fade(float t)
            {
                float t3 = t * t * t;
                float t4 = t3 * t;
                float t5 = t4 * t;
                return 6 * t5 - 15 * t4 + 10 * t3;
            }

            static private float lerp(float t, float a, float b) { return a + t * (b - a); }

            static private void DebugGrad(int hash, float x, float y, float z)
            {
                int h = hash & 15;
                UnityEngine.Debug.Log($" hash {h} x = {x} y = {y} z = {z}");
                switch (h)
                {
                    case 0:
                        UnityEngine.Debug.Log($" gradient = (x + y) = {x + y}");
                        break;
                    case 1:
                        UnityEngine.Debug.Log($" gradient = (-x + y) = {-x + y}");
                        break;
                    case 2:
                        UnityEngine.Debug.Log($" gradient = (x - y) = {x - y}");
                        break;
                    case 3:
                        UnityEngine.Debug.Log($" gradient = (-x - y) = {-x - y}");
                        break;
                    case 4:
                        UnityEngine.Debug.Log($" gradient = (x + z) = {x + z}");
                        break;
                    case 5:
                        UnityEngine.Debug.Log($" gradient = (-x + z) = {-x + z}");
                        break;
                    case 6:
                        UnityEngine.Debug.Log($" gradient = (x - z) = {x - z}");
                        break;
                    case 7:
                        UnityEngine.Debug.Log($" gradient = (-x - z) = {-x - z}");
                        break;
                    case 8:
                        UnityEngine.Debug.Log($" gradient = (y + z) = {y + z}");
                        break;
                    case 9:
                        UnityEngine.Debug.Log($" gradient = (-y + z) = {-y + z}");
                        break;
                    case 10:
                        UnityEngine.Debug.Log($" gradient = (y - z) = {y - z}");
                        break;
                    case 11:
                        UnityEngine.Debug.Log($" gradient = (-y - z) = {-y - z}");
                        break;
                    case 12:
                        UnityEngine.Debug.Log($" gradient = y + x = {y + x}");
                        break;
                    case 13:
                        UnityEngine.Debug.Log($" gradient = (-y + z) = {-y + z}");
                        break;
                    case 14:
                        UnityEngine.Debug.Log($" gradient = y - x = {y - x}");
                        break;
                    case 15:
                        UnityEngine.Debug.Log($" gradient = (-y - z) = {-y - z}");
                        break;
                }
            }

            static private float grad(int hash, float x, float y, float z)
            {
                // CONVERT LO 4 BITS OF HASH CODE INTO 12 GRADIENT DIRECTIONS.
                int h = hash & 15;
                float u = h < 8 ? x : y;
                float v = h < 4 ? y : h == 12 || h == 14 ? x : z;
                return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
            }

            static private void DebugGrad(int hash, float x, float y)
            {
                int h = hash & 15;
                UnityEngine.Debug.Log($" hash {h} x = {x} y = {y}");
                UnityEngine.Debug.Log($" check grad = {grad(hash, x, y)}");
            }

            const float sector = math.TAU / 256f;

            static private float grad(int hash, float x, float y)
            {
                // CONVERT LO 4 BITS OF HASH CODE INTO 12 GRADIENT DIRECTIONS.
                int h = hash & 15;
                float u = h < 8 ? x : y;
                float v = h < 4 ? y : h == 12 || h == 14 ? x : 0;
                return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
            }

            public static float Simplex(float2 uv)
            {
                // Not sure why a different scaling is needed here, usually these
                // functions return within the range -1 to 1. This one seems to
                // return values in the range -0.33 to +0.33
                return SimplexNoise(uv.x, uv.y, 0f) * 1.5f + 0.5f;
            }

            // Converted from the Java reference code in the patent.
            static int i, j, k;
            static int[] A = new int[] { 0, 0, 0 };
            static float u, v, w;

            static float SimplexNoise(float x, float y, float z)
            {
                float s = (x + y + z) / 3f;
                i = Mathf.FloorToInt(x + s);
                j = Mathf.FloorToInt(y + s);
                k = Mathf.FloorToInt(z + s);
                s = (i + j + k) / 6f;
                u = x - i + s;
                v = y - j + s;
                w = z - k + s;
                A[0] = A[1] = A[2] = 0;
                int hi = u >= w ? u >= v ? 0 : 1 : v >= w ? 1 : 2;
                int lo = u < w ? u < v ? 0 : 1 : v < w ? 1 : 2;
                // There appears to be a typo "- K(0)" in the reference
                return K(hi) + K(3 - hi - lo) + K(lo) + K(0);
            }
            static float K(int a)
            {
                float s = (A[0] + A[1] + A[2]) / 6f;
                float x = u - A[0] + s;
                float y = v - A[1] + s;
                float z = w - A[2] + s;
                float t = 0.6f - x * x - y * y - z * z;
                int h = shuffle(i + A[0], j + A[1], k + A[2]);
                A[a]++;
                if (t < 0)
                    return 0;
                int b5 = h >> 5 & 1;
                int b4 = h >> 4 & 1;
                int b3 = h >> 3 & 1;
                int b2 = h >> 2 & 1;
                int b = h & 3;
                float p = b == 1 ? x : b == 2 ? y : z;
                float q = b == 1 ? y : b == 2 ? z : x;
                float r = b == 1 ? z : b == 2 ? x : y;
                p = b5 == b3 ? -p : p;
                q = b5 == b4 ? -q : q;
                r = b5 != (b4 ^ b3) ? -r : r;
                t *= t;
                return 8 * t * t * (p + (b == 0 ? q + r : b2 == 0 ? q : r));
            }
            static int shuffle(int i, int j, int k)
            {
                return
                    b(i, j, k, 0) +
                    b(j, k, i, 1) +
                    b(k, i, j, 2) +
                    b(i, j, k, 3) +
                    b(j, k, i, 4) +
                    b(k, i, j, 5) +
                    b(i, j, k, 6) +
                    b(j, k, i, 7);
            }
            static int b(int i, int j, int k, int B)
            {
                return TN[b(i, B) << 2 | b(j, B) << 1 | b(k, B)];
            }
            static int b(int N, int B) { return N >> B & 1; }

            // There is another typo in the reference here, the last value is written as Ox2a
            static int[] TN = { 0x15, 0x38, 0x32, 0x2c, 0x0d, 0x13, 0x07, 0x2a };
        }
    }

    public static class Generate
    {
        const int size = 4096;
        const float scale = 256;
        delegate float Function(float2 uv);

        [MenuItem("Noise/Generate Unity Perlin Noise")]
        private static void GenerateUnityPerlinNoise()
        {
            GenerateNoiseTexture(scale, Unity.Original, "UnityPerlinNoise");
        }

        [MenuItem("Noise/Generate Unity Simplex Noise")]
        private static void GenerateUnitySimplexNoise()
        {
            GenerateNoiseTexture(scale, Unity.MathSimplex, "UnitySimplexNoise");
        }

        [MenuItem("Noise/Generate Unity Math Perlin Noise")]
        private static void GenerateUnityMathPerlinNoise()
        {
            GenerateNoiseTexture(scale, Unity.MathOriginal, "UnityMathOriginalNoise");
        }

        [MenuItem("Noise/Generate Perlin Original Noise2D")]
        private static void GeneratePerlinOriginalNoise2D()
        {
            GenerateNoiseTexture(scale, Perlin.Original.Noise2D, "PerlinOriginalNoise2D");
        }

        [MenuItem("Noise/Generate Perlin Improved Noise2D")]
        private static void GeneratePerlinImprovedNoise2D()
        {
            GenerateNoiseTexture(scale, Perlin.Improved.ReferenceNormalized, "PerlinImprovedNoise2D");
        }

        [MenuItem("Noise/Generate Perlin Simplex Noise")]
        private static void GeneratePerlinSimplexNoise()
        {
            GenerateNoiseTexture(scale, Perlin.Improved.Simplex, "PerlinSimplexNoise");
        }

        private static void GenerateNoiseTexture(float scale, Function method, string name)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            Texture2D texture = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size * scale;
                    float v = (float)y / size * scale;
                    float value = method(new float2(u, v));
                    texture.SetPixel(x, y, new Color(value, value, value));
                }
            }
            texture.Apply();
            byte[] bytes = texture.EncodeToPNG();
            System.IO.File.WriteAllBytes(Path.Combine(Application.persistentDataPath, $"{name}.png"), bytes);
            UnityEngine.Debug.Log($"Generated {name} in {stopwatch.ElapsedMilliseconds} ms");
        }

        [MenuItem("Noise/Test Values")]
        private static void TestValues()
        {
            float3[] uvws = new float3[]
            {
                new float3(0f, 0f, 0.05f),
                new float3(0f, 1f, 0.05f),
                new float3(0f, 2f, 0.05f),
                new float3(0f, 3f, 0.05f),
            };

            StringBuilder console = new StringBuilder();
            foreach (var uvw in uvws)
            {
                console.AppendLine($"Mathf.PerlinNoise({uvw.x}f, {uvw.y}f) = {Mathf.PerlinNoise(uvw.x, uvw.y)}f");
            }
            UnityEngine.Debug.Log(console.ToString());
        }

        [MenuItem("Noise/Calculate Stats (Unity)")]
        private static void CalculateStatsUnity()
        {
            CalculateUnityStats("Mathf.PerlinNoise", Unity.Original);
        }

        [MenuItem("Noise/Calculate Stats (Perlin original)")]
        private static void CalculateStatsPerlinOriginal()
        {
            CalculateUnityStats("Reference implementation", Perlin.Original.Noise2D);
        }

        [MenuItem("Noise/Calculate Stats (Perlin improved)")]
        private static void CalculateStatsPerlinImproved()
        {
            CalculateUnityStats("Reference implementation", Perlin.Improved.Improved2D);
        }

        [MenuItem("Noise/Calculate Stats (Perlin normalised)")]
        private static void CalculateStatsPerlinNormalised()
        {
            CalculateUnityStats("Reference implementation normalized", Perlin.Improved.ReferenceNormalized);
        }

        [MenuItem("Noise/Calculate Stats (Unity de-normalised)")]
        private static void CalculateStatsPerlinDeNormalised()
        {
            CalculateUnityStats("Mathf.PerlinNoise * 1.483f - 0.69f", Unity.Denormalised);
        }

        [MenuItem("Noise/Find Maximum Value 2D")]
        private static void FindMaxValue2D()
        {
            for (int y = 0; y < scale; y++)
            {
                for (int x = 0; x < scale; x++)
                {
                    float u = (float)x + 0.5f;
                    float v = (float)y + 0.518508155107934f;
                    float value = Perlin.Improved.ImprovedNoise(u, v);
                    if (Mathf.Abs(value) > 1f)
                    {
                        UnityEngine.Debug.Log($"Found max {value} at {u}, {v}");
                        //Perlin.DebugGrads(new float2(u, v));
                    }
                }
            }
        }

        [MenuItem("Noise/Find Maximum Value 3D")]
        private static void FindMaxValue3D()
        {
            for (int y = 0; y < scale + 1; y++)
            {
                for (int x = 0; x < scale + 1; x++)
                {
                    for (int z = 0; z < scale + 1; z++)
                    {
                        float u = (float)x + 0.5f;
                        float v = (float)y + 0.355256698812100f;
                        float w = (float)z + 0.481492205859573f;
                        float value = Perlin.Improved.ImprovedNoise(u, v, w);
                        if (Mathf.Abs(value) > 1f)
                        {
                            UnityEngine.Debug.Log($"Found max {value} at {u}, {v}, {w}");
                            Perlin.Improved.DebugGrads3D(new float3(u, v, w));
                        }
                    }
                }
            }
        }

        private static void CalculateUnityStats(string name, Function method)
        {
            List<float> values = new List<float>();
            float sum = 0f;
            int samples = 0;
            float max = -1;
            float min = 1;
            int count_above_point5 = 0;
            int count_below_point5 = 0;
            int count_above_0 = 0;
            int count_below_0 = 0;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size * scale;
                    float v = (float)y / size * scale;
                    float2 uv = new float2(u, v);
                    float p = method(uv);
                    values.Add(p);
                    sum += p;
                    samples++;
                    min = math.min(min, p);
                    max = math.max(max, p);
                    if (p > 0.5f) count_above_point5++;
                    if (p < 0.5f) count_below_point5++;
                    if (p > 0f) count_above_0++;
                    if (p < 0f) count_below_0++;
                }
            }
            float mean = sum / samples;
            float variance = 0f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size * scale;
                    float v = (float)y / size * scale;
                    float2 uv = new float2(u, v);
                    float p = method(uv);
                    float difference = p - mean;
                    variance += difference * difference / samples;
                }
            }
            float stddev = math.sqrt(variance);
            values.Sort();
            float median = values[samples / 2];
            UnityEngine.Debug.Log($"samples = {samples}, mean = {mean}, stddev = {stddev}, min = {min}, max = {max}, median = {median}, > 0.5 = {count_above_point5}, < -0.5 = {count_below_point5}, > 0 = {count_above_0}, < 0 = {count_below_0}");
        }
    }
}
