using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PremiumActivation : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _premiumText;
    [SerializeField] TextMeshProUGUI _iapName;
    bool _isPremium;
    public bool IsPremium
    {
        get
        {
            return _isPremium;
        }
        set
        {
            _isPremium = value;
            if (value == true)
            {
                PlayerPrefs.SetInt("Premium", 1);
                _premiumText.text = "ads & netcheck were disabled";
                ChangeName();
            }
        }
    }
    void ChangeName()
    {
        _iapName.text = "^^";
    }
    private void Awake()
    {
        if (PlayerPrefs.GetInt("record") >= 25)
        {
            IsPremium = true;
        }
        if (PlayerPrefs.HasKey("Premium"))
        {
            IsPremium = true;
        }
    }
}
