using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveManager
{
    public static GameManager instance;

    private Transform player;

    [SerializeField] private Checkpoint[] checkpoints;
    [SerializeField] private string closestCheckpointLoaded;

    [Header("Lost currency")]
    [SerializeField] private GameObject lostCurrencyPrefab;
    public int lostCurrencyAmount;
    [SerializeField] private float lostCurrencyX;
    [SerializeField] private float lostCurrencyY;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        checkpoints = FindObjectsOfType<Checkpoint>();
        // 监听场景加载完毕，自动刷新
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 场景加载完成后，重新获取当前场景的所有 Checkpoint
        checkpoints = FindObjectsOfType<Checkpoint>();
        player = PlayerManager.Instance != null ? PlayerManager.Instance.player.transform : null;
    }

    private void OnDestroy()
    {
        // 防止内存泄漏，取消监听
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        player = PlayerManager.Instance.player.transform;
    }

    public void RestartScene()
    {
        SaveManager.instance.SaveGame();
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    public void LoadData(GameData _data)
    {

        StartCoroutine(LoadWithDelay(_data));
    }

    private void LoadCheckPoints(GameData _data)
    {
        foreach (KeyValuePair<string, bool> pair in _data.checkpoints)
        {
            foreach (Checkpoint checkpoint in checkpoints)
            {
                if (checkpoint == null) continue;

                if (checkpoint.id == pair.Key && pair.Value == true)
                {
                    checkpoint.ActivateCheckpoint();
                }
            }
        }
    }

    private void LoadLostCurrency(GameData _data)
    {
        lostCurrencyX = _data.lostCurrencyX;
        lostCurrencyY = _data.lostCurrencyY;
        lostCurrencyAmount = _data.lostCurrencyAmount;

        if (lostCurrencyAmount > 0)
        {
            GameObject newLostCurrency = Instantiate(lostCurrencyPrefab, new Vector3(lostCurrencyX, lostCurrencyY), Quaternion.identity);
            newLostCurrency.GetComponent<LostCurrencyController>().currency = lostCurrencyAmount;
        }

        lostCurrencyAmount = 0;
    }

    private IEnumerator LoadWithDelay(GameData _data)
    {
        yield return new WaitForSeconds(.1f);

        LoadCheckPoints(_data);
        
        PlacePlayerAtClosestCheckPoint(_data);
        LoadLostCurrency(_data);
    }



    public void SaveData(GameData _data)
    {
        if (player == null) return;
        _data.lostCurrencyX = player.position.x;
        _data.lostCurrencyY = player.position.y;
        _data.lostCurrencyAmount = lostCurrencyAmount;

        Checkpoint closest = FindClosestCheckpoint();
        if (closest != null)
        {
            _data.closestCheckpointId = closest.id;
        }
        _data.checkpoints.Clear();

        foreach(Checkpoint checkpoint in checkpoints)
        {
            _data.checkpoints.Add(checkpoint.id, checkpoint.activationStatus);
        }
    }

    private void PlacePlayerAtClosestCheckPoint(GameData _data)
    {
        if (player == null) return;
        if (_data.closestCheckpointId == null)
            return;

        if(FindClosestCheckpoint() != null)
            closestCheckpointLoaded = _data.closestCheckpointId;

        foreach (Checkpoint checkpoint in checkpoints)
        {
            if (closestCheckpointLoaded == checkpoint.id)
            {
                player.position = new Vector3(checkpoint.transform.position.x, checkpoint.transform.position.y + 2.5f);
            }
        }
    }
    private Checkpoint FindClosestCheckpoint()
    {
        if (player == null) return null;

        float closestDistance = Mathf.Infinity;
        Checkpoint closestCheckpoint = null;

        foreach (Checkpoint checkpoint in checkpoints)
        {
            float distanceToCheckpoint = Vector2.Distance(player.position, checkpoint.transform.position);

            if(distanceToCheckpoint < closestDistance && checkpoint.activationStatus == true)
            {
                closestDistance = distanceToCheckpoint;
                closestCheckpoint = checkpoint;
            }
        }
        return closestCheckpoint;
    }

    public void PauseGame(bool _pause)
    {
        if (_pause)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }
}