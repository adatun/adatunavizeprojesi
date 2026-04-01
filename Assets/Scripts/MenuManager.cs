using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OyunuBaslat()
    {
        SceneManager.LoadScene(1); 
    }

    public void OyundanCik()
    {
        Application.Quit();
        Debug.Log("Oyundan çıkıldı.");
    }
}