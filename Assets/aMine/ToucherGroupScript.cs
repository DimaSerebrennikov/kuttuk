using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class ToucherGroupScript : MonoBehaviour
{
    //=========================================================== Редактор
    public GameObject UpCenter;
    public GameObject DownCenter;
    public GameObject LeftCenter;
    public GameObject RightCenter;
    public GameObject particle;
    //=========================================================== Редактор
    //=========================================================== Найти на сцене
    public SpamScript spamScript;
    MagicDifficultyScript magicDifficulty;
    AudioScript audioScript;
    //=========================================================== Найти на сцене
    //=========================================================== Данные для обработки столкновения
    public Vector2 touchPosition;
    public string whichSide;
    public float aspect;
    //=========================================================== Данные для обработки столкновения
    float particleAngVel;
    float particleForce;
    Transform tempLeft;
    Transform tempRight;
    public List<CollectInfo> collectinfo;
    public bool readyToProcessInfo;
    bool once;
    public bool killerHappen;
    private void Awake()
    {
        //=========================================================== Поиск по сцене
        spamScript = FindAnyObjectByType<SpamScript>();
        magicDifficulty = FindAnyObjectByType<MagicDifficultyScript>();
        audioScript = FindAnyObjectByType<AudioScript>();
        //=========================================================== Поиск по сцене
        collectinfo = new List<CollectInfo>();
        readyToProcessInfo = false;
        particleAngVel = 120f;
        particleForce = 3f;
        aspect = 0f;
        whichSide = "";
        once = true;
        killerHappen = false;
    }
    void FixedUpdate()
    {
        if (once
            && readyToProcessInfo
            && collectinfo.Count > 0
            && !killerHappen)
        {
            once = false;
            float minDistance = Mathf.Infinity;
            int saveIndex = 0;
            for (int a = 0; a < collectinfo.Count; a++)
            {
                if (collectinfo[a].distance < minDistance)
                {
                    minDistance = collectinfo[a].distance;
                    saveIndex = a;
                }
            }
            whichSide = collectinfo[saveIndex].whichSide;
            aspect = collectinfo[saveIndex].aspect;
            touchPosition = collectinfo[saveIndex].touchPosition;
            collectinfo.Clear();
            readyToProcessInfo = false;
            MyHit();
        }
    }
    public void MyHit()
    {
        //=========================================================== Настройка соотношения разделения
        float scaleAspectX1 = 1f;
        float scaleAspectY1 = 1f;
        float scaleAspectX2 = 1f;
        float scaleAspectY2 = 1f;
        if (whichSide == SS.Up
            || whichSide == SS.Down)
        {
            scaleAspectX1 = aspect;
            scaleAspectX2 = (1 - aspect);
        }
        else//up, down
        {
            scaleAspectY1 = aspect;
            scaleAspectY2 = (1 - aspect);
        }
        magicDifficulty.MoreGravitationBalk(aspect);
        //=========================================================== Настройка соотношения разделения
        //=========================================================== Инициализация
        GameObject part1 = Instantiate(particle, transform.position, transform.rotation);
        GameObject part2 = Instantiate(particle, transform.position, transform.rotation);
        Color tempColor = gameObject.GetComponent<SpriteRenderer>().color;
        part1.GetComponent<SpriteRenderer>().color = tempColor;
        part2.GetComponent<SpriteRenderer>().color = tempColor;
        part1.transform.localScale = transform.localScale;
        part2.transform.localScale = transform.localScale;
        //=========================================================== Инициализация
        //=========================================================== Размер
        part1.transform.localScale = new(part1.transform.localScale.x * scaleAspectX1, part1.transform.localScale.y * scaleAspectY1);
        part2.transform.localScale = new(part2.transform.localScale.x * scaleAspectX2, part2.transform.localScale.y * scaleAspectY2);
        //=========================================================== Размер
        //=========================================================== Позиция

        void GetLeft()
        {
            if (whichSide == SS.Down)
            {
                tempLeft = LeftCenter.transform;
            }
            if (whichSide == SS.Up)
            {
                tempLeft = RightCenter.transform;
            }
            if (whichSide == SS.Left)
            {
                tempLeft = UpCenter.transform;
            }
            if (whichSide == SS.Right)
            {
                tempLeft = DownCenter.transform;
            }
        }
        void GetRight()
        {
            if (whichSide == SS.Down)
            {
                tempRight = RightCenter.transform;
            }
            if (whichSide == SS.Up)
            {
                tempRight = LeftCenter.transform;
            }
            if (whichSide == SS.Left)
            {
                tempRight = DownCenter.transform;
            }
            if (whichSide == SS.Right)
            {
                tempRight = UpCenter.transform;
            }
        }


        Vector2 Formula(Vector2 A, Vector2 B)
        {
            Vector2 resultPosition = new Vector2();
            Vector2 AB = A - B;  // Вектор AB должен быть направлен от точки transform.position к точке A
            Vector2 AC = touchPosition - (Vector2)A;  // Вектор AC должен быть направлен от точки A к точке touchPosition
            float dotProductABandAC = Vector2.Dot(AB, AC);
            Vector2 normalAB = AB.normalized;
            float distanceAB = AB.magnitude;
            float projectionLength = dotProductABandAC / distanceAB;  // Деление на длину AB, а не умножение

            resultPosition = (Vector2)A + normalAB * projectionLength;  // Используйте "+" для получения проекции
            return resultPosition;
        }
        GetLeft();
        GetRight();
        part1.transform.position = (Formula(tempLeft.position, transform.position) + (Vector2)tempLeft.position) / 2;
        part2.transform.position = (Formula(transform.position, tempRight.position) + (Vector2)tempRight.position) / 2;
        //=========================================================== Позиция
        //=========================================================== Анимация разлёта
        Rigidbody2D rbPart1 = part1.GetComponent<Rigidbody2D>();
        Rigidbody2D rbPart2 = part2.GetComponent<Rigidbody2D>();
        rbPart1.AddForce(new Vector2(-1, 2) * particleForce, ForceMode2D.Impulse);
        rbPart2.AddForce(new Vector2(1, 2) * particleForce, ForceMode2D.Impulse);
        //----------------------------------------------------------- 
        rbPart1.angularVelocity = particleAngVel;
        rbPart2.angularVelocity = -particleAngVel;
        //----------------------------------------------------------- 
        audioScript.PlayRelevantMusic(aspect);
        Destroy(gameObject);
        spamScript.SpamNewObject(whichSide);
        //=========================================================== Анимация разлёта
    }
}
