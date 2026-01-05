using UnityEngine;
using UnityEngine.SceneManagement; // Sahne değişimi için şart

public class MenuYoneticisi : MonoBehaviour
{
    public void TuslarSahnesineGit()
    {
        SceneManager.LoadScene("ControlsScene"); 
    }
    
    public void OyunuBaslat()
    {
        SceneManager.LoadScene("Level1"); 
    }
    
    public void AnaMenuyeDon()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void OyundanCik()
    {
        Debug.Log("Çıkış Yapıldı");
        Application.Quit();
    }
}