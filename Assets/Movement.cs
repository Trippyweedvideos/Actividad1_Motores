
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;

    private Rigidbody2D rb;
    private Vector2 movimiento;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float x = 0;
        float y = 0;

        if (Input.GetKey(KeyCode.A))
            x = 1;

        if (Input.GetKey(KeyCode.D))
            x = -1;

        if (Input.GetKey(KeyCode.W))
            y = 1;

        if (Input.GetKey(KeyCode.S))
            y = -1;

        movimiento = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movimiento * velocidad * Time.fixedDeltaTime);
    }
}
