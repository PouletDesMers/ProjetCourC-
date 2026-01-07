using UnityEngine;

public class Speed: MonoBehaviour
{
    public float percent = 0.3f;
    public float speed = 4f;
    private float limitBottom;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        limitBottom = -Camera.main.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position.y < limitBottom)
        {
            Destroy(gameObject);
        }
        else
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            Destroy(gameObject);
        }
    }
}
