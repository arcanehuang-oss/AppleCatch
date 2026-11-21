using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    void Update()
    {
        if (Pointer.current.press.wasPressedThisFrame) SceneManager.LoadScene("HW8");
    }
}
