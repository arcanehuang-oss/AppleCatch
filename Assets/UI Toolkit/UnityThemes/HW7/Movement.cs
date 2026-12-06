using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

[RequireComponent(typeof(UIDocument))]
public class Movement : MonoBehaviour
{
    // UI 相關元素
    private VisualElement root, panel, overlay;
    private Image leftButtonImage, rightButtonImage;
    private FilledImageElement hollowRing;
    private Label finalScoreLabel;
    private Button switchScene;

    // 私有 UI 邏輯
    private const float _originalScore = 1000000f; // 初始分數
    private static float _score;                   // 當前分數，分數的增減邏輯由各障礙物負責
    [SerializeField] private Transform _player;    // 當玩家位置會被按鈕遮擋時，需要調整按鈕透明度

    // 向其他腳本公開的變數
    [Tooltip("遊戲結束倒計時")] public static float timeLimit;
    [HideInInspector, Tooltip("左移按鈕是否被按下")] public static bool isLeftButtonPressed;
    [HideInInspector, Tooltip("右移按鈕是否被按下")] public static bool isRightButtonPressed;
    [HideInInspector, Tooltip("當前分數，分數的增減邏輯由各障礙物負責")] public static float Score
    {
        get => _score;
        set => _score = value;
    }

    void Awake()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        panel = root.Q<VisualElement>(name: "panel");
        overlay = root.Q<VisualElement>(name: "overlay");
        leftButtonImage = panel.Q<Image>(name: "leftButton");
        rightButtonImage = panel.Q<Image>(name: "rightButton");
        hollowRing = panel.Q<FilledImageElement>(name: "hollowRing");
        switchScene = panel.Q<Button>();
        timeLimit = 30f;
        finalScoreLabel = overlay.Q<Label>();
        isLeftButtonPressed = isRightButtonPressed = false;
        _score = _originalScore;
        hollowRing.FillAmount = _score / _originalScore;

        leftButtonImage.RegisterCallback<PointerDownEvent>(evt =>
        {
            leftButtonImage.CapturePointer(evt.pointerId);

            isLeftButtonPressed = true;
            leftButtonImage.style.scale = new Vector3(0.8f, 0.8f, 1f);
        });

        leftButtonImage.RegisterCallback<PointerUpEvent>(evt =>
        {
            leftButtonImage.ReleasePointer(evt.pointerId);

            isLeftButtonPressed = false;
            leftButtonImage.style.scale = new Vector3(1f, 1f, 1f);
        });

        rightButtonImage.RegisterCallback<PointerDownEvent>(evt =>
        {
            rightButtonImage.CapturePointer(evt.pointerId);

            isRightButtonPressed = true;
            rightButtonImage.style.scale = new Vector3(0.8f, 0.8f, 1f);
        });

        rightButtonImage.RegisterCallback<PointerUpEvent>(evt =>
        {
            rightButtonImage.ReleasePointer(evt.pointerId);

            isRightButtonPressed = false;
            rightButtonImage.style.scale = new Vector3(1f, 1f, 1f);
        });

        switchScene.RegisterCallback<ClickEvent>(evt =>
        {
            SceneManager.LoadScene("HW8");
        });
    }

    void Update()
    {
        if (timeLimit > 0f)
        {
            timeLimit -= Time.deltaTime;
            hollowRing.FillAmount = Mathf.Clamp01(_score / _originalScore);

            if (_player.position.x > 5.3f) rightButtonImage.style.opacity = 0.5f;
            else rightButtonImage.style.opacity = 1f;

            if (_player.position.x < -5.3f) leftButtonImage.style.opacity = 0.5f;
            else leftButtonImage.style.opacity = 1f;
        }
        else
        {
            if (Pointer.current.press.wasPressedThisFrame) SceneManager.LoadScene("HW8");

            panel.style.opacity = 0;
            finalScoreLabel.text = "Your final total assets are left with\n¥" + _score + " !";
            overlay.RemoveFromClassList("beginStyle");
            overlay.AddToClassList("finalStyle");
        }
    }
}
