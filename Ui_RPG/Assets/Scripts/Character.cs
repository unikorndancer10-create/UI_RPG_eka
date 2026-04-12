using UnityEngine;

public abstract class Character : MonoBehaviour
{
    public float health;
    [SerializeField] private string charName;
    AudioManager audioManager;
    public string CharName
    {
        get { return charName; }
    }

    public float Health
    {
        get { return health; }
        set { health = Mathf.Max(0, value); }
    }
    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();

    }
    public abstract void Attack(Character toHit);
    public virtual void TakeDamage(float damage)
    {
        health = health - damage;
        audioManager.PlaySFX(audioManager.hurt);
        Debug.Log(charName + " got hit for " + damage + "damage!" + "Curent health: " + health);
    }

    public void TakeDamage(Weapon weapon)
    {
        float damage = weapon.GetDamage();
       TakeDamage(damage);
    }

    public bool IsDead()
    {
        return health <= 0;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
