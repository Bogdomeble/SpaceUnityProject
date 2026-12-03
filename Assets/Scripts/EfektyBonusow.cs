using UnityEngine;
using UnityEngine.Rendering;

public static class EfektyBonusow
{
    static Material materialCzasteczek;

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