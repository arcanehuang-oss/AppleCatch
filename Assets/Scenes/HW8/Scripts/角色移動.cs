using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D))]
public class ClawdController : MonoBehaviour
{
    private static readonly int LandHash = Animator.StringToHash("Land");
    private Rigidbody2D _rigid2D;
    private Animator _ani;

    [Header("遊戲細節調整")]
        [SerializeField] private float jumpForce;
        [SerializeField] private float moveSpeed;

    void Awake()
    {
        _rigid2D = GetComponent<Rigidbody2D>();
        _ani = GetComponent<Animator>();
        InputSystem.EnableDevice(Accelerometer.current); // 加速度計屬於非必要傳感器，因此若要調用必須先將其啟用。
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Cloud"))
        {
            _ani.SetTrigger(LandHash);
            _rigid2D.linearVelocity = Vector2.zero;
            _rigid2D.AddForce(jumpForce * Vector2.up);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Finish")) SceneManager.LoadScene("Victory");
    }

    void Update()
    {
        // 左右傾斜
        float horizontal = Accelerometer.current.acceleration.ReadValue().x;

        // 移動角色
        _rigid2D.AddForce(horizontal * moveSpeed * Vector2.right);

        // 若角色掉落至畫面下方，則重置角色位置。
        if (transform.position.y < -3f) transform.position = Vector3.zero;
    }
}
