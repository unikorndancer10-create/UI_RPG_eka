using UnityEngine;

public class Player : Character
{
    [SerializeField] private Weapon activeWeapon;
    [SerializeField] private Weapon[] weapons;

    private int selectedWeaponID = 0;
    public string ActiveWeapon
    {
        get { return activeWeapon.weaponName; }
    }

    public override void Attack (Character toHit)
    {
        toHit.TakeDamage(activeWeapon);
    }
    public void SwitchWeapom()
    {
        selectedWeaponID = (++selectedWeaponID) %weapons.Length;
        activeWeapon = weapons[selectedWeaponID];
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeWeapon = weapons[0];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
