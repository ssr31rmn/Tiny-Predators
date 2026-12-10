using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(0)] private int sizeLevel = 2;

    private Rigidbody2D rigidbody2D;
    private Vector3 visualRootScale;

    public int SizeLevel => sizeLevel;
    public bool IsAlive { get; private set; } = true;

    public void IncreaseSizeLevel()
    {
        sizeLevel++;
    }

    public void Die()
    {
        IsAlive = false;
        enabled = false;
    }

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (visualRoot != null)
        {
            visualRootScale = visualRoot.localScale;
        }
    }

    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        float horizontal =
            Input.GetKey(KeyCode.A) ? -1f :
            Input.GetKey(KeyCode.D) ? 1f :
            Input.GetAxisRaw("Horizontal");

        float vertical =
            Input.GetKey(KeyCode.S) ? -1f :
            Input.GetKey(KeyCode.W) ? 1f :
            Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(horizontal, vertical);

        Vector2 movement = input.sqrMagnitude > 1f
            ? input.normalized
            : input;

        if (visualRoot != null && movement.x != 0f)
        {
            float facing = movement.x < 0f ? -1f : 1f;
            visualRoot.localScale = new Vector3(
                Mathf.Abs(visualRootScale.x) * facing,
                visualRootScale.y,
                visualRootScale.z);
        }
        else if (spriteRenderer != null)
        {
            if (movement.x < 0f)
            {
                spriteRenderer.flipX = true;
            }
            else if (movement.x > 0f)
            {
                spriteRenderer.flipX = false;
            }
        }

        transform.Translate(
            (Vector3)(movement * moveSpeed * Time.deltaTime),
            Space.World);
    }
}
