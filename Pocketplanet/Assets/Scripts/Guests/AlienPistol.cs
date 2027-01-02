using Citizens;
using Military;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class AlienPistol : MonoBehaviour
{
    const float Range = 2.4f;
    const float Reload = 3;
    Citizen_Guest alien;
    EffectMesh weapon;
    float next;
    float flash;
    Vector3 hit;

    void Start()
    {
        alien = GetComponent<Citizen_Guest>();
        weapon = EffectMesh.Create(transform, "Laser pistol", 4001);
        next = Time.time + Random.value;
    }

    void LateUpdate()
    {
        if (Saving.CitySaver.IsLoading || alien.inBuilding || alien.Travel.Riding || alien.isStunned
            || alien.stats.CurrentStatus != Status.Alive || !transform.GetChild(0).gameObject.activeInHierarchy)
        {
            weapon.gameObject.SetActive(false);
            return;
        }
        if (Time.time >= next)
        {
            next = Time.time + .5f;
            if (ZombieSickness.Nearest(transform.position, Range) is { } patient)
            {
                Shoot(patient.transform.position + patient.transform.up * .08f);
                patient.Sickness.KnockOut();
            }
            else
                foreach (var monster in Threats.Loose)
                    if (Threats.IsInSight(monster) && (monster.transform.position - transform.position).sqrMagnitude <= Range * Range)
                    {
                        Shoot(monster.transform.position + monster.transform.up * .8f);
                        ArmyRules.Hurt(monster, 1.5f);
                        break;
                    }
        }
        weapon.gameObject.SetActive(Time.time < flash);
        if (weapon.gameObject.activeSelf)
            Draw();
    }

    void Shoot(Vector3 place)
    {
        hit = place;
        flash = Time.time + .28f;
        next = Time.time + Reload;
        CityAudio.Current?.At(CityCue.Rifle, transform.position, .14f, .4f);
    }

    void Draw()
    {
        Vector2 end = transform.InverseTransformPoint(hit);
        float side = Mathf.Sign(end.x);
        Vector2 muzzle = new(.11f * side, .09f);
        var normal = Vector2.Perpendicular((end - muzzle).normalized) * .014f;
        weapon.Quad(muzzle - normal, muzzle + normal, end + normal, end - normal, new Color32(95, 254, 199, 215));
        weapon.Block(new Vector2(side * .06f, .077f), .028f, .046f, new Color32(38, 40, 78, 255));
        weapon.Block(muzzle * .8f + Vector2.up * .02f, .084f, .035f, new Color32(85, 68, 140, 255));
        weapon.Block(muzzle, .026f, .022f, new Color32(235, 255, 175, 255));
        weapon.Present();
    }
}
