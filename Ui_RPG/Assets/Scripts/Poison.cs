using UnityEngine;

public class Poison : Weapon
{
    public float poisonDamage;
    public int poisonCount;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();

    }
    public override float GetDamage()
    {
        float damage = base.GetDamage();

        if (poisonCount > 0 )
        {
            poisonCount--;
            damage += poisonDamage;
            audioManager.PlaySFX(audioManager.attackPoison);
        }
        return damage;


    }
}
