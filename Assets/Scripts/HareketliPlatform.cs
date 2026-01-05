using UnityEngine;

public class HareketliPlatform : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private Vector3 gidilecekYer;
    [SerializeField] private float hiz = 3f;

    private Vector3 baslangicNoktasi;
    private Vector3 hedefNoktasi;

    void Start()
    {
        baslangicNoktasi = transform.position; 
        hedefNoktasi = baslangicNoktasi + gidilecekYer; 
    }

    void Update()
    {
        float zaman = Mathf.PingPong(Time.time * hiz, 1);
        transform.position = Vector3.Lerp(baslangicNoktasi, hedefNoktasi, zaman);
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
        }
    }
    
    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }
}