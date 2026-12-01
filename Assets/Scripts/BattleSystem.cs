using System;
using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleSystem : MonoBehaviour
{
    public SpriteRenderer EnemyRenderer;
    public int Stage = 0;
    public float DelayTime = 2.0f;
    public string PlayerName = "Player", EnemyName = "Enemy";
    public int PlayerMaxHP = 20, EnemyMaxHP = 20;
    public string EnemyArchetype = "neutral";
    public int PlayerHealAmount = 20, PlayerSprayTotal = 5;
    [HideInInspector] public int PlayerHP, EnemyHP, PlayerOriginalDF;
    public int PlayerAT = 5, EnemyAT = 5;
    public int PlayerDF = 5, EnemyDF = 5;
    [HideInInspector] public int EnemyMercy = 0;
    public Slider PlayerHPBar, EnemyHPBar, EnemyMercyBar;
    public enum Turn
    {
        PlayerTurn, EnemyTurn
    }
    public TextManagerB TextManager;
    public Button AttackButton, ActionButton, ItemButton, DefendButton, FleeButton;
    private readonly IEnumerator Coroutine;
    private Turn CurrentTurn = Turn.PlayerTurn;

    // Stored as {Name, Graphic, HP, ATK, DEF, Archetype}
    private object[,] Creatures =
    {
        { "Sowbloom", "sowbloom_0", 10, 3, 2, "neutral" },
        { "Pubble", "pubble_0", 8, 5, 3, "merciful" },
        { "Onyun", "onyun_0", 12, 5, 2, "neutral" },
        { "Barnbirde", "barnbirde_0", 15, 6, 5, "violent" },
        { "Stickler", "stickler_0", 20, 10, 2, "violent" },
        { "Guise", "guise_0", 22, 6, 4, "merciful" },
        { "Ohmvolt", "ohmvolt_0", 20, 8, 8, "neutral" },
        { "Beatz", "beatz_0", 18, 6, 10, "merciful" },
        { "Verodent", "verodent_0", 22, 10, 12, "violent" },
        { "Volcanis", "volcanis_0", 30, 12, 14, "neutral" }
    };
        
    
    void Start()
    {
        EnemyName = Creatures[Stage, 0].ToString();
        // EnemyRenderer.sprite = Creatures[Stage, 1].ConvertTo(U
        EnemyMaxHP = Convert.ToInt32(Creatures[Stage, 2]);
        EnemyAT = Convert.ToInt32(Creatures[Stage, 3]);
        EnemyDF = Convert.ToInt32(Creatures[Stage, 4]);
        EnemyArchetype = Creatures[Stage, 5].ToString();
        PlayerHP = PlayerMaxHP; EnemyHP = EnemyMaxHP;
        TextManager.PlayerHPBar.maxValue = PlayerMaxHP; TextManager.EnemyHPBar.maxValue = EnemyMaxHP;
        TextManager.UpdateHPDialogue();
        TextManager.UpdateDialogue(TextManager.DialogueBox, $"{EnemyName} was encountered in the grass. What will {PlayerName} do?");
    }

    public void InvokeMoveAttack() => StartCoroutine(MoveAttack());
    public void InvokeMoveAction() => StartCoroutine(MoveAction());
    public void InvokeMoveItem() => StartCoroutine(MoveItem());
    public void InvokeMoveDefend() => StartCoroutine(MoveDefend());
    public void InvokeMoveFlee() => StartCoroutine(MoveFlee());

    public IEnumerator MoveAttack()
    {
        ChangeButtonState(false);
        Debug.Log($"{PlayerName} attacked {EnemyName}.");
        int Damage = (PlayerAT - (EnemyDF / 2));
        if (Damage <= 0)
        {
            Damage = 1;
        }
        TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} attacked the opposing {EnemyName}. {Damage} damage.");
        EnemyHP -= Damage;
        TextManager.UpdateHPDialogue();
        yield return new WaitForSeconds(DelayTime);
        if (EnemyHP <= 0)
        {
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{EnemyName} was knocked out! {PlayerName} won.");
            yield return new WaitForSeconds(DelayTime);
            SceneManager.LoadScene(0);
        }
        else
        {
            CurrentTurn = Turn.EnemyTurn;
            StartCoroutine(TurnCheck());
        }
    }

    public IEnumerator MoveAction()
    {
        ChangeButtonState(false);
        Debug.Log($"{PlayerName} acted on {EnemyName}.");
        if (EnemyArchetype == "neutral")
        {
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} played with the opposing {EnemyName}. +10 MERCY.");
            EnemyMercy += 10;
        }
        else if (EnemyArchetype == "violent")
        {
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} played with the opposing {EnemyName}. {EnemyName} didn't care.");
        }
        else if (EnemyArchetype == "merciful")
        {
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} played with the opposing {EnemyName}. {EnemyName} loved it!. +20 MERCY.");
            EnemyMercy += 20;
        }
        TextManager.UpdateHPDialogue();
        yield return new WaitForSeconds(DelayTime);
        if (EnemyMercy >= 100)
        {
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{EnemyName} felt content and left the battle. {PlayerName} won.");
            yield return new WaitForSeconds(DelayTime);
            SceneManager.LoadScene(0);
        }
        else
        {
            CurrentTurn = Turn.EnemyTurn;
            StartCoroutine(TurnCheck());
        }
    }

    public IEnumerator MoveItem()
    {
        ChangeButtonState(false);
        Debug.Log($"{PlayerName} attempted to heal.");
        if (PlayerSprayTotal > 0)
        {
            Debug.Log("Success.");
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} sprayed themself with a Healing Spray.");
            PlayerSprayTotal -= 1;
            TextManager.UpdateDialogue(TextManager.ItemButtonText, $"{PlayerSprayTotal}x Healing Spray");
            PlayerHP += PlayerHealAmount;
            if (PlayerHP > PlayerMaxHP)
            {
                PlayerHP = PlayerMaxHP;
            }
            TextManager.UpdateHPDialogue();
        }
        else
        {
            Debug.Log("Failed - Out of Healing Spray.");
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} tried to use a Healing Spray, but they were all out...");
        }
        yield return new WaitForSeconds(DelayTime);
        CurrentTurn = Turn.EnemyTurn;
        StartCoroutine(TurnCheck());
    }

    public IEnumerator MoveDefend()
    {
        ChangeButtonState(false);
        Debug.Log($"{PlayerName} defended.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} braced themself for an attack.");
        PlayerOriginalDF = PlayerDF;
        PlayerDF *= 2;
        yield return new WaitForSeconds(DelayTime);
        CurrentTurn = Turn.EnemyTurn;
        StartCoroutine(TurnCheck());
    }

    public IEnumerator MoveFlee()
    {
        ChangeButtonState(false);
        Debug.Log($"{PlayerName} fled.");
        TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} fled from the battle. {PlayerName} lost the battle.");
        yield return new WaitForSeconds(DelayTime);
        SceneManager.LoadScene(0);
    }

    public IEnumerator TurnCheck()
    {
        if (CurrentTurn == Turn.PlayerTurn)
        {
            ChangeButtonState(true);

            PlayerDF = PlayerOriginalDF;

            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{EnemyName} looks at you. What will {PlayerName} do?");
        }
        else if (CurrentTurn == Turn.EnemyTurn)
        {
            //Enemy attacks
            Debug.Log($"{EnemyName} attacked {PlayerName}.");
            int Damage = (EnemyAT - (PlayerDF / 2));
            TextManager.UpdateDialogue(TextManager.DialogueBox, $"{EnemyName} attacked {PlayerName}. {Damage} damage.");
            PlayerHP -= Damage;
            TextManager.UpdateHPDialogue();
            yield return new WaitForSeconds(2.0f);
            if (PlayerHP <= 0)
            {
                TextManager.UpdateDialogue(TextManager.DialogueBox, $"{PlayerName} was knocked out! {PlayerName} lost the battle.");
                SceneManager.LoadScene(0);
            }
            else
            {
                CurrentTurn = Turn.PlayerTurn;
                StartCoroutine(TurnCheck());
            }
        }
    }

    private void ChangeButtonState(bool state)
    {
        AttackButton.interactable = state;
        ActionButton.interactable = state;
        ItemButton.interactable = state;
        DefendButton.interactable = state;
        FleeButton.interactable = state;
    }
}
