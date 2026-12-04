using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class Gracz : MonoBehaviour
{
    public static Gracz instancja;
    public static bool trybBezKolizjiGlobalny = false;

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

    [Header("Symbole bonusow i audio")]
    public GameObject wizualizacjaTarczy;
    public AudioSource zrodloAudio;
    public AudioClip dzwiekStrzalu;
    public AudioClip dzwiekKolizji;
    public AudioClip dzwiekTarczy;

    [Header("Testowanie poziomow")]
    [Tooltip("Wylacza kolizje z przeszkodami w tej scenie (klawisz K wylacza globalnie na wszystkich poziomach)")]
    public bool wylaczKolizje = false;

    Rigidbody rigidbodyGracza;
    BoxCollider glownyCollider;
    Vector3 pozycjaStartowa;
    Quaternion bazowaRotacjaModelu = Quaternion.identity;

    GameObject symbolKlepsydry;
    GameObject symbol2X;
    Vector3 bazowaSkalaTarczy = new Vector3(2.8f, 2.0f, 3.0f);

    float czasNastepnegoStrzalu = 0f;
    float czasTarczy = 0f;
    float czasNiesmiertelnosci = 0f;
    float czasSzybkiegoStrzalu = 0f;
    float czasPodwojnegoStrzalu = 0f;
    float czasEfektuZwolnienia = 0f;
    float czasEfektu2X = 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetujStatykiGracza()
    {
        instancja = null;
        trybBezKolizjiGlobalny = false;
    }

    public bool CzyKolizjeWylaczone()
    {
        return wylaczKolizje || trybBezKolizjiGlobalny;
    }

    public static void PrzelaczGlobalneKolizje()
    {
        trybBezKolizjiGlobalny = !trybBezKolizjiGlobalny;
        if (instancja != null)
        {
            instancja.ZastosujStanKolizji();
        }
    }

    public void ZastosujStanKolizji()
    {
        if (glownyCollider != null)
        {
            glownyCollider.isTrigger = CzyKolizjeWylaczone();
        }
    }

    void Awake()
    {
        instancja = this;
    }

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

        glownyCollider = GetComponent<BoxCollider>();
        glownyCollider.center = new Vector3(0f, 0.05f, -0.2f);
        glownyCollider.size = new Vector3(1.8f, 0.5f, 2.2f);
        ZastosujStanKolizji();

        Collider[] kolizjeDzieci = GetComponentsInChildren<Collider>();
        foreach (Collider col in kolizjeDzieci)
        {
            if (col.gameObject != gameObject)
            {
                col.enabled = false;
            }
        }

        if (wizualizacjaTarczy == null)
        {
            wizualizacjaTarczy = UtworzBanke(bazowaSkalaTarczy);
        }
        else
        {
            bazowaSkalaTarczy = wizualizacjaTarczy.transform.localScale;
            wizualizacjaTarczy.SetActive(false);
        }

        symbolKlepsydry = EfektyBonusow.StworzSymbolKlepsydry(transform);
        symbol2X = EfektyBonusow.StworzSymbol2X(transform);
    }

    GameObject UtworzBanke(Vector3 skala)
    {
        GameObject banka = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        banka.name = "BankaOchronna";
        banka.transform.SetParent(transform, false);
        banka.transform.localPosition = Vector3.zero;
        banka.transform.localScale = skala;

        Collider col = banka.GetComponent<Collider>();
        if (col != null) Destroy(col);

        MeshRenderer renderer = banka.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            Color kolor = new Color(0.25f, 0.9f, 1f, 0.26f);
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader != null)
            {
                Material mat = new Material(shader);
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent;
                mat.SetColor("_BaseColor", kolor);
                renderer.sharedMaterial = mat;
            }
            else
            {
                Shader spriteShader = Shader.Find("Sprites/Default");
                if (spriteShader != null)
                {
                    Material mat = new Material(spriteShader);
                    mat.color = kolor;
                    renderer.sharedMaterial = mat;
                }
            }
        }

        banka.SetActive(false);
        return banka;
    }

    public float PozostalyCzasTarczy()
    {
        return Mathf.Max(0f, czasTarczy);
    }

    public void AktywujTarcze(float czasTrwania = 10f)
    {
        czasTarczy = Mathf.Max(czasTarczy, czasTrwania);
        EfektyBonusow.StworzRozblysk(transform.position, new Color(0.25f, 0.95f, 1f), 26, 7f, 0.35f);
        OdtworzDzwiek(dzwiekTarczy, 1f);
    }

    public void AktywujEfektZwolnienia(float czasTrwania = 5f)
    {
        czasEfektuZwolnienia = Mathf.Max(czasEfektuZwolnienia, czasTrwania);
        EfektyBonusow.StworzRozblysk(transform.position, new Color(0.45f, 0.78f, 1f), 26, 6f, 0.35f);
        OdtworzDzwiek(dzwiekTarczy, 0.75f);
    }

    public void AktywujEfektPodwojnychPunktow(float czasTrwania = 1.6f)
    {
        czasEfektu2X = Mathf.Max(czasEfektu2X, czasTrwania);
        EfektyBonusow.StworzRozblysk(transform.position, new Color(1f, 0.85f, 0.15f), 30, 8f, 0.4f);
        OdtworzDzwiek(dzwiekTarczy, 1.35f);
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
        if (glownyCollider != null && glownyCollider.isTrigger != CzyKolizjeWylaczone())
        {
            ZastosujStanKolizji();
        }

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

        if (!CzyKolizjeWylaczone() && transform.position.y < -10f && GeneratorPodloza.instancja != null)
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
        if (czasTarczy > 0f) czasTarczy = Mathf.Max(0f, czasTarczy - Time.deltaTime);
        if (czasNiesmiertelnosci > 0f) czasNiesmiertelnosci = Mathf.Max(0f, czasNiesmiertelnosci - Time.deltaTime);
        if (czasSzybkiegoStrzalu > 0f) czasSzybkiegoStrzalu = Mathf.Max(0f, czasSzybkiegoStrzalu - Time.deltaTime);
        if (czasPodwojnegoStrzalu > 0f) czasPodwojnegoStrzalu = Mathf.Max(0f, czasPodwojnegoStrzalu - Time.deltaTime);
        if (czasEfektuZwolnienia > 0f) czasEfektuZwolnienia = Mathf.Max(0f, czasEfektuZwolnienia - Time.deltaTime);
        if (czasEfektu2X > 0f) czasEfektu2X = Mathf.Max(0f, czasEfektu2X - Time.deltaTime);

        if (wizualizacjaTarczy != null)
        {
            bool tarczaAktywna = czasTarczy > 0f || czasNiesmiertelnosci > 0f;
            bool widoczna = tarczaAktywna;

            if (czasTarczy > 0f && czasTarczy < 2f)
            {
                widoczna = Mathf.Sin(Time.time * 22f) > 0f;
            }

            wizualizacjaTarczy.SetActive(widoczna);

            if (widoczna)
            {
                float puls = 1f + Mathf.Sin(Time.time * 4f) * 0.04f;
                wizualizacjaTarczy.transform.localScale = bazowaSkalaTarczy * puls;
                wizualizacjaTarczy.transform.Rotate(Vector3.up, 35f * Time.deltaTime, Space.Self);
            }
        }

        bool aktywnaKlepsydra = czasEfektuZwolnienia > 0f;
        bool aktywne2X = czasEfektu2X > 0f;

        if (symbolKlepsydry != null)
        {
            symbolKlepsydry.SetActive(aktywnaKlepsydra);
            if (aktywnaKlepsydra)
            {
                float xOffset = aktywne2X ? -0.95f : 0f;
                float unoszenie = Mathf.Sin(Time.time * 3.5f) * 0.12f;
                symbolKlepsydry.transform.localPosition = new Vector3(xOffset, 1.55f + unoszenie, 0f);
                symbolKlepsydry.transform.localRotation = Quaternion.Euler(0f, Time.time * 95f, Mathf.Sin(Time.time * 2.5f) * 12f);
            }
        }

        if (symbol2X != null)
        {
            symbol2X.SetActive(aktywne2X);
            if (aktywne2X)
            {
                float xOffset = aktywnaKlepsydra ? 0.95f : 0f;
                float unoszenie = Mathf.Sin(Time.time * 5f) * 0.14f;
                float puls = 1f + Mathf.Sin(Time.time * 12f) * 0.08f;
                symbol2X.transform.localPosition = new Vector3(xOffset, 1.55f + unoszenie, 0f);
                symbol2X.transform.localScale = Vector3.one * puls;
                symbol2X.transform.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 4f) * 18f, 0f);
            }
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
        if (CzyKolizjeWylaczone())
        {
            return;
        }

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

            if (obiekt.transform.lossyScale.z < 20f)
            {
                obiekt.SetActive(false);
            }

            EfektyBonusow.StworzRozblysk(transform.position, new Color(0.35f, 0.95f, 1f), 32, 9f, 0.45f);
            GeneratorPodloza.instancja.WstrzasKamery(0.25f, 0.25f);
            GeneratorPodloza.instancja.PokazPowiadomienieBonusu(
                "BANKA POCHLONELA UDERZENIE!",
                new Color(0.35f, 0.9f, 1f),
                false,
                TypIkonyBonusu.Banka
            );
            OdtworzDzwiek(dzwiekTarczy, 0.8f);
            return;
        }

        EfektyBonusow.StworzRozblysk(transform.position, new Color(1f, 0.35f, 0.2f), 35, 10f, 0.5f);
        OdtworzDzwiek(dzwiekKolizji, 1f);
        GeneratorPodloza.instancja.graSkonczona = true;
    }
}