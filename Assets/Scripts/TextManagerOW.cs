using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextManager : MonoBehaviour
{
    public TextMeshProUGUI GrassText;
    public PlayerBehaviour Player;
    public Image GrassImage; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.TouchingGrass)
        {
            GrassText.text = "is touching grass - press B to start battle";
            GrassImage.enabled = true;
        }
        else
        {
            GrassText.text = "not touching grass";
            GrassImage.enabled = false;
        }
    }
}
