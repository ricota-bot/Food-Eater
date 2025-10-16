using UnityEngine;
using static UnityEngine.GridBrushBase;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [Header("Settings")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotateAmount;
    float rot;

    private int rotationDirection = 0; // -1 = direita, 1 = esquerda, 0 = parado

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Define direção de rotação com base na metade da tela
            if (mousePosition.x < 0)
            {
                // Tocou no lado esquerdo — alterna entre girar e parar
                rotationDirection = rotationDirection == 1 ? 0 : 1;
            }
            else
            {
                // Tocou no lado direito — alterna entre girar e parar
                rotationDirection = rotationDirection == -1 ? 0 : -1;
            }
        }

        // Continua rotacionando mesmo sem toque
        if (rotationDirection != 0)
        {
            transform.Rotate(0, 0, rotateAmount * rotationDirection);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = transform.up * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Food food))
        {
            Debug.Log($"Other Collider {collision.name}");
            food.Collect();
        }
    }
}
