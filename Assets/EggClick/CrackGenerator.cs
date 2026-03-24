using UnityEngine;

public static class CrackGenerator
{
    public static Texture2D[] GenerateCrackTextures(int width, int height, int stages)
    {
        Texture2D[] textures = new Texture2D[stages];

        for (int stage = 0; stage < stages; stage++)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);

            // Trong suot
            Color[] clear = new Color[width * height];
            for (int i = 0; i < clear.Length; i++)
                clear[i] = Color.clear;
            tex.SetPixels(clear);

            // Ve vet nut cho tung giai doan
            int numCracks = (stage + 1) * 2;  // 2, 4, 6, 8, 10 vet nut
            int seed = stage * 100;

            Random.State oldState = Random.state;
            Random.InitState(seed);

            for (int c = 0; c < numCracks; c++)
            {
                DrawCrackLine(tex, width, height, stage);
            }

            // Giai doan 3+: them manh vo nho
            if (stage >= 2)
            {
                int chips = (stage - 1) * 3;
                for (int ch = 0; ch < chips; ch++)
                {
                    DrawChip(tex, width, height);
                }
            }

            // Giai doan 4 (cuoi): them nhieu vet lon
            if (stage >= 3)
            {
                for (int b = 0; b < 4; b++)
                {
                    DrawBigCrack(tex, width, height);
                }
            }

            if (stage >= 4)
            {
                for (int b = 0; b < 6; b++)
                {
                    DrawBigCrack(tex, width, height);
                }
                // Them vung toi
                DrawDarkZone(tex, width, height);
            }

            Random.state = oldState;

            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            textures[stage] = tex;
        }

        return textures;
    }

    private static void DrawCrackLine(Texture2D tex, int w, int h, int stage)
    {
        // Bat dau tu gan trung tam
        float startX = w * Random.Range(0.3f, 0.7f);
        float startY = h * Random.Range(0.3f, 0.7f);

        float x = startX;
        float y = startY;

        int length = 15 + stage * 12 + Random.Range(0, 20);
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        Color crackColor = new Color(0.15f, 0.12f, 0.1f, 0.7f + stage * 0.06f);
        Color edgeColor = new Color(0.3f, 0.25f, 0.2f, 0.4f + stage * 0.05f);
        int thickness = 1 + stage / 2;

        for (int i = 0; i < length; i++)
        {
            // Ve diem chinh
            for (int t = -thickness; t <= thickness; t++)
            {
                int px = Mathf.Clamp((int)x + t, 0, w - 1);
                int py = Mathf.Clamp((int)y, 0, h - 1);

                if (t == -thickness || t == thickness)
                    BlendPixel(tex, px, py, edgeColor);
                else
                    BlendPixel(tex, px, py, crackColor);
            }

            // Di chuyen theo huong + nhieu
            angle += Random.Range(-0.5f, 0.5f);
            x += Mathf.Cos(angle) * 2f;
            y += Mathf.Sin(angle) * 2f;

            // Phan nhanh
            if (Random.value < 0.15f && stage >= 1)
            {
                DrawBranch(tex, w, h, x, y, angle + Random.Range(-1f, 1f), 5 + stage * 3, crackColor);
            }
        }
    }

    private static void DrawBranch(Texture2D tex, int w, int h, float startX, float startY,
        float angle, int length, Color color)
    {
        float x = startX;
        float y = startY;
        Color branchColor = new Color(color.r, color.g, color.b, color.a * 0.7f);

        for (int i = 0; i < length; i++)
        {
            int px = Mathf.Clamp((int)x, 0, w - 1);
            int py = Mathf.Clamp((int)y, 0, h - 1);
            BlendPixel(tex, px, py, branchColor);

            angle += Random.Range(-0.6f, 0.6f);
            x += Mathf.Cos(angle) * 1.5f;
            y += Mathf.Sin(angle) * 1.5f;
        }
    }

    private static void DrawChip(Texture2D tex, int w, int h)
    {
        int cx = (int)(w * Random.Range(0.25f, 0.75f));
        int cy = (int)(h * Random.Range(0.25f, 0.75f));
        int radius = Random.Range(3, 8);
        Color chipColor = new Color(0.2f, 0.15f, 0.1f, 0.5f);

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (dx * dx + dy * dy <= radius * radius)
                {
                    int px = Mathf.Clamp(cx + dx, 0, w - 1);
                    int py = Mathf.Clamp(cy + dy, 0, h - 1);
                    BlendPixel(tex, px, py, chipColor);
                }
            }
        }
    }

    private static void DrawBigCrack(Texture2D tex, int w, int h)
    {
        float x = w * Random.Range(0.2f, 0.8f);
        float y = h * Random.Range(0.2f, 0.8f);
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        int length = Random.Range(30, 60);
        Color color = new Color(0.1f, 0.08f, 0.05f, 0.85f);

        for (int i = 0; i < length; i++)
        {
            for (int t = -2; t <= 2; t++)
            {
                int px = Mathf.Clamp((int)x + t, 0, w - 1);
                int py = Mathf.Clamp((int)y, 0, h - 1);
                BlendPixel(tex, px, py, color);
            }

            angle += Random.Range(-0.4f, 0.4f);
            x += Mathf.Cos(angle) * 2.5f;
            y += Mathf.Sin(angle) * 2.5f;

            if (Random.value < 0.2f)
                DrawBranch(tex, w, h, x, y, angle + Random.Range(-1.2f, 1.2f), 8, color);
        }
    }

    private static void DrawDarkZone(Texture2D tex, int w, int h)
    {
        int cx = w / 2 + Random.Range(-30, 30);
        int cy = h / 2 + Random.Range(-30, 30);
        int radius = Random.Range(20, 40);
        Color dark = new Color(0.05f, 0.03f, 0.02f, 0.4f);

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist <= radius)
                {
                    float alpha = dark.a * (1f - dist / radius);
                    int px = Mathf.Clamp(cx + dx, 0, w - 1);
                    int py = Mathf.Clamp(cy + dy, 0, h - 1);
                    BlendPixel(tex, px, py, new Color(dark.r, dark.g, dark.b, alpha));
                }
            }
        }
    }

    private static void BlendPixel(Texture2D tex, int x, int y, Color src)
    {
        Color dst = tex.GetPixel(x, y);
        float outA = src.a + dst.a * (1f - src.a);
        if (outA < 0.001f) return;

        Color result = new Color(
            (src.r * src.a + dst.r * dst.a * (1f - src.a)) / outA,
            (src.g * src.a + dst.g * dst.a * (1f - src.a)) / outA,
            (src.b * src.a + dst.b * dst.a * (1f - src.a)) / outA,
            outA
        );
        tex.SetPixel(x, y, result);
    }
}