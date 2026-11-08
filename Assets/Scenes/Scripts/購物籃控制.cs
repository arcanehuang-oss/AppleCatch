using UnityEngine;
using UnityEngine.InputSystem;

public class BasketController : MonoBehaviour
{
    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 clickPos = Pointer.current.position.ReadValue();

            // 從攝影機射向游標點擊位置的射線
            Ray ray = cam.ScreenPointToRay(clickPos);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask: LayerMask.GetMask("Ground")))
            {
                /* 檢測射線 ray 是否有碰撞到物件 (不限制物件和 clickPos 之間的距離，但碰撞到的物件必須是 Ground 層) */
                Debug.DrawRay(
                    ray.origin,
                    ray.direction * 200f,
                    Color.green,
                    3f
                );

                // 將碰撞點的座標加上偏移量以修正籃子的位置和實際 Transform 位置不同的問題
                Vector3 targetPos = new(
                    Mathf.Round(hit.point.x / 10f) * 10 + 10,
                    0,
                    Mathf.Round(hit.point.z / 10f) * 10 + 4
                );

                transform.position = targetPos;
            }
        }
    }
}
