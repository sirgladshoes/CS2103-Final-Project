using UnityEngine;

public static class PixelSizeUtils
{
    public static readonly float PixelSize = 1f / 96f; // 96 pixels per unit

    public static float RoundToPixelSize(float value)
    {
        return Mathf.Round(value / PixelSize) * PixelSize;
    }
}
