
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class StudentController : MonoBehaviour
{
    [Header("Ruch")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Grafika")]
    [SerializeField] private SpriteRenderer studentRenderer;

    [Header("Klatki animacji")]
    [SerializeField] private Sprite[] downSprites = new Sprite[4];
    [SerializeField] private Sprite[] upSprites = new Sprite[4];
    [SerializeField] private Sprite[] leftSprites = new Sprite[4];
    [SerializeField] private Sprite[] rightSprites = new Sprite[4];

    [Header("Animacja")]
    [SerializeField] private float frameTime = 0.14f;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 movement;

    private float animationTimer;
    private int frameIndex;

    private enum Direction
    {
        Down,
        Up,
        Left,
        Right
    }

    private Direction direction = Direction.Down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        moveAction = new InputAction(
            "Move",
            InputActionType.Value
        );

        // Klawisze WASD
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        // Strzalki klawiatury
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        // Gamepad i wirtualny joystick Androida
        moveAction.AddBinding("<Gamepad>/leftStick");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.CanPlay)
        {
            movement = Vector2.zero;
            return;
        }

        movement = moveAction.ReadValue<Vector2>();
        movement = Vector2.ClampMagnitude(movement, 1f);

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.CanPlay)
            return;

        rb.MovePosition(
            rb.position +
            movement * moveSpeed * Time.fixedDeltaTime
        );
    }

    private void UpdateAnimation()
    {
        if (studentRenderer == null)
            return;

        if (movement.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(movement.x) >
                Mathf.Abs(movement.y))
            {
                direction = movement.x > 0
                    ? Direction.Right
                    : Direction.Left;
            }
            else
            {
                direction = movement.y > 0
                    ? Direction.Up
                    : Direction.Down;
            }

            animationTimer += Time.deltaTime;

            if (animationTimer >= frameTime)
            {
                animationTimer = 0f;
                frameIndex = (frameIndex + 1) % 4;
            }
        }
        else
        {
            animationTimer = 0f;
            frameIndex = 1;
        }

        Sprite[] frames = GetFrames();

        if (frames == null || frames.Length == 0)
            return;

        int index = Mathf.Clamp(
            frameIndex, 0, frames.Length - 1
        );

        if (frames[index] != null)
            studentRenderer.sprite = frames[index];
    }

    private Sprite[] GetFrames()
    {
        switch (direction)
        {
            case Direction.Up:
                return upSprites;
            case Direction.Left:
                return leftSprites;
            case Direction.Right:
                return rightSprites;
            default:
                return downSprites;
        }
    }
}