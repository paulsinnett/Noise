using UnityEngine;
using Unity.Mathematics;
using UnityEditor;
using System.IO;

namespace Noise
{
    public class Unity
    {
        public static float Original(float2 uv)
        {
            return Mathf.PerlinNoise(uv.x, uv.y);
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
    public class Perlin
    {
        public static float Improved3D(float2 uv)
        {
            return ImprovedNoise(uv.x, uv.y, 0) * 0.5f + 0.5f;
        }

        public static float Improved2D(float2 uv)
        {
            return ImprovedNoise(uv.x, uv.y) * 0.5f + 0.5f;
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

        static Perlin()
        {
            p = new int[512];
            for (int i = 0; i < 256; i++)
            {
                p[256 + i] = p[i] = permutation[i];
            }
        }

        static float ImprovedNoise(float x, float y, float z)
        {
            // FIND UNIT CUBE THAT CONTAINS POINT.
            int X = Mathf.FloorToInt(x) & 255;
            int Y = Mathf.FloorToInt(y) & 255;
            int Z = Mathf.FloorToInt(z) & 255;

            // FIND RELATIVE X,Y,Z OF POINT IN CUBE.
            x = x - X;
            y = y - Y;
            z = z - Z;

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

        static float ImprovedNoise(float x, float y)
        {
            // FIND UNIT SQUARE THAT CONTAINS POINT.
            //int X = Mathf.FloorToInt(x) & 255;
            //int Y = Mathf.FloorToInt(y) & 255;

            x = math.modf(x, out float xf);
            int X = (int)xf & 255;
            y = math.modf(y, out float yf);
            int Y = (int)yf & 255;
            // FIND RELATIVE X,Y OF POINT IN SQUARE.
            //x = 0; //x - X;
            //y = 0; //y - Y;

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

        static private float fade(float t)
        {
            float t3 = t * t * t;
            float t4 = t3 * t;
            float t5 = t4 * t;
            return 6 * t5 - 15 * t4 + 10 * t3;
        }

        static private float lerp(float t, float a, float b) { return a + t * (b - a); }

        static private float grad(int hash, float x, float y, float z)
        {
            // CONVERT LO 4 BITS OF HASH CODE INTO 12 GRADIENT DIRECTIONS.
            int h = hash & 15;
            float u = h < 8 ? x : y;
            float v = h < 4 ? y : h == 12 || h == 14 ? x : z;
            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }

        const float sector = math.TAU / 256f;

        static private float grad(int hash, float x, float y)
        {
            // CONVERT LO 3 BITS OF HASH CODE INTO 8 GRADIENT DIRECTIONS.
            int h = hash & 7;
            switch (h)
            {
                case 0: return x + y;
                case 1: return -x + y;
                case 2: return x - y;
                case 3: return -x - y;
                case 4: return x;
                case 5: return -x;
                case 6: return y;
                default: return -y;
            }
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

        [MenuItem("Noise/Generate Perlin Improved Noise2D")]
        private static void GeneratePerlinImprovedNoise2D()
        {
            GenerateNoiseTexture(scale, Perlin.Improved2D, "PerlinImprovedNoise2D");
        }

        [MenuItem("Noise/Generate Perlin Improved Noise3D")]
        private static void GeneratePerlinImprovedNoise3D()
        {
            GenerateNoiseTexture(scale, Perlin.Improved3D, "PerlinImprovedNoise3D");
        }

        [MenuItem("Noise/Generate Perlin Simplex Noise")]
        private static void GeneratePerlinSimplexNoise()
        {
            GenerateNoiseTexture(scale, Perlin.Simplex, "PerlinSimplexNoise");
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
            Debug.Log($"Generated {name} in {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
