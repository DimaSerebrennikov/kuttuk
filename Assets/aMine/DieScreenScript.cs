using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DieScreenScript : MonoBehaviour
{
    public GameObject stringsPrefab;
    public GameObject mainStrings;
    public AdS ad;
    bool startDie;
    bool alreadyFinished;
    GameObject tempStrings;
    bool isAdShown;
    private void Awake()
    {
        alreadyFinished = false;
        startDie = false;
    }
    public void InitDie(Vector2 positionToDie_)
    {
        if (!startDie)
        {
            tempStrings = Instantiate(stringsPrefab, new Vector2(positionToDie_.x, mainStrings.transform.position.y), Quaternion.identity);
            startDie = true;
        }
    }
    private void Update()
    {
        if (ad.isClosed)
        {
            SceneManager.LoadScene("Main");
        }
        if (startDie && !alreadyFinished)
        {
            tempStrings.transform.localScale = new Vector2(tempStrings.transform.localScale.x + 14f * Time.deltaTime, tempStrings.transform.localScale.y);
            if (tempStrings.transform.localScale.x > 10f)
            {
                alreadyFinished = true;
                if (!isAdShown)
                {
                    isAdShown = true;
                    ad.ShowAd();
                }
            }
        }
    }
}
