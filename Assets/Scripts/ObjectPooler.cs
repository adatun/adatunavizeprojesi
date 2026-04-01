using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public GameObject engelPrefab;
    public int havuzBoyutu = 10;
    
    private List<GameObject> engelHavuzu;
    
    public static ObjectPooler Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        
        engelHavuzu = new List<GameObject>();

        for (int i = 0; i < havuzBoyutu; i++)
        {
            if (engelPrefab != null)
            {
                GameObject obj = Instantiate(engelPrefab);
                obj.SetActive(false);
                engelHavuzu.Add(obj);
            }
        }
    }
    
    
    public GameObject HavuzdanObjeAl()
    {
        foreach (GameObject obj in engelHavuzu)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }
        return null;
    }
}