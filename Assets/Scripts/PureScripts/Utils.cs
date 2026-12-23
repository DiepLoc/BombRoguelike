using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Utils
{
    public const int PixelsPerUnit = 16;

    public static Vector2 GetCellCenterByPosition(Vector2 worldPosition)
    {
        var cellPosX = Mathf.Floor(worldPosition.x);
        var cellPosY = Mathf.Floor(worldPosition.y);

        return new Vector2(cellPosX + 0.5f, cellPosY + 0.5f);
    }

    public static T GetRandomOfList<T>(IList<T> list)
    {
        var randomIndex = Random.Range(0, list.Count());
        return list[randomIndex];
    }

    public static void DebugCheckNull(Object obj, string prefix)
    {
        Debug.Log(prefix + (obj == null));
    }

    public static IEnumerator ScaleOverTime(
        Vector3 startScale,
        Vector3 endScale,
        float duration,
        AnimationCurve curve,
        UnityEngine.Transform transform)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

            float curveValue = curve.Evaluate(t);

            transform.localScale = Vector3.Lerp(
                startScale,
                endScale,
                curveValue
            );

            yield return null;
        }

        transform.localScale = endScale;
    }

    public static Vector3 FindCenter(Vector3[] points)
    {
        var sum = Vector3.zero;
        foreach (var item in points)
        {
            sum += item;
        }
        return sum / points.Length;
    }
}

[System.Serializable]
public class MinMaxFloat
{
    public float min = 1;
    public float max = 1;
}
