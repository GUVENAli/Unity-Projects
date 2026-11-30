using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;

public class YarisYoneticisi : MonoBehaviour
{
    public static YarisYoneticisi Instance;

    public GameObject takipKamerasiObjesi;

    public int toplamTur = 1;
    public Transform checkpointAnaObje;
    public GameObject[] rakipPrefablari;
    public Transform[] rakipBaslangicNoktalari;

    public TextMeshProUGUI siralamaText, turText, bitisSonucText;
    public GameObject bitisPaneli;
    private Transform[] checkpointler;
    private List<YarisciDurum> tumYariscilar = new List<YarisciDurum>();
    private List<YarisciDurum> bitirenlerListesi = new List<YarisciDurum>();

    private YarisciDurum oyunDurumu;

    private void Awake()
    {
        Instance = this; // yukaridaki ozelliklere gore basla
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (bitisPaneli != null) bitisPaneli.SetActive(false);

        int cpSayisi = checkpointAnaObje.childCount;
        
        checkpointler = new Transform[cpSayisi];

        for (int i = 0; i < cpSayisi; i++)
        {
            checkpointler[i] = checkpointAnaObje.GetChild(i);
        }

        Invoke(nameof(YarisiKur), 0.1f); // 0.1f sonra baslat, sureli cagirma
    }

    void YarisiKur()
    {
        WheelCarController oyuncuKontrolcu = FindFirstObjectByType<WheelCarController>();
        if (oyuncuKontrolcu != null)
        {
            GameObject oyuncuObj = oyuncuKontrolcu.gameObject;
            CinemachineHedefBagla(oyuncuObj.transform);
            oyunDurumu = oyuncuObj.GetComponent<YarisciDurum>();

            if (oyunDurumu == null) oyunDurumu = oyuncuObj.AddComponent<YarisciDurum>();
            oyunDurumu.yarisciAdi = "Sen";
            oyunDurumu.oyuncuMu = true;
            oyunDurumu.Baslat(checkpointler, toplamTur);
            tumYariscilar.Add(oyunDurumu);
        }
        else
        {
            Debug.LogError("Oyuncu Yok!");
        }

        if (rakipBaslangicNoktalari != null && rakipPrefablari != null && rakipPrefablari.Length > 0)
        {
            for (int i = 0; i < rakipBaslangicNoktalari.Length; i++)
            {
                GameObject rastgeleRakip = rakipPrefablari[Random.Range(0, rakipPrefablari.Length)];
                GameObject rakipObj = Instantiate(rastgeleRakip, rakipBaslangicNoktalari[i].position, rakipBaslangicNoktalari[i].rotation);

                YarisciDurum rakipDurum = rakipObj.GetComponent<YarisciDurum>();

                if (rakipDurum == null) rakipDurum = rakipObj.AddComponent<YarisciDurum>();

                rakipDurum.yarisciAdi = "Rakip #" + (i + 1);
                rakipDurum.oyuncuMu = false;
                rakipDurum.Baslat(checkpointler, toplamTur);

                tumYariscilar.Add(rakipDurum);
                RakipAI ai = rakipObj.GetComponent<RakipAI>();
                if (ai != null) ai.YarisiBaslat(checkpointler);
            }
        }
    }

    void CinemachineHedefBagla(Transform hedefArac)
    {
        if (takipKamerasiObjesi == null) return;

        Component cmCam = takipKamerasiObjesi.GetComponent("CinemachineCamera");

        if (cmCam != null)
        {
            PropertyInfo followProp = cmCam.GetType().GetProperty("Follow");
            PropertyInfo lookAtProp = cmCam.GetType().GetProperty("LookAt");

            if (followProp != null && followProp.CanWrite)
                followProp.SetValue(cmCam, hedefArac);

            if (lookAtProp != null && lookAtProp.CanWrite)
                lookAtProp.SetValue(cmCam, hedefArac);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (oyunDurumu == null) return;

        /*
        var aktifSiralama = tumYariscilar
                            .Where(y => !y.yarisiBitirdi)
                            .OrderByDescending(y => y.ilerlemePuani)
                            .ToList();
        int anlikSira = bitirenlerListesi.Count + aktifSiralama.IndexOf(oyunDurumu) + 1;
        */
        var genelSiralama = tumYariscilar
                        .OrderByDescending(y => y.ilerlemePuani)
                        .ToList();

        int anlikSira = genelSiralama.IndexOf(oyunDurumu) + 1;
        if (!oyunDurumu.yarisiBitirdi)
        {
            if (siralamaText != null) siralamaText.text = anlikSira + " / " + tumYariscilar.Count;
            if (turText != null) turText.text = "TUR: " + oyunDurumu.mevcutTur + " / " + toplamTur;
        }
    }

    public void YarisiBitirenEkle(YarisciDurum bitiren)
    {
        if (bitirenlerListesi.Contains(bitiren)) return;
        bitirenlerListesi.Add(bitiren);
        bitiren.bitisSirasi = bitirenlerListesi.Count;
       
        if (bitiren.oyuncuMu || (bitisPaneli != null && bitisPaneli.activeSelf))
        {
            
            BitisEkraniGoster();
        }
    }

    void BitisEkraniGoster()
    {
        if (bitisPaneli == null) return;

        bitisPaneli.SetActive(true);

        string tablo = "YARIÞ SONUÇLARI\n\n";

        for (int i = 0; i < bitirenlerListesi.Count; i++)
        {
            tablo += (i + 1) + ". " + bitirenlerListesi[i].yarisciAdi + "\n";
        }

        var bitirmeyenler = tumYariscilar
                            .Where(y => !y.yarisiBitirdi)
                            .OrderByDescending(y => y.ilerlemePuani)
                            .ToList();

        for (int i = 0; i < bitirmeyenler.Count; i++)
        {
            int sira = bitirenlerListesi.Count + i + 1;
            tablo += sira + ". " + bitirmeyenler[i].yarisciAdi + " (Yarisiyor...)\n";

        }

        if (bitisSonucText != null) bitisSonucText.text = tablo;
    }

}
