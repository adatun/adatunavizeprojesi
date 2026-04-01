using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float kaymaHizi = 3f;
    private float resimGenisligi;

    void Start()
    {
        resimGenisligi = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        transform.Translate(Vector3.left * kaymaHizi * Time.deltaTime);
        
        if (transform.position.x <= -resimGenisligi)
        {
            Vector3 yeniPozisyon = new Vector3(transform.position.x + resimGenisligi * 2f, transform.position.y, transform.position.z);
            transform.position = yeniPozisyon;
        }
    }
}