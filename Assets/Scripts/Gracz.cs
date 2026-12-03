using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class Gracz : MonoBehaviour
{
    [Header("Ruch i sterowanie")]
    public float predkoscPozioma = 9f;
    public float predkoscPionowa = 7f;
    public float predkoscPrzodTyl = 6f;
    public float plynnoscRuchu = 12f;
    [Tooltip("Delikatne opadanie, gdy nie naciskasz Spacji (0 = statek zawisa w miejscu)")]
    public float grawitacjaLotu = 1.5f;

    [Header("Granice lotu")]
    public bool ograniczRuch = true;
    public Vector2 zakresX = new Vector2(-3.8f, 3.8f);
    public Vector2 zakresY = new Vector2(0.4f, 5.5f);
    public Vector2 zakresZ = new Vector2(-4f, 6f);

    [Header("Przechyl modelu statku")]
    public Transform modelStatku;
    public float maksPrzechylBoczny = 25f;
    public float maksPrzechylPionowy = 15f;
    public float predkoscPrzechylu = 8f;

    [Header("Strzelanie")]
    public GameObject prefabPocisku;
    public Transform punktStrzalu;
    public float czasMiedzyStrzalami = 0.25f;
    public float odstepPodwojnegoStrzalu = 0.6f;

    [Header("Tarcza i audio")]
    public GameObject wizualizacjaTarczy;
    public AudioSource zrodloAudio;
    public AudioClip dzwiekStrzalu;
    public AudioClip dzwiekKolizji;
    public AudioClip dzwiekTarczy;

    Rigidbody rigidbodyGracza;
    Vector3 pozycjaStartowa;
    Quaternion bazowaRotacjaModelu = Quaternion.identity;

    float czasNastepnegoStrzalu = 0f;
    float czasTarczy = 0f;
    float czasNiesmiertelnosci = 0f;
    float czasSzybkiegoStrzalu = 0f;
    float czasPodwojnegoStrzalu = 0f;

    void Start()
    {
        rigidbodyGracza = GetComponent<Rigidbody>();
        rigidbodyGracza.constraints = RigidbodyConstraints.FreezeRotation;
        rigidbodyGracza.useGravity = false;
        rigidbodyGracza.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        pozycjaStartowa = transform.position;

        if (modelStatku != null)
        {
            bazowaRotacjaModelu = modelStatku.localRotation;
        }

        BoxCollider glownyCollider = GetComponent<BoxCollider>();
        glownyCollider.center = new Vector3(0f, 0.05f, -0.2f);
        glownyCollider.size = new Vector3(1.8f, 0.5f, 2.2f);

        Collider[] kolizjeDzieci = GetComponentsInChildren<Collider>();
        foreach (Collider col in kolizjeDzieci)
        {
            if (col.gameObject != gameObject)
            {
                col.enabled = false;
            }
        }
    }

    public void AktywujTarcze(float czasTrwania = 8f)
    {
        czasTarczy = Mathf.Max(czasTarczy, czasTrwania);
        OdtworzDzwiek(dzwiekTarczy, 1f);
    }

    public void AktywujSzybkiStrzal(float czasTrwania = 6f)
    {
        czasSzybkiegoStrzalu = Mathf.Max(czasSzybkiegoStrzalu, czasTrwania);
        OdtworzDzwiek(dzwiekTarczy, 1.15f);
    }

    public void AktywujPodwojnyStrzal(float czasTrwania = 6f)
    {
        czasPodwojnegoStrzalu = Mathf.Max(czasPodwojnegoStrzalu, czasTrwania);
        OdtworzDzwiek(dzwiekTarczy, 1.25f);
    }

    void Update()
    {
        AktualizujTimeryBonusow();

        if (GeneratorPodloza.instancja != null && !GeneratorPodloza.instancja.CzyGraAktywna())
        {
            rigidbodyGracza.linearVelocity = Vector3.zero;
            AktualizujPrzechylModelu(0f, 0f);
            return;
        }

        float ruchPoziomy = Input.GetAxis("Horizontal");
        float ruchPrzodTyl = Input.GetAxis("Vertical");

        float ruchPionowy = 0f;
        if (Input.GetKey(KeyCode.Space)) ruchPionowy += 1f;
        if (Input.GetKey(KeyCode.LeftControl)) ruchPionowy -= 1f;

        float doceloweY = ruchPionowy != 0f
            ? ruchPionowy * predkoscPionowa
            : -grawitacjaLotu;

        Vector3 docelowaPredkosc = new Vector3(
            ruchPoziomy * predkoscPozioma,
            doceloweY,
            ruchPrzodTyl * predkoscPrzodTyl
        );

        rigidbodyGracza.linearVelocity = Vector3.Lerp(
            rigidbodyGracza.linearVelocity,
            docelowaPredkosc,
            Time.deltaTime * plynnoscRuchu
        );

        OgraniczPozycjeGracza();
        AktualizujPrzechylModelu(ruchPoziomy, ruchPionowy);

        if (transform.position.y < -10f && GeneratorPodloza.instancja != null)
        {
            GeneratorPodloza.instancja.graSkonczona = true;
        }

        float aktualnyCooldown = czasSzybkiegoStrzalu > 0f
            ? czasMiedzyStrzalami * 0.45f
            : czasMiedzyStrzalami;

        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.LeftShift)) &&
            Time.time >= czasNastepnegoStrzalu)
        {
            Wystrzel();
            czasNastepnegoStrzalu = Time.time + aktualnyCooldown;
        }
    }

    void AktualizujTimeryBonusow()
    {
        if (czasTarczy > 0f) czasTarczy -= Time.deltaTime;
        if (czasNiesmiertelnosci > 0f) czasNiesmiertelnosci -= Time.deltaTime;
        if (czasSzybkiegoStrzalu > 0f) czasSzybkiegoStrzalu -= Time.deltaTime;
        if (czasPodwojnegoStrzalu > 0f) czasPodwojnegoStrzalu -= Time.deltaTime;

        if (wizualizacjaTarczy != null)
        {
            wizualizacjaTarczy.SetActive(czasTarczy > 0f || czasNiesmiertelnosci > 0f);
        }
    }

    void OgraniczPozycjeGracza()
    {
        if (!ograniczRuch)
        {
            return;
        }

        Vector3 pos = transform.position;
        Vector3 vel = rigidbodyGracza.linearVelocity;

        float minX = pozycjaStartowa.x + zakresX.x;
        float maxX = pozycjaStartowa.x + zakresX.y;
        float minY = zakresY.x;
        float maxY = zakresY.y;
        float minZ = pozycjaStartowa.z + zakresZ.x;
        float maxZ = pozycjaStartowa.z + zakresZ.y;

        if (pos.x <= minX && vel.x < 0f) vel.x = 0f;
        if (pos.x >= maxX && vel.x > 0f) vel.x = 0f;
        if (pos.y <= minY && vel.y < 0f) vel.y = 0f;
        if (pos.y >= maxY && vel.y > 0f) vel.y = 0f;
        if (pos.z <= minZ && vel.z < 0f) vel.z = 0f;
        if (pos.z >= maxZ && vel.z > 0f) vel.z = 0f;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);

        transform.position = pos;
        rigidbodyGracza.linearVelocity = vel;
    }

    void AktualizujPrzechylModelu(float ruchPoziomy, float ruchPionowy)
    {
        if (modelStatku == null)
        {
            return;
        }

        float katZ = -ruchPoziomy * maksPrzechylBoczny;
        float katX = -ruchPionowy * maksPrzechylPionowy;
        Quaternion docelowaRotacja = Quaternion.Euler(katX, 0f, katZ) * bazowaRotacjaModelu;

        modelStatku.localRotation = Quaternion.Slerp(
            modelStatku.localRotation,
            docelowaRotacja,
            Time.deltaTime * predkoscPrzechylu
        );
    }

    void Wystrzel()
    {
        Vector3 bazowaPozycja = punktStrzalu != null
            ? punktStrzalu.position
            : transform.position + transform.forward * 1.8f;
        Quaternion rotacja = punktStrzalu != null
            ? punktStrzalu.rotation
            : transform.rotation;

        if (czasPodwojnegoStrzalu > 0f)
        {
            Vector3 przesuniecie = transform.right * (odstepPodwojnegoStrzalu * 0.5f);
            UtworzPocisk(bazowaPozycja - przesuniecie, rotacja);
            UtworzPocisk(bazowaPozycja + przesuniecie, rotacja);
        }
        else
        {
            UtworzPocisk(bazowaPozycja, rotacja);
        }

        OdtworzDzwiek(dzwiekStrzalu, Random.Range(0.92f, 1.08f));
    }

    void UtworzPocisk(Vector3 pozycja, Quaternion rotacja)
    {
        if (prefabPocisku != null)
        {
            Instantiate(prefabPocisku, pozycja, rotacja);
        }
        else
        {
            GameObject pocisk = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pocisk.name = "Pocisk";
            pocisk.transform.position = pozycja;
            pocisk.transform.rotation = rotacja;
            pocisk.transform.localScale = new Vector3(0.3f, 0.3f, 0.8f);

            SphereCollider col = pocisk.GetComponent<SphereCollider>();
            col.isTrigger = true;

            Rigidbody rb = pocisk.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            pocisk.AddComponent<Pocisk>();
        }
    }

    void OdtworzDzwiek(AudioClip klip, float pitch)
    {
        if (zrodloAudio != null && klip != null)
        {
            zrodloAudio.pitch = pitch;
            zrodloAudio.PlayOneShot(klip);
        }
    }

    void OnCollisionEnter(Collision kolizja)
    {
        ObsluzKolizjeZPrzeszkoda(kolizja.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        ObsluzKolizjeZPrzeszkoda(other.gameObject);
    }

    void ObsluzKolizjeZPrzeszkoda(GameObject obiekt)
    {
        if (GeneratorPodloza.instancja == null ||
            GeneratorPodloza.instancja.graSkonczona ||
            !obiekt.CompareTag("Finish"))
        {
            return;
        }

        if (czasNiesmiertelnosci > 0f)
        {
            return;
        }

        if (czasTarczy > 0f)
        {
            czasTarczy = 0f;
            czasNiesmiertelnosci = 1.2f;
            obiekt.SetActive(false);
            GeneratorPodloza.instancja.WstrzasKamery(0.25f, 0.25f);
            OdtworzDzwiek(dzwiekTarczy, 0.8f);
            return;
        }

        OdtworzDzwiek(dzwiekKolizji, 1f);
        GeneratorPodloza.instancja.graSkonczona = true;
    }
}