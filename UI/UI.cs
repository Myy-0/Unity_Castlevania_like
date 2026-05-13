using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour, ISaveManager
{
    [Header("End screen")]
    [SerializeField] private UI_FadeScreen fadeScreen;
    [SerializeField] private GameObject endText;
    [SerializeField] private GameObject restartButton;
    [Space]


    [SerializeField] private GameObject characterUI;
    [SerializeField] private GameObject skillTreeUI;
    [SerializeField] private GameObject craftUI;
    [SerializeField] private GameObject optionsUI;

    [SerializeField] private GameObject inGameUI;

    private GameObject now;


    public UI_SkillToolTip skillToolTip;
    public UI_ItemToolTip itemToolTip;
    public UI_StatToolTip statToolTip;
    public UI_CraftWindow craftWindow;


    [SerializeField] private UI_VolumeSlider[] volumeSettings;

    private void Awake()
    {   
        fadeScreen.gameObject.SetActive(true);
        
    }
    IEnumerator DelayedInitialUI()
    {
        SwitchTo(skillTreeUI);
        yield return null; // 等一帧，所有 Awake / Start 都已完成
        // 此时 AudioManager 已经初始化完毕
        SwitchTo(inGameUI);
        now = inGameUI;
    }

    void Start()
    {
        StartCoroutine(DelayedInitialUI());
        
        
    }

    void Update()
    {
        if( now != inGameUI && Input.GetKeyDown(KeyCode.Escape))
        {
            SwitchWithKeyTo(inGameUI);
            return;
        }

        if (Input.GetKeyDown(KeyCode.C))
            SwitchWithKeyTo(characterUI);

        if (Input.GetKeyDown(KeyCode.B))
            SwitchWithKeyTo(craftUI);

        if (Input.GetKeyDown(KeyCode.K))
            SwitchWithKeyTo(skillTreeUI);

        if (Input.GetKeyDown(KeyCode.Escape))
            SwitchWithKeyTo(optionsUI);

    }

    public void SwitchTo(GameObject _menu)
    {

        for(int i = 0; i < transform.childCount; i++)
        {
            bool fadeScreen = transform.GetChild(i).GetComponent<UI_FadeScreen>() != null;
            
            if(fadeScreen == false)
                transform.GetChild(i).gameObject.SetActive(false);
        }
        if(_menu != null)
        {
            AudioManager.instance.PlaySFX(7);
            _menu.SetActive(true);
        }

        if(GameManager.instance != null)
        {
            if (_menu == inGameUI)
                GameManager.instance.PauseGame(false);
            else
                GameManager.instance.PauseGame(true);
        }

    }

    public void SwitchWithKeyTo(GameObject _menu)
    {
        if(_menu != null && _menu.activeSelf)
        {
            _menu.SetActive(false);
            SwitchTo(inGameUI);
            return;
        }
        SwitchTo(_menu);
        now = _menu;
    }


    private void CheckForInGameUI()
    {
        for( int i = 0; i < transform.childCount ; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
                return;
        }

        SwitchTo(inGameUI);
    }

    public void SwitchOnEndScreen()
    {
        fadeScreen.FadeOut();
        StartCoroutine(EndScreenCorutine());
    }

    IEnumerator EndScreenCorutine()
    {
        yield return new WaitForSeconds(1.5f);
        endText.SetActive(true);

        yield return new WaitForSeconds(1.5f);
        restartButton.SetActive(true);
    }

    public void RestartGameButton() => GameManager.instance.RestartScene();

    public void LoadData(GameData _data)
    {
        foreach(KeyValuePair<string,float> pair in _data.volumeSettings)
        {
            foreach(UI_VolumeSlider item in volumeSettings)
            {
                if (item.parametr == pair.Key)
                    item.LoadSlider(pair.Value);
            }
        }

        StartCoroutine(ApplyVolumeFinal());
    }

    private IEnumerator ApplyVolumeFinal()
    {
        yield return null;
        foreach (UI_VolumeSlider item in volumeSettings)
        {
            item.SliderValue(item.slider.value);
        }
    }

    public void SaveData(GameData _data)
    {
        _data.volumeSettings.Clear();

        foreach(UI_VolumeSlider item in volumeSettings)
        {
            _data.volumeSettings.Add(item.parametr, item.slider.value);
        }
    }
}
