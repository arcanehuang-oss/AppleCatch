using UnityEngine;

[RequireComponent(typeof(Transform))]
public class 相機跟隨 : MonoBehaviour
{
    [SerializeField] private Transform _player;

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, new(0f, _player.position.y, -1f), 5f * Time.deltaTime);
    }
}
