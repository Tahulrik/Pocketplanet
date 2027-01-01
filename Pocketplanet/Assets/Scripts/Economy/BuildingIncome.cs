using System;
using System.Collections.Generic;
using Buildings;
using Saving;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Running buildings slowly earn points while the game is open, up to a limit each day.</summary>
internal sealed class BuildingIncome : MonoBehaviour
{
    const float Interval = 5f;
    const float WorthSecondsPerPoint = PointRates.WorthMinutesPerPoint * 60f;

    readonly List<Building> running = new();
    GameHandler game;
    float elapsed;
    float pot;

    internal int EarnedToday { get; private set; }

    void Awake() => game = GetComponent<GameHandler>();

    void Update()
    {
        if (CitySaver.IsLoading)
            return;
        elapsed += Time.deltaTime;
        if (elapsed < Interval)
            return;
        Advance(elapsed);
        elapsed = 0f;
    }

    internal void BeginDay() => EarnedToday = 0;

    internal void Advance(float seconds)
    {
        if (EarnedToday >= PointRates.MostWhilePlaying || !game.HasRoomForPoints)
            return;
        pot += BuildingWorth.OfRunningCity(running) * seconds / WorthSecondsPerPoint;
        if (pot < 1f)
            return;
        int earned = game.EarnGamePoints(Math.Min((int)pot, PointRates.MostWhilePlaying - EarnedToday));
        EarnedToday += earned;
        pot = Mathf.Repeat(pot, 1f);
        if (earned > 0 && running.Count > 0)
            CoinSymbol.Show(running[Random.Range(0, running.Count)]);
    }

    internal void Save(SavedValues to)
    {
        to.Set("pot", pot);
        to.Set("earnedToday", EarnedToday);
    }

    internal void Load(SavedValues from)
    {
        pot = Mathf.Clamp01(from.Number("pot"));
        EarnedToday = Mathf.Max(0, from.Whole("earnedToday"));
    }
}
