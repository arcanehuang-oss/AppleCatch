using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RedCandlestick : MonoBehaviour
{
    private GameObject _candlestick;
    private Rigidbody2D _rigidbody2D;

    private Transform player;
    [SerializeField] private GameObject greenCandlestick;

    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Character").transform;
    }

    void Update()
    {
        if (Mathf.Abs(transform.position.x - player.position.x) <= 1.15f && Vector3.Distance(transform.position, player.position) <= 2f)
        {
            _candlestick = Instantiate(greenCandlestick);
            _candlestick.transform.position = transform.position;
            _candlestick.GetComponent<Rigidbody2D>().linearVelocity = _rigidbody2D.linearVelocity;

            Destroy(this.gameObject);
        }
    }
}
