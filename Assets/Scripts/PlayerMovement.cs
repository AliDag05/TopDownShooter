using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private RectTransform _topHudRect;
    [SerializeField] private float _speed = 10.0f;
    
    private Rigidbody2D _rb;

    private Vector2 _moveInput;
    //private Vector2 _lookDir;
    private Vector2 _minBounds;
    private Vector2 _maxBounds;

    private float _halfPlayerSize = 0.15f;

    private void Awake()
    {        
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Camera cam = Camera.main;
        _minBounds = cam.ViewportToWorldPoint(new Vector2(0, 0));
        _maxBounds = cam.ViewportToWorldPoint(new Vector2(1, 1));
        if (_topHudRect != null)
        {
            Vector3[] corners = new Vector3[4];

            Canvas.ForceUpdateCanvases();

            _topHudRect.GetWorldCorners(corners);
            _maxBounds.y = cam.ScreenToWorldPoint(corners[0]).y;
        }
    }

    private void Update()
    {
        //_moveInput.x = Input.GetAxisRaw("Horizontal");
        //_moveInput.y = Input.GetAxisRaw("Vertical");

        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveInput.y = 1f;
            if (Keyboard.current.sKey.isPressed) moveInput.y = -1f;
            if (Keyboard.current.aKey.isPressed) moveInput.x = -1f;
            if (Keyboard.current.dKey.isPressed) moveInput.x = 1f;
        }

        //if (Gamepad.current != null) 
        //{ 
        //    _moveInput = Gamepad.current.leftStick.ReadValue(); 
        //    _lookDir = Gamepad.current.rightStick.ReadValue(); 
        //}

        if (moveInput == Vector2.zero && Gamepad.current != null)
        {
            moveInput = Gamepad.current.leftStick.ReadValue();
        }

        _moveInput = moveInput;

        //Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); 
        //_lookDir = mousePos - transform.position;
    }

    private void FixedUpdate()
    {
        Vector2 velocity = _moveInput.normalized * _speed;
        Vector2 clampedPosition = _rb.position;

        float minX = _minBounds.x + _halfPlayerSize;
        float maxX = _maxBounds.x - _halfPlayerSize;
        float minY = _minBounds.y + _halfPlayerSize;
        float maxY = _maxBounds.y - _halfPlayerSize;

        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);

        if ((clampedPosition.x <= minX && velocity.x < 0f) || (clampedPosition.x >= maxX && velocity.x > 0f))
        {
            velocity.x = 0f;
        }

        if ((clampedPosition.y <= minY && velocity.y < 0f) || (clampedPosition.y >= maxY && velocity.y > 0f))
        {
            velocity.y = 0f;
        }

        _rb.linearVelocity = velocity;
        _rb.position = clampedPosition;
    }

    public void IncreaseSpeed(float amount) => _speed += amount;
}
