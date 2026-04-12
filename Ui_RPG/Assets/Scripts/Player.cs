using UnityEngine;

public class Player : Character
{
    [SerializeField] private Weapon activeWeapon;
    [SerializeField] private Weapon[] weapons;
    private int selectedWeaponID = 0;

   

    //Shield
    private bool shieldActive = false;
    [SerializeField] private float shieldReduction = 0.5f;//decrease dmg
    [SerializeField] private float shieldBreakChance = 0.2f;//chance to break
    
    public string ActiveWeapon
    {
        get { return activeWeapon.weaponName; }
    }
    void Start()
    {
        activeWeapon = weapons[0];
    }

    
    public override void Attack (Character toHit)
    {
        toHit.TakeDamage(activeWeapon);
    }
    public void SwitchWeapon()
    {
        selectedWeaponID = (++selectedWeaponID) %weapons.Length;
        activeWeapon = weapons[selectedWeaponID];

       

        Debug.Log("Switched to: " + activeWeapon.weaponName);
    }

    public string ActiveWeaponName
    {
        get { return activeWeapon.weaponName; }
    }
    public void ToggleShield()
    {
        shieldActive = !shieldActive;
        Debug.Log("Shield: " + (shieldActive ? "ON" : "OFF"));
    }
    public override void TakeDamage(float damage)
    {
        if (shieldActive)
        {
            damage *= shieldReduction;

            if (Random.value < shieldBreakChance)
            {
                shieldActive = false;
                Debug.Log("Shield broke!");
            }
        }
       
        base.TakeDamage(damage);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
