using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    [SerializeField] private Player player;
    AudioManager audioManager;

    //Enemies
    [SerializeField] private Character enemy;
    [SerializeField] private Character[] enemies;
    private int currentEnemyIndex = 0;

    //Ui text
    [SerializeField] private TMP_Text playerName, playerHp, enemyName, enemyHP, levelText;

    [SerializeField] private TMP_Text playerWeapon;

    [SerializeField] private GameObject gameOverPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("player: " + player.CharName);
        enemy = enemies[currentEnemyIndex];
        UpdateUI();
    }
    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();

    }
    private void UpdateUI()
    {
        playerName.text = player.CharName;
        enemyName.text = enemy.CharName;
        playerHp.text = "HP: " + player.health.ToString("F1"); //rounding number up to 1 decimal
        enemyHP.text = "HP: " + enemy.health.ToString("F1");
        levelText.text = "Level: " + (currentEnemyIndex + 1);
        playerWeapon.text = player.ActiveWeaponName;
    }
     public void SwitchWeapon()
    {
        player.SwitchWeapon();
        UpdateUI();
        audioManager.PlaySFX(audioManager.selected);
    }
    public void AttackButton()
    {
        player.Attack(enemy);

        if (!enemy.IsDead())
        {
            enemy.Attack(player);
        }
        else
        {
            NextEnemy();
        }
        if (player.IsDead())
        {
            GameOver();
        }
        UpdateUI();
    }

    public void ToggleShield()
    {
        player.ToggleShield();
    }

    //Levels change
    private void NextEnemy()
    {
        enemies[currentEnemyIndex].gameObject.SetActive(false);

        currentEnemyIndex++;

        if (currentEnemyIndex < enemies.Length)
        {
            enemy = enemies[currentEnemyIndex];
            enemy.gameObject.SetActive(true);
            audioManager.PlaySFX(audioManager.levelUp);
            Debug.Log("Level " + (currentEnemyIndex + 1));
        }
        else
        {
            Debug.Log("YOU WIN!");
            audioManager.PlaySFX(audioManager.win);
        }
    }
    private void GameOver()
    {
        audioManager.PlaySFX(audioManager.gameOver);
        Debug.Log("GAME OVER");

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; //Stop game
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
