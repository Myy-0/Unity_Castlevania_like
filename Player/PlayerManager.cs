using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour, ISaveManager
{
    public static PlayerManager Instance { get; private set; }

    // 私有字段，可在 Inspector 中拖拽赋值（但不推荐，建议留空由代码自动查找）
    [SerializeField] private Player _player;

    // 对外公开的 player 属性，自动处理空引用
    public Player player
    {
        get
        {
            if (_player == null)
                _player = FindObjectOfType<Player>();
            return _player;
        }
        set => _player = value;
    }

    public int currency;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool HaveEnoughMoney(int _price)
    {
        if (_price > currency)
            return false;

        currency -= _price;
        return true;
    }

    public int GetCurrency() => currency;

    public void LoadData(GameData _data)
    {
        this.currency = _data.currency;
    }

    public void SaveData(GameData _data)
    {
        _data.currency = this.currency;
    }
}