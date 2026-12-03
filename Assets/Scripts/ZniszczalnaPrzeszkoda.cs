using UnityEngine;

public class ZniszczalnaPrzeszkoda : MonoBehaviour
{
    public int punktyZaZniszczenie = 50;
    public int maxHp = 1;

    [Header("Ruch")]
    public float predkoscRuchu = 2.5f;
    public float zasiegRuchu = 2.5f;
    public float zasiegRuchuY = 0f;
    public bool losowaPozycjaStartowa = true;

    [Header("Szanse na bonus po zniszczeniu (suma <= 1.0)")]
    [Range(0f, 1f)] public float szansaPodwojnePunkty = 0.35f;
    [Range(0f, 1f)] public float szansaZwolnienie = 0.30f;
    [Range(0f, 1f)] public float szansaBanka = 0.15f;
    public float czasZwolnienia = 5f;
    public float czasBanki = 10f;

    [Header("Efekty trafienia i zniszczenia")]
    public GameObject efektZniszczenia;
    public GameObject efektTrafienia;
    public AudioClip dzwiekZniszczenia;
    public Color kolorBlyskuTrafienia = Color.white;

    int aktualneHp;
    Vector3 pozycjaBazowa;
    Vector3 pozycjaStartowa;
    bool pozycjaZapisana = false;
    float faza;

    Renderer[] renderery;
    Color[] koloryBazowe;
    float czasBlysku = 0f;

    void Awake()
    {
        pozycjaBazowa = transform.localPosition;
        pozycjaZapisana = true;

        renderery = GetComponentsInChildren<Renderer>();
        koloryBazowe = new Color[renderery.Length];
        for (int i = 0; i < renderery.Length; i++)
        {
            if (renderery[i].material.HasProperty("_Color"))
            {
                koloryBazowe[i] = renderery[i].material.color;
            }
        }
    }

    void OnEnable()
    {
        aktualneHp = maxHp;
        faza = Random.Range(0f, Mathf.PI * 2f);
        czasBlysku = 0f;
        UstawKolorBazowy();

        if (pozycjaZapisana)
        {
            float losX = losowaPozycjaStartowa ? Random.Range(-1.5f, 1.5f) : 0f;
            pozycjaStartowa = pozycjaBazowa + new Vector3(losX, 0f, 0f);
            transform.localPosition = pozycjaStartowa;
        }
    }

    void Update()
    {
        float przesuniecieX = Mathf.Sin(Time.time * predkoscRuchu + faza) * zasiegRuchu;
        float przesuniecieY = zasiegRuchuY > 0f ? Mathf.Cos(Time.time * predkoscRuchu + faza) * zasiegRuchuY : 0f;

        Vector3 nowaPozycja = pozycjaStartowa + new Vector3(przesuniecieX, przesuniecieY, 0f);
        nowaPozycja.x = Mathf.Clamp(nowaPozycja.x, -3.8f, 3.8f);
        nowaPozycja.y = Mathf.Max(nowaPozycja.y, 1.0f);
        transform.localPosition = nowaPozycja;

        if (czasBlysku > 0f)
        {
            czasBlysku -= Time.deltaTime;
            if (czasBlysku <= 0f)
            {
                UstawKolorBazowy();
            }
        }
    }

    public void OtrzymajObrazenia(int obrazenia = 1)
    {
        aktualneHp -= obrazenia;
        if (aktualneHp <= 0)
        {
            if (efektZniszczenia != null)
            {
                GameObject wybuch = Instantiate(efektZniszczenia, transform.position, Quaternion.identity);
                Destroy(wybuch, 2f);
            }
            else
            {
                EfektyBonusow.StworzRozblysk(transform.position, new Color(1f, 0.55f, 0.15f), 28, 9f, 0.45f);
            }

            if (dzwiekZniszczenia != null)
            {
                AudioSource.PlayClipAtPoint(dzwiekZniszczenia, transform.position);
            }

            RozlosujNagrodeIZniszcz();
            gameObject.SetActive(false);
        }
        else
        {
            if (efektTrafienia != null)
            {
                GameObject iskry = Instantiate(efektTrafienia, transform.position, Quaternion.identity);
                Destroy(iskry, 1f);
            }
            else
            {
                EfektyBonusow.StworzRozblysk(transform.position, Color.white, 10, 5f, 0.22f);
            }

            UstawBlyskTrafienia();
        }
    }

    void RozlosujNagrodeIZniszcz()
    {
        float los = Random.value;
        int przyznanePunkty = punktyZaZniszczenie;
        Gracz gracz = Gracz.instancja != null ? Gracz.instancja : FindFirstObjectByType<Gracz>();

        if (los < szansaPodwojnePunkty)
        {
            przyznanePunkty = punktyZaZniszczenie * 2;
            if (gracz != null)
            {
                gracz.AktywujEfektPodwojnychPunktow(1.6f);
            }

            if (GeneratorPodloza.instancja != null)
            {
                GeneratorPodloza.instancja.PokazPowiadomienieBonusu(
                    "PODWOJNE PUNKTY! (+" + przyznanePunkty + ")",
                    new Color(1f, 0.85f, 0.2f),
                    true,
                    TypIkonyBonusu.DwaX
                );
            }
        }
        else if (los < szansaPodwojnePunkty + szansaZwolnienie)
        {
            if (gracz != null)
            {
                gracz.AktywujEfektZwolnienia(czasZwolnienia);
            }

            if (GeneratorPodloza.instancja != null)
            {
                GeneratorPodloza.instancja.AktywujZwolnienie(czasZwolnienia);
                GeneratorPodloza.instancja.PokazPowiadomienieBonusu(
                    "ZWOLNIENIE 50% (" + czasZwolnienia.ToString("0") + "s)!",
                    new Color(0.55f, 0.85f, 1f),
                    false,
                    TypIkonyBonusu.Klepsydra
                );
            }
        }
        else if (los < szansaPodwojnePunkty + szansaZwolnienie + szansaBanka)
        {
            if (gracz != null)
            {
                gracz.AktywujTarcze(czasBanki);
                if (GeneratorPodloza.instancja != null)
                {
                    GeneratorPodloza.instancja.PokazPowiadomienieBonusu(
                        "BANKA OCHRONNA (" + czasBanki.ToString("0") + "s)!",
                        new Color(0.35f, 1f, 0.9f),
                        false,
                        TypIkonyBonusu.Banka
                    );
                }
            }
        }

        if (GeneratorPodloza.instancja != null)
        {
            GeneratorPodloza.instancja.DodajPunkty(przyznanePunkty);
            GeneratorPodloza.instancja.WstrzasKamery(0.12f, 0.12f);
        }
    }

    void UstawBlyskTrafienia()
    {
        czasBlysku = 0.08f;
        if (renderery == null) return;

        for (int i = 0; i < renderery.Length; i++)
        {
            if (renderery[i] != null && renderery[i].material.HasProperty("_Color"))
            {
                renderery[i].material.color = kolorBlyskuTrafienia;
            }
        }
    }

    void UstawKolorBazowy()
    {
        if (renderery == null) return;

        for (int i = 0; i < renderery.Length; i++)
        {
            if (renderery[i] != null && renderery[i].material.HasProperty("_Color"))
            {
                renderery[i].material.color = koloryBazowe[i];
            }
        }
    }
}