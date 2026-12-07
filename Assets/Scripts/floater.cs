using UnityEngine;

public class floater : MonoBehaviour
{
    [SerializeField] private float speed, minSpeed, maxSpeed;
    private Vector3 moveVector = new Vector3();
    private SpriteRenderer spriteRenderer;
    private float outRange;
    void Start()
    {
        outRange = Camera.main.orthographicSize * 2.3f;
        spriteRenderer = GetComponent<SpriteRenderer>();
        Respawn();
    }

    void FixedUpdate()
    {
        transform.position += moveVector;
        spriteRenderer.color = new Vector4(1, 1, 1, 1f + (transform.position.z / 10f));
        if (spriteRenderer.color.a >= 1)
        {
            spriteRenderer.color = new Vector4(1, 1, 1, 0.7f);
        }
        if (transform.position.magnitude > outRange)
        {
            Respawn();
        }
    }
    private void Respawn()
    {
        speed = Random.Range(minSpeed, maxSpeed);
        moveVector = speed * new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)) / 50f;
        transform.position = new Vector3(Random.Range(-15f, 15f), Random.Range(-15f, 15f), Random.Range(-10f, 0f));
        spriteRenderer.color = new Vector4(1, 1, 1, 1f + (transform.position.z / 10f));
    }
}
