using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GreenCandlestick : MonoBehaviour
{
    private Transform player;

    void Awake()
    {
        player = GameObject.Find("Character").transform;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform == player)
        {
            float loss = Random.Range(1000f, 100000f);
            Movement.Score -= loss;

            Destroy(this.gameObject);
        }
    }
}
