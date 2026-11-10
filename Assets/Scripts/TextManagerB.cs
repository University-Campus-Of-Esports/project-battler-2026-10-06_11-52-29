using TMPro;
using UnityEngine;

public class TextManagerB : MonoBehaviour
{
    public TextMeshProUGUI PlayerHPText, EnemyHPText, DialogueBox;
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
        UpdateDialogue(PlayerHPText, $"{BattleSystem.PlayerHP}/{BattleSystem.PlayerMaxHP} HP");
        UpdateDialogue(EnemyHPText, $"{BattleSystem.EnemyHP}/{BattleSystem.EnemyMaxHP} HP");
    }
}
