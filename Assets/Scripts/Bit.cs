using UnityEngine;

public class Bit : MonoBehaviour
{
    public bool on, toCenter;
    public float dieTime, alphaPerUnit, alphaPerSecond;
    private float startTime;
    public Vector3 moveVector;
    public Vector4 color = new Vector4();
    private SpriteRenderer spriteRenderer;
    private void Awake()
    {
        startTime = Time.time;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void FixedUpdate()
    {
        if (!on) 
        {
            return;
        }
        transform.position += moveVector * 0.02f;
        spriteRenderer.color = color - new Vector4(0, 0, 0, alphaPerUnit * transform.localPosition.magnitude);
        color -= new Vector4(0, 0, 0, alphaPerSecond * 0.02f);
        spriteRenderer.color = color;
        if (Time.time > dieTime || transform.position.magnitude < 1)
        {
            Destroy(gameObject);
        }
        moveVector -= ((dieTime - Time.time) / (dieTime - startTime)) * 0.3f* transform.position / transform.position.magnitude;
        if (moveVector.magnitude > 4)
        {
            moveVector *= 4 / moveVector.magnitude;
        }
    }
}
