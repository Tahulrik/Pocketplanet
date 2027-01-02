using System;
using UnityEngine;

internal sealed class BlockmanPunches : MonoBehaviour
{
    const float Gain = .39f;
    const float Cooldown = .03f;
    const float WindUp = .15f;
    Transform body;
    Transform opponent;
    float side;

    public event Action<Vector3> Landed;

    public void Follow(Transform animatedBody) => body = animatedBody;

    public void Begin(Transform target)
    {
        opponent = target;
        side = Side();
    }

    public void End() => opponent = null;

    void LateUpdate()
    {
        if (!opponent)
            return;

        float current = Side();
        if (current * side < 0)
        {
            AudioManager.Active?.At(Cue.Swipe, body.position, Gain * .45f, Cooldown, skip: WindUp);
            Landed?.Invoke(body.position);
        }
        if (current != 0)
            side = current;
    }

    float Side() => Vector3.Dot(body.position - opponent.position, opponent.right);
}
