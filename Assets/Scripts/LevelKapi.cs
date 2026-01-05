using UnityEngine;
using UnityEngine.SceneManagement; 
public class LevelKapi : MonoBehaviour
{
    [Header("Ayarlar")]

    private bool kapiyaYakinMi = false; 

    void Update()
    {
        if (kapiyaYakinMi && Input.GetKeyDown(KeyCode.E))
        {
            BolumuDegistir();
        }
    }

    void BolumuDegistir()
    {
        Debug.Log("Diğer bölüme geçiliyor..."); // Test için konsola yazar
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            kapiyaYakinMi = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            kapiyaYakinMi = false;
        }
    }
}