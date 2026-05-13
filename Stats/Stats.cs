using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Stats
{

    [SerializeField]private int basevalue;

    public List<int> modifiers;
    public int GetValue() 
    {
        int finalvalue = basevalue;
        foreach (int modifier in modifiers) {
            finalvalue += modifier;
        }
        return finalvalue; 
    }

    public void SetDefaultValue(int _value)
    {
        basevalue = _value;
    }

    public void AddModifier(int _modifier)
    {
        modifiers.Add(_modifier);
    }

    public void RemoveModifier(int _modifier)
    {
        modifiers.Remove(_modifier);
    }


}
