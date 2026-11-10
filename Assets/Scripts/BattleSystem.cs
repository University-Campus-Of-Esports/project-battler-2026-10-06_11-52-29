using UnityEngine;

public class BattleSystem : MonoBehaviour
{
    public int PlayerMaxHP = 20, EnemyMaxHP = 20;
    public int PlayerHP, EnemyHP;
    public int PlayerAT = 5, EnemyAT = 5;
    public int PlayerDF = 5, EnemyDF = 5;
    public enum Turns
    {
        PlayerTurn, EnemyTurn
    }
    public TextManagerB TextManager;

    void Start()
    {
        PlayerHP = PlayerMaxHP;
        EnemyHP = EnemyMaxHP;

    }

    public void MoveAttack()
    {
        Debug.Log("Do attack.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, "You attacked the enemy.");
        EnemyHP -= PlayerAT;
        PlayerHP -= EnemyAT;
        TextManager.UpdateHPDialogue();
    }

    public void MoveAction()
    {
        Debug.Log("Do action.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, "You acted on the enemy.");
    }

    public void MoveItem()
    {
        Debug.Log("Use item.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, "You used an item.");
        PlayerHP += 5;
        if (PlayerHP > PlayerMaxHP)
        {
            PlayerHP = PlayerMaxHP;
        }
        TextManager.UpdateHPDialogue();
    }

    public void MoveDefend()
    {
        Debug.Log("Defend.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, "You used an item.");
    }

    public void MoveFlee()
    {
        Debug.Log("Flee battle.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, "You tried to flee the battle.");
    }
}
