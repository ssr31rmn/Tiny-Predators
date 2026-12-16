using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(0)] private int sizeLevel = 1;

    private Rigidbody2D rigidbody2D;
    private Vector2 pendingMovement;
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
        if (!IsAlive || Time.timeScale <= 0f)
        {
            pendingMovement = Vector2.zero;
            return;
        }

        Vector2 input = Vector2.zero;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            float horizontal =
                keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? -1f :
                keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f :
                0f;
            float vertical =
                keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? -1f :
                keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f :
                0f;

            input = new Vector2(horizontal, vertical);
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null)
        {
            Vector2 gamepadInput = gamepad.leftStick.ReadValue();
            if (gamepadInput.sqrMagnitude > input.sqrMagnitude)
            {
                input = gamepadInput;
            }
        }

        pendingMovement = input.sqrMagnitude > 1f
            ? input.normalized
            : input;

        if (visualRoot != null && pendingMovement.x != 0f)
        {
            float facing = pendingMovement.x < 0f ? -1f : 1f;
            visualRoot.localScale = new Vector3(
                Mathf.Abs(visualRootScale.x) * facing,
                visualRootScale.y,
                visualRootScale.z);
        }
        else if (spriteRenderer != null)
        {
            if (pendingMovement.x < 0f)
            {
                spriteRenderer.flipX = true;
            }
            else if (pendingMovement.x > 0f)
            {
                spriteRenderer.flipX = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!IsAlive || rigidbody2D == null)
        {
            return;
        }

        if (pendingMovement.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        Vector2 nextPosition = rigidbody2D.position + pendingMovement * (moveSpeed * Time.fixedDeltaTime);
        rigidbody2D.MovePosition(nextPosition);
    }
}
