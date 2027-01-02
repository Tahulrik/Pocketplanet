/// <summary>Something that can happen once the city is happy enough. Put it next to HappinessEvents and it can be chosen.</summary>
internal interface IHappinessEvent
{
    bool HasHappened { get; }
    void Begin();
}
