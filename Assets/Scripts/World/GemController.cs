using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(MeshRenderer))]
public class GemController : MonoBehaviour
{
    [Header("Question Data")]
    public Question linkedQuestion;

    [Header("Visual")]
    public Color gemColor = Color.yellow;
    public float spinSpeed = 90f;
    public float floatAmp = 0.20f;
    public float floatFreq = 2f;

    [Header("Light")]
    public float lightIntensity = 0.8f;
    public float lightRange = 3f;

    private bool triggered = false;
    private float baseY;
    private MeshRenderer meshRend;
    private Light gemLight;

    void Start()
    {
        baseY = transform.position.y;
        meshRend = GetComponent<MeshRenderer>();

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = gemColor;
        mat.SetFloat("_Metallic", 0.8f);
        mat.SetFloat("_Smoothness", 0.9f);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", gemColor * 0.4f);
        meshRend.material = mat;

        gemLight = gameObject.AddComponent<Light>();
        gemLight.color = gemColor;
        gemLight.intensity = lightIntensity;
        gemLight.range = lightRange;

        GetComponent<SphereCollider>().isTrigger = true;

        AddRing();
    }

    void Update()
    {
        if (triggered) return;

        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        if (linkedQuestion != null)
        {
            float y = baseY + Mathf.Sin(Time.time * floatFreq + linkedQuestion.id) * floatAmp;
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (GameManager.Instance != null)
            GameManager.Instance.CollectGem(linkedQuestion, this);
    }

    public void CollectSuccessfully()
    {
        gameObject.SetActive(false);
    }

    public void ResetIfWrong()
    {
        triggered = false;
    }

    void AddRing()
    {
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Ring";
        ring.transform.SetParent(transform);
        ring.transform.localPosition = Vector3.zero;
        ring.transform.localScale = new Vector3(1.6f, 0.02f, 1.6f);

        Destroy(ring.GetComponent<Collider>());

        Material ringMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        Color c = gemColor;
        c.a = 0.3f;
        ringMat.color = c;
        ringMat.SetFloat("_Surface", 1f);
        ring.GetComponent<Renderer>().material = ringMat;
    }
}