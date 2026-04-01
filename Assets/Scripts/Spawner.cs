using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    // Hocanın istediği ScriptableObject bağlantısı burada 
    public CharacterData veri; 
    
    public float yEkseniAraligi = 3f; 

    void Start()
    {
        // Engel üretimini Coroutine ile başlat (Zorunlu sistem) [cite: 41, 42]
        StartCoroutine(EngelUretimDongusu());
    }

    IEnumerator EngelUretimDongusu()
    {
        while (true)
        {
            GameObject yeniEngel = ObjectPooler.Instance.HavuzdanObjeAl();

            if (yeniEngel != null)
            {
                float rastgeleY = Random.Range(-yEkseniAraligi, yEkseniAraligi);
                yeniEngel.transform.position = new Vector3(transform.position.x, rastgeleY, 0);
                yeniEngel.SetActive(true); 
            }
            
            yield return new WaitForSeconds(veri.uretimHizi);
        }
    }
}