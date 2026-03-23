using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    [SerializeField] private Player player;
    [SerializeField] private Character enemy;

    [SerializeField] private TMP_Text playerName, playerHp, enemyName, enemyHP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("player: " + player.CharName);
        
        UpdateUI();
    }

    private void UpdateUI()
    {
        playerName.text = player.CharName;
        enemyName.text = enemy.CharName;
        playerHp.text = "HP: " + player.health.ToString("F1"); //rounding number up to 1 decimal
        enemyHP.text = "HP: " + enemy.health.ToString("F1");
        playerWeapon.text = player.ActiveWeaponName;
    }
     public void SwitchWeapon()
    {
        player.SwitchWeapon();
        UpdateUI();
    }
    public void AttackButton()
    {
        player.Attack(enemy);
        enemy.Attack(player); 
        UpdateUI();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
