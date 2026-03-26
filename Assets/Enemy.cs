using UnityEngine;

public class Enemy : MonoBehaviour
{
    float speed;

    void Start()
    {
        speed = Random.Range(2f, 4f);
    }

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        // hapus kalau keluar layar
        if (transform.position.y < -7)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.instance.GameOver();
        }
    }
}