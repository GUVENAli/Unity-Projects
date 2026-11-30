using UnityEngine;

public class YarisciDurum : MonoBehaviour
{
    public string yarisciAdi;
    public bool oyuncuMu = false;

    [HideInInspector] public int mevcutTur = 1;
    [HideInInspector] public int gecilenCheckPoint = 1;
    [HideInInspector] public float ilerlemePuani = 0f;
    [HideInInspector] public bool yarisiBitirdi = false;
    [HideInInspector] public int bitisSirasi = 0;

    private Transform[] checkPointler;
    private int siradakiCPIndex = 1;
    private int toplamTur;

    public void Baslat(Transform[] cpListesi, int turSayisi)
    {
        checkPointler = cpListesi;
        toplamTur = turSayisi;
        siradakiCPIndex = 1;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (yarisiBitirdi || checkPointler == null || checkPointler.Length == 0) return;

        Transform hedefCP = checkPointler[siradakiCPIndex];

        float mesafe = Vector3.Distance(transform.position, hedefCP.position);

        ilerlemePuani = (gecilenCheckPoint * 1000f) - mesafe;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (yarisiBitirdi || checkPointler == null) return;

        if (oyuncuMu && other.transform.IsChildOf(checkPointler[0].parent))
        {
            Debug.Log("Gecilen Kapi: " + other.name + " | Beklenen Kapi: " + checkPointler[siradakiCPIndex].name);
        }

        if (other.transform == checkPointler[siradakiCPIndex])
        {
            
            gecilenCheckPoint++;
            if (siradakiCPIndex == 0)
            {
                if (mevcutTur >= toplamTur)
                {
                    yarisiBitirdi = true;
                    YarisYoneticisi.Instance.YarisiBitirenEkle(this);
                    return;
                }
                else
                {
                    mevcutTur++;
                }
            }
            siradakiCPIndex = (siradakiCPIndex + 1) % checkPointler.Length;
        }
        
    }

}
