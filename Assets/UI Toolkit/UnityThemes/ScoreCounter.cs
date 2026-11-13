using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ScoreCounter : MonoBehaviour
{
    [Header("UI 元素")]
        private VisualElement root, panel;
        private Label remainingTimeLabel, scoreLabel;

    [Header("分數與時間限制")]
        [HideInInspector] public static int score;
        [HideInInspector] public const float timeLimit = 40f;
        private float _targetTime, _remainingTime;

    void Awake()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        panel = root.Q<VisualElement>("panel");
        remainingTimeLabel = panel.Q<Label>("remainingTime");
        _targetTime = Time.time + timeLimit;
        remainingTimeLabel.text = $"Time: {timeLimit:F2}";
        scoreLabel = panel.Q<Label>("score");
        score = 0;
        scoreLabel.text = $"Score: {score}";
    }

    void Update()
    {
        _remainingTime = _targetTime - Time.time;

        if (_remainingTime >= 0)
        {
            remainingTimeLabel.text = $"Time: {_remainingTime:F2}";
            scoreLabel.text = $"Score: {score}";
        }
        else
        {
            panel.RemoveFromClassList("progressStyle");
            panel.AddToClassList("finishStyle");

            remainingTimeLabel.text = "Time's Up!";
            scoreLabel.text = $"Your Final Score: {score}";
        }
    }
}
