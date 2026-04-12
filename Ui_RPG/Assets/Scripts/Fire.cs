using UnityEngine;

public class Fire : Weapon
{
    [SerializeField] private float burnDamage = 5f;
    [SerializeField] private int burnTurns = 2;

    private int currentBurnTurns;

    public override float GetDamage()
    {
        float damage = base.GetDamage();

        if (currentBurnTurns < burnTurns)
        {
            damage += burnDamage;
            currentBurnTurns++;
            Debug.Log("Burn damage applied!");
        }

        return damage;
    }
}
