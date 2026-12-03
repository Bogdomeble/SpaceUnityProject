using UnityEngine;

public class Moneta : MonoBehaviour
{
    public int punkty = 100;
    public float predkoscObrotu = 150f;
    public float zakresX = 3.2f;

    [Header("Szanse na bonus (suma <= 1.0)")]
    [Range(0f, 1f)] public float szansaPodwojnePunkty = 0.25f;
    [Range(0f, 1f)] public float szansaZwolnienie = 0.25f;
    [Range(0f, 1f)] public float szansaBanka = 0.10f;
    public float czasZwolnienia = 5f;
    public float czasBanki = 10f;

    Vector3 pozycjaBazowa;
    bool pozycjaZapisana = false;

    void Awake()
    {
        pozycjaBazowa = transform.localPosition;
        pozycjaZapisana = true;
    }

    void OnEnable()
    {
        if (pozycjaZapisana)
        {
            float losX = Random.Range(-zakresX, zakresX);
            float losY = Random.Range(0.8f, 2.2f);
            transform.localPosition = new Vector3(losX, losY, pozycjaBazowa.z);
        }
    }

    void Update()
    {
        transform.Rotate(Vector3.up, predkoscObrotu * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        Gracz gracz = other.GetComponentInParent<Gracz>();
        if (gracz == null)
        {
            return;
        }

        float los = Random.value;
        int przyznanePunkty = punkty;

        if (los < szansaPodwojnePunkty)
        {
            przyznanePunkty = punkty * 2;
            gracz.AktywujEfektPodwojnychPunktow(1.6f);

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
            gracz.AktywujEfektZwolnienia(czasZwolnienia);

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
        else
        {
            EfektyBonusow.StworzRozblysk(transform.position, new Color(1f, 0.9f, 0.4f), 12, 4.5f, 0.25f);
        }

        if (GeneratorPodloza.instancja != null)
        {
            GeneratorPodloza.instancja.DodajPunkty(przyznanePunkty);
        }

        gameObject.SetActive(false);
    }
}