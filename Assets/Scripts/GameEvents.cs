using System;

public enum HitResult { Perfect, Good, Ok }

public static class GameEvents
{
    public static Action<float> OnBeat;
    public static Action<float> OnBeatApproaching;

    public static Action<HitResult, float> OnHit;

    public static Action OnMiss;

    public static Action<int> OnComboChanged;

    public static Action OnComboExpired;

    public static Action<int> OnNitroLayerChanged;

    public static Action<float> OnNitroTick;
}
