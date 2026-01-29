using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using TMPro;
using UnityEngine;

public class RecrdScript : MonoBehaviour
{
    public int record;
    public TextMeshPro textField;
    private void Awake()
    {
        record = 0;
    }
    public void AppRecord()
    {
        record++;
        textField.text = record.ToString();
        if (record > PlayerPrefs.GetInt("record"))
        {
            PlayerPrefs.SetInt("record", record);
        }
    }
}
