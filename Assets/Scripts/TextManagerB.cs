using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextManagerB : MonoBehaviour
{
    public TextMeshProUGUI PlayerHPText, EnemyHPText, EnemyMercyText, DialogueBox, ItemButtonText,
    PlayerNameText, EnemyNameText;
    public Slider PlayerHPBar, EnemyHPBar, EnemyMercyBar;
    public BattleSystem BattleSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateDialogue(TextMeshProUGUI Textbox, string Message)
    {
        Textbox.text = Message;
    }

    public void UpdateHPDialogue()
    {
        UpdateDialogue(PlayerNameText, BattleSystem.PlayerName);
        UpdateDialogue(PlayerHPText, $"{BattleSystem.PlayerHP}/{BattleSystem.PlayerMaxHP} HP");
        PlayerHPBar.value = BattleSystem.PlayerHP;
        UpdateDialogue(EnemyNameText, BattleSystem.EnemyName);
        UpdateDialogue(EnemyHPText, $"{BattleSystem.EnemyHP}/{BattleSystem.EnemyMaxHP} HP");
        EnemyHPBar.value = BattleSystem.EnemyHP;
        UpdateDialogue(EnemyMercyText, $"{BattleSystem.EnemyMercy}% MR");
        EnemyMercyBar.value = BattleSystem.EnemyMercy;
    }
}
