using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToucherScript : MonoBehaviour
{
    //=========================================================== Редактор
    public ToucherGroupScript toucherGroupScript;
    public Transform dot1;
    public Transform dot2;
    public GameObject particle;
    //=========================================================== Редактор
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == SS.ball)
        {
            float distanceTouchPositiontoCurrentPosition = 0;
            Vector2 touchPositionOnLine = new Vector2();
            if (LineIntersectionInSegmentOfSecondLine(
                new Vector2[] { collision.gameObject.transform.position, collision.contacts[0].point },
                new Vector2[] { dot1.position, dot2.position },
                out touchPositionOnLine))
            {
                distanceTouchPositiontoCurrentPosition = Vector2.Distance(touchPositionOnLine, collision.gameObject.transform.position);
            }
            else
            {
                distanceTouchPositiontoCurrentPosition = 9999f;
            }
            Vector2 touchPosition = collision.contacts[0].point;
            // AB отрезок между точками, P - столкновение, d - дистанция
            float dAP = Vector2.Distance(dot1.transform.position, touchPosition);
            float dBP = Vector2.Distance(touchPosition, dot2.transform.position);
            float aspect = dAP / (dAP + dBP);
            toucherGroupScript.collectinfo.Add(CollectInformation(aspect, gameObject.name, distanceTouchPositiontoCurrentPosition, touchPosition));
            toucherGroupScript.readyToProcessInfo = true;
        }
    }
    CollectInfo CollectInformation(float aspect_, string whichSide_, float distanceTouchPositiontoCurrentPosition_, Vector2 touchPosition_)
    {
        CollectInfo collectInfo = new CollectInfo();
        collectInfo.distance = distanceTouchPositiontoCurrentPosition_;
        collectInfo.aspect = aspect_;
        collectInfo.whichSide = whichSide_;
        collectInfo.touchPosition = touchPosition_;
        return collectInfo;
    }


    ///<summary> false if lines are equal </summary>
    bool LineIntersection
        (Vector2[] line1, Vector2[] line2, out Vector2 result)
    {
        float resultX = 0f;
        float resultY = 0f;
        //=========================================================== Line 1
        float x1Line1 = line1[0].x;
        float y1Line1 = line1[0].y;
        float x2Line1 = line1[1].x;
        float y2Line1 = line1[1].y;
        if (x1Line1 == x2Line1)
        {
            resultX = x1Line1;
        }
        if (y1Line1 == y2Line1)
        {
            resultY = y1Line1;
        }
        //=========================================================== Line 1
        //=========================================================== Line 2
        float x1Line2 = line2[0].x;
        float y1Line2 = line2[0].y;
        float x2Line2 = line2[1].x;
        float y2Line2 = line2[1].y;
        if (x1Line2 == x2Line2)
        {
            resultX = x1Line2;
        }
        if (y1Line2 == y2Line2)
        {
            resultY = y1Line2;
        }
        //=========================================================== Line 2
        //=========================================================== y=mx+b
        float m1 = (y2Line1 - y1Line1) / (x2Line1 - x1Line1);
        float b1 = y1Line1 - m1 * x1Line1;
        float m2 = (y2Line2 - y1Line2) / (x2Line2 - x1Line2);
        float b2 = y1Line2 - m2 * x1Line2;
        //=========================================================== y=mx+b
        if (m1 != m2)
        {
            if (resultX == 0f) { resultX = (b2 - b1) / (m1 - m2); }
            if (resultY == 0f) { resultY = m1 * resultX + b1; }
            result = new Vector2(resultX, resultY);
            return true;
        }
        else
        {
            result = Vector2.zero;
            return false;
        }
    }


    ///<summary> false if line1 and line2 dont intersect in their lengthes </summary>
    bool LineIntersectionInSegmentOfSecondLine
        (Vector2[] line1, Vector2[] line2, out Vector2 result)
    {
        float resultX = 0f;
        float resultY = 0f;
        //=========================================================== Line 1
        float x1Line1 = line1[0].x;
        float y1Line1 = line1[0].y;
        float x2Line1 = line1[1].x;
        float y2Line1 = line1[1].y;
        if (x1Line1 == x2Line1)
        {
            resultX = x1Line1;
        }
        if (y1Line1 == y2Line1)
        {
            resultY = y1Line1;
        }
        //=========================================================== Line 1
        //=========================================================== Line 2
        float x1Line2 = line2[0].x;
        float y1Line2 = line2[0].y;
        float x2Line2 = line2[1].x;
        float y2Line2 = line2[1].y;
        if (x1Line2 == x2Line2)
        {
            resultX = x1Line2;
        }
        if (y1Line2 == y2Line2)
        {
            resultY = y1Line2;
        }
        //=========================================================== Line 2
        //=========================================================== y=mx+b
        float m1 = (y2Line1 - y1Line1) / (x2Line1 - x1Line1);
        float b1 = y1Line1 - m1 * x1Line1;
        float m2 = (y2Line2 - y1Line2) / (x2Line2 - x1Line2);
        float b2 = y1Line2 - m2 * x1Line2;
        //=========================================================== y=mx+b
        if (m1 != m2)
        {
            if (resultX == 0f) { resultX = (b2 - b1) / (m1 - m2); }
            if (resultY == 0f) { resultY = m1 * resultX + b1; }
            result = new Vector2(resultX, resultY);
            if (IsPointInsideSegment(resultX, resultY, x1Line2, y1Line2, x2Line2, y2Line2))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            result = new Vector2();
            return false;
        }
        bool IsPointInsideSegment(float x, float y, float startX, float startY, float endX, float endY)
        {
            return x >= Math.Min(startX, endX) && x <= Math.Max(startX, endX) &&
                   y >= Math.Min(startY, endY) && y <= Math.Max(startY, endY);
        }
    }


    //bool DetectPointOfCross(Vector2 curPosition, Vector2 collisionPoint, Vector2 verge1, Vector2 verge2, out Vector2 touchPosition_)
    //{
    //    float x1Line1 = curPosition.x;
    //    float y1Line1 = curPosition.y;
    //    float x2Line1 = collisionPoint.x;
    //    float y2Line1 = collisionPoint.y;

    //    // Координаты точек второй линии
    //    float x1Line2 = verge1.x;
    //    float y1Line2 = verge1.y;
    //    float x2Line2 = verge2.x;
    //    float y2Line2 = verge2.y;

    //    float m1 = (y2Line1 - y1Line1) / (x2Line1 - x1Line1);
    //    float b1 = y1Line1 - m1 * x1Line1;

    //    float m2 = (y2Line2 - y1Line2) / (x2Line2 - x1Line2);
    //    float b2 = y1Line2 - m2 * x1Line2;

    //    if (m1 != m2)
    //    {
    //        float x = (b2 - b1) / (m1 - m2);
    //        float y = m1 * x + b1;
    //        touchPosition_ = new Vector2(x, y);
    //        if (IsPointInsideSegment(x, y, x1Line2, y1Line2, x2Line2, y2Line2))
    //        {
    //            return true;
    //        }
    //        else
    //        {
    //            return false;
    //        }
    //        bool IsPointInsideSegment(float x, float y, float startX, float startY, float endX, float endY)
    //        {
    //            return x >= Math.Min(startX, endX) && x <= Math.Max(startX, endX) &&
    //                   y >= Math.Min(startY, endY) && y <= Math.Max(startY, endY);
    //        }
    //    }
    //    else
    //    {
    //        touchPosition_ = new Vector2();
    //        return false;
    //    }
    //}
}
public class CollectInfo
{
    public Vector2 touchPosition;
    public float distance;
    public float aspect;
    public string whichSide;
}
