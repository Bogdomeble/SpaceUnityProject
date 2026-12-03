using UnityEngine;
using UnityEngine.Rendering;

public enum TypIkonyBonusu
{
    Brak,
    DwaX,
    Klepsydra,
    Banka
}

public static class EfektyBonusow
{
    static Material materialCzasteczek;
    static Texture2D ikona2X;
    static Texture2D ikonaKlepsydry;
    static Texture2D ikonaBanki;

    public static void StworzRozblysk(Vector3 pozycja, Color kolor, int ilosc = 22, float predkosc = 7f, float rozmiar = 0.35f)
    {
        GameObject obiekt = new GameObject("EfektCzasteczek");
        obiekt.transform.position = pozycja;

        ParticleSystem ps = obiekt.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.4f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(predkosc * 0.4f, predkosc);
        main.startSize = new ParticleSystem.MinMaxCurve(rozmiar * 0.5f, rozmiar);
        main.startColor = kolor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0f;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)ilosc) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.3f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(kolor, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        ParticleSystemRenderer renderer = obiekt.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = PobierzMaterialCzasteczek();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        ps.Play();
        Object.Destroy(obiekt, 1.5f);
    }

    public static GameObject StworzSymbol2X(Transform rodzic)
    {
        GameObject kontener = new GameObject("Symbol2X");
        kontener.transform.SetParent(rodzic, false);
        kontener.transform.localPosition = new Vector3(0f, 1.55f, 0f);

        Material matZloto = UtworzSwiecacyMaterial(new Color(1f, 0.85f, 0.15f, 1f));

        // Cyfra "2" z lewej strony
        DodajKlocek(kontener.transform, "2_Gora", new Vector3(-0.35f, 0.30f, 0f), Vector3.zero, new Vector3(0.42f, 0.11f, 0.12f), matZloto);
        DodajKlocek(kontener.transform, "2_PrawyPion", new Vector3(-0.19f, 0.15f, 0f), Vector3.zero, new Vector3(0.11f, 0.30f, 0.12f), matZloto);
        DodajKlocek(kontener.transform, "2_Srodek", new Vector3(-0.35f, 0.00f, 0f), Vector3.zero, new Vector3(0.42f, 0.11f, 0.12f), matZloto);
        DodajKlocek(kontener.transform, "2_LewyPion", new Vector3(-0.51f, -0.15f, 0f), Vector3.zero, new Vector3(0.11f, 0.30f, 0.12f), matZloto);
        DodajKlocek(kontener.transform, "2_Dol", new Vector3(-0.35f, -0.30f, 0f), Vector3.zero, new Vector3(0.42f, 0.11f, 0.12f), matZloto);

        // Znak "X" z prawej strony
        DodajKlocek(kontener.transform, "X_1", new Vector3(0.32f, 0f, 0f), new Vector3(0f, 0f, 40f), new Vector3(0.12f, 0.78f, 0.12f), matZloto);
        DodajKlocek(kontener.transform, "X_2", new Vector3(0.32f, 0f, 0f), new Vector3(0f, 0f, -40f), new Vector3(0.12f, 0.78f, 0.12f), matZloto);

        kontener.SetActive(false);
        return kontener;
    }

    public static GameObject StworzSymbolKlepsydry(Transform rodzic)
    {
        GameObject kontener = new GameObject("SymbolKlepsydry");
        kontener.transform.SetParent(rodzic, false);
        kontener.transform.localPosition = new Vector3(0f, 1.55f, 0f);

        Material matSzklo = UtworzSwiecacyMaterial(new Color(0.42f, 0.85f, 1f, 1f));
        Material matRama = UtworzSwiecacyMaterial(new Color(0.95f, 0.82f, 0.32f, 1f));

        // Gorny i dolny stozek klepsydry
        DodajStozek(kontener.transform, "StozekGorny", new Vector3(0f, 0.02f, 0f), 0.28f, 0.42f, true, matSzklo);
        DodajStozek(kontener.transform, "StozekDolny", new Vector3(0f, -0.02f, 0f), 0.28f, 0.42f, false, matSzklo);

        // Podstawki i slupki ramy
        DodajCylinder(kontener.transform, "PodstawaGora", new Vector3(0f, 0.46f, 0f), new Vector3(0.68f, 0.04f, 0.68f), matRama);
        DodajCylinder(kontener.transform, "PodstawaDol", new Vector3(0f, -0.46f, 0f), new Vector3(0.68f, 0.04f, 0.68f), matRama);
        DodajCylinder(kontener.transform, "SlupekLewy", new Vector3(-0.29f, 0f, 0f), new Vector3(0.05f, 0.44f, 0.05f), matRama);
        DodajCylinder(kontener.transform, "SlupekPrawy", new Vector3(0.29f, 0f, 0f), new Vector3(0.05f, 0.44f, 0.05f), matRama);

        kontener.SetActive(false);
        return kontener;
    }

    public static Texture2D Ikona2X()
    {
        if (ikona2X != null) return ikona2X;

        int s = 64;
        Texture2D tex = UtworzPustaIkone(s);
        Color c = new Color(1f, 0.86f, 0.2f, 1f);

        // "2"
        RysujProstokat(tex, 6, 46, 28, 52, c);
        RysujProstokat(tex, 22, 30, 28, 52, c);
        RysujProstokat(tex, 6, 29, 28, 35, c);
        RysujProstokat(tex, 6, 12, 12, 35, c);
        RysujProstokat(tex, 6, 12, 28, 18, c);

        // "X"
        RysujLinie(tex, 36, 13, 56, 51, 3.2f, c);
        RysujLinie(tex, 36, 51, 56, 13, 3.2f, c);

        tex.Apply();
        ikona2X = tex;
        return ikona2X;
    }

    public static Texture2D IkonaKlepsydry()
    {
        if (ikonaKlepsydry != null) return ikonaKlepsydry;

        int s = 64;
        Texture2D tex = UtworzPustaIkone(s);
        Color ramka = new Color(1f, 0.88f, 0.35f, 1f);
        Color piasek = new Color(0.45f, 0.9f, 1f, 1f);

        RysujProstokat(tex, 12, 52, 51, 57, ramka);
        RysujProstokat(tex, 12, 6, 51, 11, ramka);

        for (int y = 32; y <= 51; y++)
        {
            float t = (y - 32f) / 19f;
            int pol = Mathf.RoundToInt(2f + t * 15f);
            RysujProstokat(tex, 32 - pol, y, 32 + pol, y, piasek);
        }

        for (int y = 12; y <= 31; y++)
        {
            float t = (31f - y) / 19f;
            int pol = Mathf.RoundToInt(2f + t * 15f);
            RysujProstokat(tex, 32 - pol, y, 32 + pol, y, piasek);
        }

        tex.Apply();
        ikonaKlepsydry = tex;
        return ikonaKlepsydry;
    }

    public static Texture2D IkonaBanki()
    {
        if (ikonaBanki != null) return ikonaBanki;

        int s = 64;
        Texture2D tex = UtworzPustaIkone(s);
        Color zewn = new Color(0.35f, 1f, 0.95f, 1f);
        Color wewn = new Color(0.35f, 1f, 0.95f, 0.35f);

        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
                if (dist >= 20f && dist <= 26f)
                {
                    tex.SetPixel(x, y, zewn);
                }
                else if (dist < 20f)
                {
                    tex.SetPixel(x, y, wewn);
                }
            }
        }

        tex.Apply();
        ikonaBanki = tex;
        return ikonaBanki;
    }

    static void DodajKlocek(Transform rodzic, string nazwa, Vector3 poz, Vector3 rotEuler, Vector3 skala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nazwa;
        go.transform.SetParent(rodzic, false);
        go.transform.localPosition = poz;
        go.transform.localEulerAngles = rotEuler;
        go.transform.localScale = skala;
        UsunColliderIPrzygotujRenderer(go, mat);
    }

    static void DodajCylinder(Transform rodzic, string nazwa, Vector3 poz, Vector3 skala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nazwa;
        go.transform.SetParent(rodzic, false);
        go.transform.localPosition = poz;
        go.transform.localScale = skala;
        UsunColliderIPrzygotujRenderer(go, mat);
    }

    static void DodajStozek(Transform rodzic, string nazwa, Vector3 poz, float promien, float wysokosc, bool czubekWDol, Material mat)
    {
        GameObject go = new GameObject(nazwa);
        go.transform.SetParent(rodzic, false);
        go.transform.localPosition = poz;

        MeshFilter mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = UtworzMeshStozka(promien, wysokosc, 14, czubekWDol);

        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    static Mesh UtworzMeshStozka(float promien, float wysokosc, int segmenty, bool czubekWDol)
    {
        Mesh mesh = new Mesh();
        float tipY = 0f;
        float baseY = czubekWDol ? wysokosc : -wysokosc;

        Vector3[] verts = new Vector3[segmenty + 2];
        verts[0] = new Vector3(0f, tipY, 0f);
        verts[segmenty + 1] = new Vector3(0f, baseY, 0f);

        for (int i = 0; i < segmenty; i++)
        {
            float kat = (float)i / segmenty * Mathf.PI * 2f;
            verts[i + 1] = new Vector3(Mathf.Cos(kat) * promien, baseY, Mathf.Sin(kat) * promien);
        }

        int[] tris = new int[segmenty * 6];
        int idx = 0;

        for (int i = 0; i < segmenty; i++)
        {
            int obecny = i + 1;
            int nastepny = (i + 1) % segmenty + 1;

            if (czubekWDol)
            {
                tris[idx++] = 0;
                tris[idx++] = nastepny;
                tris[idx++] = obecny;

                tris[idx++] = segmenty + 1;
                tris[idx++] = obecny;
                tris[idx++] = nastepny;
            }
            else
            {
                tris[idx++] = 0;
                tris[idx++] = obecny;
                tris[idx++] = nastepny;

                tris[idx++] = segmenty + 1;
                tris[idx++] = nastepny;
                tris[idx++] = obecny;
            }
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        return mesh;
    }

    static void UsunColliderIPrzygotujRenderer(GameObject go, Material mat)
    {
        Collider col = go.GetComponent<Collider>();
        if (col != null) Object.Destroy(col);

        MeshRenderer renderer = go.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }

    static Material UtworzSwiecacyMaterial(Color kolor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader != null)
        {
            Material mat = new Material(shader);
            mat.SetColor("_BaseColor", kolor);
            return mat;
        }

        Shader fallback = Shader.Find("Sprites/Default");
        Material fb = new Material(fallback);
        fb.color = kolor;
        return fb;
    }

    static Texture2D UtworzPustaIkone(int s)
    {
        Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        Color[] puste = new Color[s * s];
        tex.SetPixels(puste);
        return tex;
    }

    static void RysujProstokat(Texture2D tex, int xMin, int yMin, int xMax, int yMax, Color kolor)
    {
        for (int y = Mathf.Max(0, yMin); y <= Mathf.Min(tex.height - 1, yMax); y++)
        {
            for (int x = Mathf.Max(0, xMin); x <= Mathf.Min(tex.width - 1, xMax); x++)
            {
                tex.SetPixel(x, y, kolor);
            }
        }
    }

    static void RysujLinie(Texture2D tex, float x0, float y0, float x1, float y1, float grubosc, Color kolor)
    {
        int kroki = Mathf.CeilToInt(Vector2.Distance(new Vector2(x0, y0), new Vector2(x1, y1)) * 2f);
        int promien = Mathf.CeilToInt(grubosc);

        for (int i = 0; i <= kroki; i++)
        {
            float t = (float)i / Mathf.Max(1, kroki);
            int cx = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
            int cy = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));

            for (int dy = -promien; dy <= promien; dy++)
            {
                for (int dx = -promien; dx <= promien; dx++)
                {
                    if (dx * dx + dy * dy <= grubosc * grubosc)
                    {
                        int px = cx + dx;
                        int py = cy + dy;
                        if (px >= 0 && px < tex.width && py >= 0 && py < tex.height)
                        {
                            tex.SetPixel(px, py, kolor);
                        }
                    }
                }
            }
        }
    }

    static Material PobierzMaterialCzasteczek()
    {
        if (materialCzasteczek != null)
        {
            return materialCzasteczek;
        }

        Texture2D kolko = UtworzTekstureKolka(32);
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

        if (shader != null)
        {
            materialCzasteczek = new Material(shader);
            materialCzasteczek.SetFloat("_Surface", 1f);
            materialCzasteczek.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            materialCzasteczek.SetInt("_DstBlend", (int)BlendMode.One);
            materialCzasteczek.SetInt("_ZWrite", 0);
            materialCzasteczek.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            materialCzasteczek.renderQueue = (int)RenderQueue.Transparent;
            materialCzasteczek.SetTexture("_BaseMap", kolko);
            materialCzasteczek.SetColor("_BaseColor", Color.white);
        }
        else
        {
            Shader fallback = Shader.Find("Sprites/Default");
            materialCzasteczek = new Material(fallback);
            materialCzasteczek.mainTexture = kolko;
            materialCzasteczek.color = Color.white;
        }

        return materialCzasteczek;
    }

    static Texture2D UtworzTekstureKolka(int rozmiar)
    {
        Texture2D tex = new Texture2D(rozmiar, rozmiar, TextureFormat.RGBA32, false);
        float srodek = (rozmiar - 1) * 0.5f;

        for (int y = 0; y < rozmiar; y++)
        {
            for (int x = 0; x < rozmiar; x++)
            {
                float dx = (x - srodek) / srodek;
                float dy = (y - srodek) / srodek;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alfa = Mathf.Clamp01(1f - dist);
                alfa *= alfa;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        tex.Apply();
        return tex;
    }
}