using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicDifficultyScript : MonoBehaviour
{
    //=========================================================== Х
    float currentDifX;
    float difStepX;
    float saveCurrentDifWithAsymptX;
    //=========================================================== Х
    //=========================================================== У
    float currentDifY;
    float difStepY;
    float balkStartY;
    float saveCurrentDifWithAsymptY;
    //=========================================================== У
    //=========================================================== Скорость игры
    //=========================================================== Скорость игры
    //=========================================================== Магическое ускорение
    //=========================================================== Магическое ускорение
    //=========================================================== Тяжесть балки
    float stepAngVel;
    //=========================================================== Тяжесть балки
    //=========================================================== Тяжесть мяча
    float clickControl;
    float stepGBall;
    float clickControlTarget;
    //=========================================================== Тяжесть мяча
    //=========================================================== Редактор
    public GameObject balk;
    public BallScript ballScript;
    public Rigidbody2D ballRB;
    public SpamScript spamScript;
    //=========================================================== Редактор
    private void Awake()
    {
        //=========================================================== Х
        currentDifX = balk.transform.localScale.x - (balk.transform.localScale.y / 2);
        difStepX = 0.97f;
        saveCurrentDifWithAsymptX = balk.transform.localScale.x;
        //=========================================================== Х
        //=========================================================== У
        currentDifY = balk.transform.localScale.y - (balk.transform.localScale.y / 2);
        difStepY = 0.92f;
        saveCurrentDifWithAsymptY = balk.transform.localScale.y;
        balkStartY = balk.transform.localScale.y;
        //=========================================================== У
        //=========================================================== Скорость игры
        Time.timeScale = 1f;
        //=========================================================== Скорость игры
        //=========================================================== Магическое ускорение

        //=========================================================== Магическое ускорение
        //=========================================================== Тяжесть балки
        stepAngVel = 7f;
        //=========================================================== Тяжесть балки
        //=========================================================== Тяжесть мяча
        clickControl = 0f;
        stepGBall = 0.05f;
        clickControlTarget = 1f;
        //=========================================================== Тяжесть мяча
    }
    private void Update()
    {
        ClickControlCheck();
    }
    public void LessWidthBalk(GameObject balk_, out float currentDifWithAsympt_, out float savedResultForY)
    {
        currentDifX = currentDifX * difStepX;
        float balkY = balk_.transform.localScale.y;
        float currentDifWithAsympt = currentDifX + balkStartY / 2;
        balk_.transform.localScale = new Vector2(currentDifWithAsympt, saveCurrentDifWithAsymptY);
        currentDifWithAsympt_ = currentDifWithAsympt;
        savedResultForY = saveCurrentDifWithAsymptY;
        saveCurrentDifWithAsymptX = currentDifWithAsympt;
    }
    public void LessHeightBalk(GameObject balk_, out float currentDifWithAsympt_, out float savedResultForX)
    {
        currentDifY = currentDifY * difStepY;
        float balkX = balk_.transform.localScale.x;
        float currentDifWithAsympt = currentDifY + balkStartY / 2;
        balk_.transform.localScale = new Vector2(saveCurrentDifWithAsymptX, currentDifWithAsympt);
        currentDifWithAsympt_ = currentDifWithAsympt;
        savedResultForX = saveCurrentDifWithAsymptX;
        saveCurrentDifWithAsymptY = currentDifWithAsympt;
    }
    public void MoreGravitationBalk(float aspect)
    {
        if (aspect > 0.4f && aspect < 0.6f)
        {
            spamScript.angularVelocity += stepAngVel;
        }
    }
    public void LessGravitationBall()
    {
        clickControl += Time.deltaTime;
    }
    public void ClickControlCheck()
    {
        if (clickControl > clickControlTarget)
        {
            ballRB.gravityScale += stepGBall;
            ballScript.simulationScript.NewGravitation(ballRB.gravityScale);
            clickControl -= clickControlTarget;
        }
    }
}
