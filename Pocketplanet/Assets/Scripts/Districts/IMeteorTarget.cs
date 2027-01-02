using UnityEngine;

internal interface IMeteorTarget
{
    Vector2 Position { get; }
    void Remove();
}
