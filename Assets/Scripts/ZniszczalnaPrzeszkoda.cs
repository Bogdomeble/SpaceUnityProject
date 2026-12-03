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

            if (dzwiekZniszczenia != null)
            {
                AudioSource.PlayClipAtPoint(dzwiekZniszczenia, transform.position);
            }

            if (GeneratorPodloza.instancja != null)
            {
                GeneratorPodloza.instancja.DodajPunkty(punktyZaZniszczenie);
                GeneratorPodloza.instancja.WstrzasKamery(0.12f, 0.12f);
            }

            gameObject.SetActive(false);
        }
        else
        {
            if (efektTrafienia != null)
            {
                GameObject iskry = Instantiate(efektTrafienia, transform.position, Quaternion.identity);
                Destroy(iskry, 1f);
            }

            UstawBlyskTrafienia();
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