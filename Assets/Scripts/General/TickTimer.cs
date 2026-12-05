using UnityEngine;
using System;

public class TickTimer : MonoBehaviour
{
    /// <summary>
    /// Ticks that run once per 0.1 seconds
    /// </summary>
    public static event Action OnOneTick;
    /// <summary>
    /// Ticks that run once per 0.2 seconds
    /// </summary>
    public static event Action OnTwoTicks;
    /// <summary>
    /// Ticks that run once per 0.3 seconds
    /// </summary>
    public static event Action OnThreeTicks;
    public static event Action UpdateTicks;
    public static event Action FixedUpdateTicks;
    /// <summary>
    /// Ticks that run once per 5 seconds
    /// </summary>
    public static event Action RareTicks;

    public const float one_tick_time = 0.1f;
    public const float two_ticks_time = 0.2f;
    public const float three_ticks_time = 0.3f;
    public const float once_per_sometimes_ticks_time = 5f;

    float tick_timer = 0f;
    float two_ticks_timer = 0f;
    float three_ticks_timer = 0f;
    float once_per_sometimes_ticks_timer = 0f;

    private void Update() {
        tick_timer += Time.unscaledDeltaTime;
        two_ticks_timer += Time.unscaledDeltaTime;
        three_ticks_timer += Time.unscaledDeltaTime;
        once_per_sometimes_ticks_timer += Time.unscaledDeltaTime;

        if (tick_timer >= one_tick_time) {
            tick_timer = 0f;
            OnOneTick?.Invoke();
        }

        if (two_ticks_timer >= two_ticks_time) {
            two_ticks_timer = 0f;
            OnTwoTicks?.Invoke();
        }

        if (three_ticks_timer >= three_ticks_time) {
            three_ticks_timer = 0f;
            OnThreeTicks?.Invoke();
        }

        if (once_per_sometimes_ticks_timer >= once_per_sometimes_ticks_time) {
            once_per_sometimes_ticks_timer = 0f;
            RareTicks?.Invoke();
        }

        UpdateTicks?.Invoke();
    }

    private void FixedUpdate() {
        FixedUpdateTicks?.Invoke();
    }

    //private void OnDisable() => ClearEvents();

    public static void ClearEvents() {
        if (OnOneTick != null && OnOneTick.GetInvocationList().Length > 0) {
            foreach (Delegate d in OnOneTick.GetInvocationList())
                OnOneTick -= (Action)d;
        }

        if (OnTwoTicks != null && OnTwoTicks.GetInvocationList().Length > 0) {
            foreach (Delegate d in OnTwoTicks.GetInvocationList())
                OnTwoTicks -= (Action)d;
        }

        if (OnThreeTicks != null && OnThreeTicks.GetInvocationList().Length > 0) {
            foreach (Delegate d in OnThreeTicks.GetInvocationList())
                OnThreeTicks -= (Action)d;
        }

        if (UpdateTicks != null && UpdateTicks.GetInvocationList().Length > 0) {
            foreach (Delegate d in UpdateTicks.GetInvocationList())
                UpdateTicks -= (Action)d;
        }

        if (FixedUpdateTicks != null && FixedUpdateTicks.GetInvocationList().Length > 0) {
            foreach (Delegate d in FixedUpdateTicks.GetInvocationList())
                FixedUpdateTicks -= (Action)d;
        }

        if (RareTicks != null && RareTicks.GetInvocationList().Length > 0) {
            foreach (Delegate d in RareTicks.GetInvocationList())
                RareTicks -= (Action)d;
        }

        OnOneTick = null;
        OnTwoTicks = null;
        OnThreeTicks = null;
        UpdateTicks = null;
        FixedUpdateTicks = null;
        RareTicks = null;
    }
}
