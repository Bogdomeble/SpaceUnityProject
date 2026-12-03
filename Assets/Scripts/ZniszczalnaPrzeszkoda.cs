using UnityEngine;

public class ZniszczalnaPrzeszkoda : MonoBehaviour
{
    public int punktyZaZniszczenie = 50;
    public int maxHp = 1;
    public float predkoscRuchu = 2.5f;
    public float zasiegRuchu = 2.5f;
    public bool losowaPozycjaStartowa = true;

    int aktualneHp;
    Vector3 pozycjaBazowa;
    Vector3 pozycjaStartowa;
    bool pozycjaZapisana = false;
    float faza;

    void Awake()
    {
        pozycjaBazowa = transform.localPosition;
        pozycjaZapisana = true;
    }

    void OnEnable()
    {
        aktualneHp = maxHp;
        faza = Random.Range(0f, Mathf.PI * 2f);

        if (pozycjaZapisana)
        {
            float losX = losowaPozycjaStartowa ? Random.Range(-1.5f, 1.5f) : 0f;
            pozycjaStartowa = pozycjaBazowa + new Vector3(losX, 0f, 0f);
            transform.localPosition = pozycjaStartowa;
        }
    }

    void Update()
    {
        float przesuniecie = Mathf.Sin(Time.time * predkoscRuchu + faza) * zasiegRuchu;
        Vector3 nowaPozycja = pozycjaStartowa + new Vector3(przesuniecie, 0f, 0f);
        nowaPozycja.x = Mathf.Clamp(nowaPozycja.x, -3.8f, 3.8f);
        transform.localPosition = nowaPozycja;
    }

    public void OtrzymajObrazenia(int obrazenia = 1)
    {
        aktualneHp -= obrazenia;
        if (aktualneHp <= 0)
        {
            if (GeneratorPodloza.instancja != null)
            {
                GeneratorPodloza.instancja.DodajPunkty(punktyZaZniszczenie);
            }
            gameObject.SetActive(false);
        }
    }
}
