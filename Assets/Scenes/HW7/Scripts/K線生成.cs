using System.Collections;
using UnityEngine;

public class CandlestickSpawner : MonoBehaviour
{
    private WaitForSeconds _waitForSeconds = new(1f);
    private Coroutine spawnCoroutine;

    [Header("遊戲細節調整")]
        [SerializeField, Tooltip("每次產生多少掉落物")] private short itemCount;
        [SerializeField, Tooltip("最小隨機掉落間隔")] private float minimumRandomDropDur;
        [SerializeField, Tooltip("最大隨機掉落間隔")] private float maximumRandomDropDur;
        [SerializeField, Tooltip("掉落物產生位置隨機範圍")] private float randomDropRange;

    [Header("障礙物預製體")]
        [SerializeField] private GameObject redCandlestick;
        [SerializeField] private GameObject greenCandlestick;

    IEnumerator Spawn()
    {
        GameObject candleStick;

        while (true)
        {
            for (short i = 0; i < itemCount; ++i)
            {
                candleStick = Instantiate(Random.Range(0, 2) == 0 ? redCandlestick : greenCandlestick);
                candleStick.transform.position = new(Random.Range(-1 * randomDropRange, randomDropRange), 4f, 1f);
                Destroy(candleStick, 3.5f);
            }
            _waitForSeconds = new(Random.Range(minimumRandomDropDur, maximumRandomDropDur));

            yield return _waitForSeconds;
        }
    }

    IEnumerator Start()
    {
        yield return _waitForSeconds;

        spawnCoroutine = StartCoroutine(nameof(Spawn));
    }

    void Update()
    {
        if (Movement.timeLimit <= 5f)
        {
            StopCoroutine(spawnCoroutine);
        }
    }
}
