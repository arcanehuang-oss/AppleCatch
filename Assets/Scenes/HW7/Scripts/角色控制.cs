using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField, Tooltip("角色的移動速度")] private float speed;

    void Move()
    {
        if (Movement.isLeftButtonPressed && transform.position.x > -8f)
        {
            transform.position += speed * Time.deltaTime * Vector3.left;
            transform.rotation = new(0, 0, 0, 0);
        }
        else if (Movement.isRightButtonPressed && transform.position.x < 8f)
        {
            transform.position += speed * Time.deltaTime * Vector3.right;
            transform.rotation = new(0, 180, 0, 0);
        }
    }

    void Update()
    {
        Move();
    }
}
