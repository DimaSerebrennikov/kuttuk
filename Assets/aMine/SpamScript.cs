using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpamScript : MonoBehaviour
{
    //=========================================================== Редактор
    public GameObject balk;
    public MagicDifficultyScript magicDifficultyScript;
    public RecrdScript recrdScript;
    //=========================================================== Редактор
    public float angularVelocity;
    float balkXStart;
    float balkYStart;
    //=========================================================== Цвет
    public int numberOfColors;
    Color startColor = Color.red; // Начальный цвет
    Color endColor = Color.blue; // Конечный цвет
    private Color[] gradientColors; // Массив с цветами градиента
    //=========================================================== Цвет
    private void Awake()
    {
        balkXStart = balk.transform.localScale.x;
        balkYStart = balk.transform.localScale.y;
        angularVelocity = 16;
        //=========================================================== Цвет
        numberOfColors = 100;
        startColor = new Color32(0xFF, 0x8F, 0x83, 0xFF);
        endColor = new Color32(0x77, 0x18, 0x3F, 0xFF);
        GenerateGradientColors();
        //=========================================================== Цвет
        SpamNewObject("new");
    }

    public void SpamNewObject(string whichSide)
    {
        float randomStartRotation = Random.Range(0f, 360f);
        GameObject newObject = Instantiate(balk, transform.position, Quaternion.Euler(0, 0, randomStartRotation));
        MakeHarder(newObject, whichSide);
        //=========================================================== Цвет
        SpriteRenderer sr = newObject.GetComponent<SpriteRenderer>();
        int randomNumberOfColor = Random.Range(0, numberOfColors);
        sr.color = gradientColors[randomNumberOfColor];
        //=========================================================== Цвет
        //=========================================================== Жёсткое тело
        float randomValue = Random.Range(-1f, 1f);
        Rigidbody2D rb = newObject.GetComponent<Rigidbody2D>();
        rb.AddForce(new Vector2(randomValue, 0), ForceMode2D.Impulse);
        int randomDirectionForAngVel = Random.Range(0, 2);
        if (randomDirectionForAngVel == 0)
        {
            rb.angularVelocity = angularVelocity;
        }
        else
        {
            rb.angularVelocity = -angularVelocity;
        }
        //=========================================================== Жёсткое тело
    }
    public void MakeHarder(GameObject balk_, string whichSide)
    {
        float currentDifWithAsymptX = balkXStart;
        float currentDifWithAsymptY = balkYStart;
        if (whichSide == SS.Up
            || whichSide == SS.Down)
        {
            magicDifficultyScript.LessHeightBalk(balk_, out currentDifWithAsymptY, out currentDifWithAsymptX);
            magicDifficultyScript.LessWidthBalk(balk_, out currentDifWithAsymptX, out currentDifWithAsymptY);
            recrdScript.AppRecord();
        }
        else if (whichSide == SS.Right
            || whichSide == SS.Left)
        {
            magicDifficultyScript.LessWidthBalk(balk_, out currentDifWithAsymptX, out currentDifWithAsymptY);
            recrdScript.AppRecord();
        }
        AdaptKillers(balk_, currentDifWithAsymptX, currentDifWithAsymptY);
    }
    void AdaptKillers(GameObject balk_, float currentDifWithAsympt_X, float currentDifWithAsympt_Y)
    {
        Transform KillLeftDown = balk_.transform.Find("KillLeftDown");
        Transform KillLeftUp = balk_.transform.Find("KillLeftUp");
        Transform KillRightDown = balk_.transform.Find("KillRightDown");
        Transform KillRightUp = balk_.transform.Find("KillRightUp");

        float differenceX = balkXStart / currentDifWithAsympt_X;
        float differenceY = balkYStart / currentDifWithAsympt_Y;

        float x = KillLeftDown.transform.localScale.x;
        float y = KillLeftDown.transform.localScale.y;
        float scaledX = differenceX * x;
        float scaledY = differenceY * y;
        Vector2 stabylizedScale = new Vector2(scaledX, scaledY);
        KillLeftDown.transform.localScale = stabylizedScale;
        KillLeftUp.transform.localScale = stabylizedScale;
        KillRightDown.transform.localScale = stabylizedScale;
        KillRightUp.transform.localScale = stabylizedScale;

        KillLeftDown.localPosition = new Vector2(-0.5f + scaledX / 2, -0.5f + scaledY / 2);
        KillLeftUp.localPosition = new Vector2(-0.5f + scaledX / 2, 0.5f - scaledY / 2);
        KillRightDown.localPosition = new Vector2(0.5f - scaledX / 2, -0.5f + scaledY / 2);
        KillRightUp.localPosition = new Vector2(0.5f - scaledX / 2, 0.5f - scaledY / 2);
    }
    private void GenerateGradientColors()
    {
        gradientColors = new Color[numberOfColors];
        for (int i = 0; i < numberOfColors; i++)
        {
            float t = i / (float)(numberOfColors - 1);
            gradientColors[i] = Color.Lerp(startColor, endColor, t);
        }
    }
}
