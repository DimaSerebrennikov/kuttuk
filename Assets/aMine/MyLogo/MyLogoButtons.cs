using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MyLogoButtons : MonoBehaviour
{
    public void PP()
    {
        Application.OpenURL("https://github.com/SereDimCode/Privacy-Policy/blob/main/KuttukPP.md");
    }
    public void Feedback()
    {
        Application.OpenURL("mailto:seredimm@gmail.com?subject=Feedback");
    }
}