using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float hiz = 5f;

    void Update()
    {
        transform.Translate(Vector3.left * hiz * Time.deltaTime);
        
        if (transform.position.x < -15f)
        {
            gameObject.SetActive(false); 
        }
    }
}