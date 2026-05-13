using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    [SerializeField] private string fileName = "save.dat";
    [SerializeField] private bool encryptData;
    [SerializeField] private UI_FadeScreen fadeScreen;

    private GameData gameData;
    private List<ISaveManager> saveManagers;
    private FileDataHandler dataHandler;

    [ContextMenu("Delete save file")]
    public void DeleteSaveData()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        dataHandler.Delete();
        Debug.Log("Save file deleted.");
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 初始化文件处理器
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);

        // 监听场景加载，每次加载新场景后重新分发存档数据
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 每次加载新场景（包括重新开始），刷新管理者列表并加载数据
        RefreshSaveManagersAndLoadGame();
    }

    private void RefreshSaveManagersAndLoadGame()
    {
        saveManagers = FindAllISaveManagers();
        LoadGame();
    }

    public void NewGame()
    {
        gameData = new GameData();
    }

    public void LoadGame()
    {
        // 从硬盘加载
        gameData = dataHandler.Load();

        if (gameData == null)
        {
            NewGame();
        }

        // 将数据分发给所有当前存活的 ISaveManager
        foreach (ISaveManager saveManager in saveManagers)
        {
            saveManager.LoadData(gameData);
        }
    }

    public void SaveGame()
    {
        // 确保 gameData 已存在（避免空引用）
        if (gameData == null)
        {
            gameData = new GameData();
        }

        // 让所有管理器把自身状态写入 gameData
        foreach (ISaveManager saveManager in saveManagers)
        {
            saveManager.SaveData(gameData);
        }

        // 写入硬盘
        dataHandler.Save(gameData);
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private List<ISaveManager> FindAllISaveManagers()
    {
        IEnumerable<ISaveManager> managers = FindObjectsOfType<MonoBehaviour>(true)
            .OfType<ISaveManager>();
        return new List<ISaveManager>(managers);
    }

    public bool HasSavedData()
    {
        if (dataHandler == null)
            dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        return dataHandler.Load() != null;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    public void SaveAndQuit()
    {
        SaveGame();
        PlayerManager.Instance.player.stats.currentHealth = 21474836;
        Time.timeScale = 1.0f;
        StartCoroutine(LoadSceneWithFadeEffect(2f));
    }
    IEnumerator LoadSceneWithFadeEffect(float _delay)
    {
        fadeScreen.FadeOut();

        yield return new WaitForSeconds(_delay);

        SceneManager.LoadScene("MainMenu");
    }
}