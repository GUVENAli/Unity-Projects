using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RakipAI : MonoBehaviour
{
    public float minHiz = 24f;
    public float maxHiz = 30f;
    public float hedefDegistirmeMesafesi = 8f; // hedefe 8 birim kala diðer hedef bilgisi

    public float seritSapmasi = 2.5f;

    private NavMeshAgent agent;
    private Transform[] checkpointler;

    private int hedefIndex = 0;
    private Vector3 mevcutSapma;

    private YarisciDurum durum;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        durum = GetComponent<YarisciDurum>();
    }

    public void YarisiBaslat(Transform[] cpListesi)
    {
        checkpointler = cpListesi;
        hedefIndex = 0;
        agent.speed = Random.Range(minHiz, maxHiz);

        YeniSapmaBelirle();
        HedefeGit();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (checkpointler == null || checkpointler.Length == 0) return;

        Debug.Log("Durum: " + durum + ", " + durum.yarisiBitirdi);
        if (durum != null && durum.yarisiBitirdi)
        {
            agent.speed = Mathf.Lerp(agent.speed, 0f, Time.deltaTime * 2f);
            return;
        }
        
        /*
        float mesafe = Vector3.Distance(transform.position, checkpointler[hedefIndex].position);
        Debug.Log(mesafe + ", " + checkpointler[hedefIndex].name + ", " + hedefIndex);
        if (mesafe < hedefDegistirmeMesafesi)
        {
            hedefIndex = (hedefIndex + 1) % checkpointler.Length;
            YeniSapmaBelirle();
            HedefeGit();
        }
        */
    }

    void YeniSapmaBelirle()
    {
        float rastgeleX = Random.Range(-seritSapmasi, seritSapmasi);

        mevcutSapma = new Vector3(rastgeleX, 0f, 0f);
    }

    void HedefeGit()
    {
        //Vector3 hedefNokta = checkpointler[hedefIndex].TransformPoint(mevcutSapma);
        Vector3 hedefNokta = checkpointler[hedefIndex].position + (checkpointler[hedefIndex].rotation * mevcutSapma);

        agent.SetDestination(hedefNokta);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (checkpointler == null || checkpointler.Length == 0) return;

        if (other.transform.IsChildOf(checkpointler[0].parent))
        {
            Debug.Log("AI Gecilen Kapi: " + other.name + " | Hedef Kapi: " + checkpointler[hedefIndex].name);
        }

        // Dokunulan obje þu anki hedef checkpoint ise:
        if (other.transform == checkpointler[hedefIndex])
        {
            hedefIndex = (hedefIndex + 1) % checkpointler.Length;
            YeniSapmaBelirle();
            HedefeGit();
        }
    }

}
