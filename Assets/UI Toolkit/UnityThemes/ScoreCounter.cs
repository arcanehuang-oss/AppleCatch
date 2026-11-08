using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ScoreCounter : MonoBehaviour
{
    private VisualElement root;
    private Label remainingTime, score;
    [HideInInspector] public static int _score;

    [SerializeField] private float timeLimit;
    private float _targetTime;

    void Awake()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        remainingTime = root.Q<Label>("remainingTime");
        _targetTime = Time.time + timeLimit;
        remainingTime.text = $"Time: { _targetTime - Time.time:F2}";
        score = root.Q<Label>("score");
        _score = 0;
        score.text = $"Score: {_score}";
    }

    void Update()
    {
        remainingTime.text = $"Time: { _targetTime - Time.time:F2}";
        score.text = $"Score: {_score}";
    }
}
