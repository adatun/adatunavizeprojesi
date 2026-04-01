using UnityEngine;
using UnityEngine.SceneManagement; 
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public CharacterData veri; 

    [Header("UI Elemanları")]
    public GameObject gameOverPaneli;
    public TextMeshProUGUI canliSkorText;
    public TextMeshProUGUI finalSkorText;
    public TextMeshProUGUI yuksekSkorText;

    private float skor = 0f;
    private bool oyunBittiMi = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        gameOverPaneli.SetActive(false); 
        Time.timeScale = 1f; 
    }

    void Update()
    {
        if (!oyunBittiMi)
        {
            skor += Time.deltaTime; 
            
            if(canliSkorText != null) 
                canliSkorText.text = "SKOR: " + Mathf.FloorToInt(skor).ToString();
        }
    }

    public void OyunBitti()
    {
        if (oyunBittiMi) return;
        oyunBittiMi = true;
        Time.timeScale = 0f; 

        int finalPuan = Mathf.FloorToInt(skor);
        int rekor = PlayerPrefs.GetInt("Highscore", 0);

        if (finalPuan > rekor)
        {
            PlayerPrefs.SetInt("Highscore", finalPuan);
            rekor = finalPuan;
        }

        gameOverPaneli.SetActive(true); 
        if(finalSkorText != null) finalSkorText.text = "Puanın: " + finalPuan.ToString();
        if(yuksekSkorText != null) yuksekSkorText.text = "En Yüksek: " + rekor.ToString();
    }

    public void YenidenBaslat() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}