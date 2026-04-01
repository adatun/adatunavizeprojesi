using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CharacterData data;
    private Rigidbody2D rb;
    private bool yercekimiAsagiMi = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = data.yercekimiGucu;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            YercekimiDegistir();
        }
    }

    void YercekimiDegistir()
    {
        yercekimiAsagiMi = !yercekimiAsagiMi;
        
        rb.gravityScale = yercekimiAsagiMi ? data.yercekimiGucu : -data.yercekimiGucu;
        
        float yeniZ = yercekimiAsagiMi ? 0 : 180;
        transform.rotation = Quaternion.Euler(0, 0, yeniZ);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.Instance.OyunBitti();
        }
    }
}