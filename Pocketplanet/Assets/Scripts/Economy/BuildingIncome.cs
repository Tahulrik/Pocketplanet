using System;
using System.Collections.Generic;
using System.Globalization;
using Buildings;
using Saving;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Time brings points, more of them in a bigger city. Time away counts too, up to a limit.</summary>
internal sealed class BuildingIncome : MonoBehaviour
{
    const float Interval = 5f;
    const float SecondsPerHour = 3600f;
    const long ShortestAbsence = 60;

    readonly List<Building> standing = new();
    GameHandler game;
    BankEventHandler bank;
    float elapsed = Interval;
    float pot;
    float secondsAway;
    long lastSeen;

    internal int PerHour { get; private set; } = PointRates.PerHour(0);

    bool BankComesFirst => bank != null && bank.OwesPoints;

    void Awake() => game = GetComponent<GameHandler>();

    void Start() => bank = FindAnyObjectByType<BankEventHandler>();

    void Update()
    {
        if (CitySaver.IsLoading)
            return;
        NoticeAbsence(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        elapsed += Time.deltaTime;
        if (elapsed < Interval)
            return;
        Advance(elapsed);
        elapsed = 0f;
    }

    /// <summary>A gap since the last frame, or since the save, means the game was closed or asleep. A clock that was set back leaves none.</summary>
    internal void NoticeAbsence(long now)
    {
        long gap = lastSeen > 0 ? now - lastSeen : 0;
        lastSeen = now;
        if (gap >= ShortestAbsence)
            secondsAway = Mathf.Min(secondsAway + gap, PointRates.MostSecondsAway);
    }

    internal void Advance(float seconds)
    {
        PerHour = PointRates.PerHour(BuildingWorth.OfStandingCity(standing));
        if (game.HasRoomForPoints)
            pot += Earned(seconds);
        if (BankComesFirst)
            return;
        PayTimeAway();
        PayPot();
    }

    float Earned(float seconds) => PerHour * seconds / SecondsPerHour;

    void PayTimeAway()
    {
        int points = Mathf.RoundToInt(Earned(secondsAway));
        secondsAway = 0f;
        if (points > 0)
            AwardToast.ShowTimeAway(transform, BudgetEffects.GivePoints(game, points));
    }

    void PayPot()
    {
        if (pot < 1f)
            return;
        int earned = game.EarnGamePoints((int)pot);
        pot = Mathf.Repeat(pot, 1f);
        if (earned > 0 && standing.Count > 0)
            CoinSymbol.Show(standing[Random.Range(0, standing.Count)]);
    }

    internal void Save(SavedValues to)
    {
        to.Set("pot", pot);
        to.Set("secondsAway", secondsAway);
        to.Set("lastSeen", lastSeen.ToString(CultureInfo.InvariantCulture));
    }

    internal void Load(SavedValues from)
    {
        pot = Mathf.Max(0f, from.Number("pot"));
        secondsAway = Mathf.Clamp(from.Number("secondsAway"), 0f, PointRates.MostSecondsAway);
        lastSeen = long.TryParse(from.Text("lastSeen"), NumberStyles.None, CultureInfo.InvariantCulture, out long seen) ? seen : 0;
    }
}
