using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D))]
public class ClawdController : MonoBehaviour
{
    private static readonly int LandHash = Animator.StringToHash("Land");
    private Rigidbody2D _rigid2D;
    private Animator _ani;
    private float _smoothHorizontal;

    [Header("遊戲細節調整")]
        [SerializeField] private float jumpForce;
        [SerializeField] private float moveSpeed;

    void Awake()
    {
        _rigid2D = GetComponent<Rigidbody2D>();
        _ani = GetComponent<Animator>();
        InputSystem.EnableDevice(Accelerometer.current);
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
        if (Accelerometer.current == null) return;

        // 左右傾斜
        float horizontal = Accelerometer.current.acceleration.ReadValue().x;

        // 簡易濾波，降低感測器雜訊造成的意外抖動
        _smoothHorizontal = Mathf.Lerp(_smoothHorizontal, horizontal, Time.deltaTime * 5f);

        // 移動角色
        _rigid2D.AddForce(horizontal * moveSpeed * Vector2.right);
    }
}
