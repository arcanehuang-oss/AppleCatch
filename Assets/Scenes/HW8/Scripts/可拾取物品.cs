using UnityEngine;

public class PickableItem : MonoBehaviour
{
    [SerializeField] private float amplitude;
    [SerializeField] private float speed;

    private Vector3 _startPos;

    private void Awake()
    {
        _startPos = transform.position;
    }

    private void Update()
    {
        transform.position = _startPos + amplitude * Mathf.Sin(Time.time * speed) * Vector3.up;
    }
}