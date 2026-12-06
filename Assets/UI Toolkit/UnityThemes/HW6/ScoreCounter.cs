using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

[RequireComponent(typeof(UIDocument))]
public class ScoreCounter : MonoBehaviour
{
    // UI 元素
    private VisualElement root, panel;
    private Label remainingTimeLabel, scoreLabel;
    private Button switchScene;
    private DropdownField difficultySelector;

    // 分數與時間限制
    [HideInInspector] public static int score;
    [HideInInspector] public const float timeLimit = 40f;
    [HideInInspector] public static float remainingTime;

    void Awake()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        panel = root.Q<VisualElement>("panel");
        remainingTimeLabel = panel.Q<Label>("remainingTime");
        remainingTimeLabel.text = $"Time: {timeLimit:F2}";
        scoreLabel = panel.Q<Label>("score");
        score = 0;
        scoreLabel.text = $"Score: {score}";
        switchScene = panel.Q<Button>();
        switchScene.RegisterCallback<ClickEvent>(evt =>
        {
            SceneManager.LoadScene("NoBearishCandle!");
        });
        difficultySelector = panel.Q<DropdownField>("difficultySelector");
        difficultySelector.RegisterCallback<ChangeEvent<string>>(evt =>
        {
            switch (evt.newValue)
            {
                case "Easy":
                    ItemSpawner.maxDifficultyBasedSpawnDur = 3f;
                    break;
                case "Medium":
                    ItemSpawner.maxDifficultyBasedSpawnDur = 2f;
                    break;
                case "Hard":
                    ItemSpawner.maxDifficultyBasedSpawnDur = 1.5f;
                    break;
            }
        });

        remainingTime = timeLimit;
    }

    void Update()
    {
        remainingTime -= Time.deltaTime;

        if (remainingTime > 0)
        {
            remainingTimeLabel.text = $"Time: {remainingTime:F2}";
            scoreLabel.text = $"Score: {score}";
        }
        else
        {
            if (Pointer.current.press.wasPressedThisFrame) SceneManager.LoadScene("NoBearishCandle!");

            switchScene.style.display = DisplayStyle.None;
            difficultySelector.style.display = DisplayStyle.None;

            panel.RemoveFromClassList("progressStyle");
            panel.AddToClassList("finishStyle");

            remainingTimeLabel.text = "Time's Up!";
            scoreLabel.text = $"Your Final Score: {score}";
        }
    }
}
