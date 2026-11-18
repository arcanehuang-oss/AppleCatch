using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ItemSpawner : MonoBehaviour
{
    [Header("Inspector 元件指定")]
        private AudioSource _audioSource;
        private Camera mainCamera;

    [Header("生成物件與音效功能相關")]
        private Coroutine _spawnCoroutine;
        private WaitForSeconds _waitForSeconds;
        private int _score;
        private const float itemLifetime = 5f;
        private const float _timeLimit = ScoreCounter.timeLimit;
        private readonly Vector3[] _spawnPositions =
        {
            new(-10, 50, -10), new(-10, 50, 0), new(-10, 50, 10),
            new(0, 50, -10),   new(0, 50, 0),   new(0, 50, 10),
            new(10, 50, -10),  new(10, 50, 0),  new(10, 50, 10)
        };

    [Header("模型與音效")]
        [SerializeField] private GameObject applePrefab;
        [SerializeField] private AudioClip appleCatchSFX;
        [SerializeField] private GameObject bombPrefab;
        [SerializeField] private AudioClip bombCatchSFX;

    [Header("關卡細節調整")]
        private const float minDifficultyBasedSpawnDur = 1f; // 最小基於難度掉落間隔
        private float maxDifficultyBasedSpawnDur;            // 最大基於難度掉落間隔
        private float bombSpawnChance;                       // 基於難度炸彈產生比例(0%-100%)

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        mainCamera = Camera.main;

        maxDifficultyBasedSpawnDur = 3f;
        bombSpawnChance = 50f;
    }

    IEnumerator Start()
    {
        _score = 0;

        _spawnCoroutine = StartCoroutine(Spawn());
        yield return new WaitForSeconds(_timeLimit - 3);
        StopCoroutine(_spawnCoroutine);
    }

    void OnCollisionEnter(Collision other)
    {
        other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
        _audioSource.panStereo = ((int)other.transform.position.x) switch
        {
            -10 or -9 => -0.6f, // 更偏向左聲道
            0 => 0f,
            _ => 0.6f           // 更偏向右聲道
        };

        if (other.gameObject.CompareTag("Apple"))
        {
            _audioSource.PlayOneShot(appleCatchSFX);
            ScoreCounter.score = ++_score;
        }
        else if (other.gameObject.CompareTag("Bomb"))
        {
            _audioSource.PlayOneShot(bombCatchSFX, 0.6f);
            ScoreCounter.score = --_score;
            StartCoroutine(Shake(0.12f, 0.5f));
        }

        Destroy(other.gameObject, 0.5f);
    }

    IEnumerator Spawn()
    {
        float durationSeed = 1f;
        int prefabSeed = 100;
        int itemCountSeed = 1;

        _waitForSeconds = new WaitForSeconds(durationSeed);

        while (true)
        {
            // 本輪次可用生成位置清單
            List<Vector3> availablePositions = new(_spawnPositions);

            for (int i = 0; i < itemCountSeed; ++i)
            {
                // 隨機選一個位置
                int positionIndex = Random.Range(0, availablePositions.Count);
                Vector3 spawnPosition = availablePositions[positionIndex];

                GameObject item = Instantiate(
                    i == 0 && prefabSeed >= bombSpawnChance ? applePrefab : bombPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                // 用過就移除
                availablePositions.RemoveAt(positionIndex);

                // 存活超時則自動銷毀
                Destroy(item, itemLifetime);
            }

            yield return _waitForSeconds;

            durationSeed = Random.Range(minDifficultyBasedSpawnDur, maxDifficultyBasedSpawnDur);
            prefabSeed = Random.Range(0, 101);

            // 根據分數調整掉落間隔與炸彈產生比例
            if (_score == 8)
            {
                maxDifficultyBasedSpawnDur = 1.5f;
                bombSpawnChance = 0f;
            }
            else if (_score == 4)
            {
                maxDifficultyBasedSpawnDur = 2f;
                bombSpawnChance = 25f;
            }
            else if (_score >= 2) itemCountSeed = Random.Range(1, 4);

            _waitForSeconds = new WaitForSeconds(durationSeed);
        }
    }

    IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPos = mainCamera.transform.position;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            mainCamera.transform.position =
                originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.position = originalPos;
    }
}