using UnityEngine;

public class Moneta : MonoBehaviour
{
    public int punkty = 100;
    public float predkoscObrotu = 150f;
    public float zakresX = 3.2f;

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
        if (other.GetComponentInParent<Gracz>() != null)
        {
            if (GeneratorPodloza.instancja != null)
            {
                GeneratorPodloza.instancja.DodajPunkty(punkty);
            }
            gameObject.SetActive(false);
        }
    }
}
