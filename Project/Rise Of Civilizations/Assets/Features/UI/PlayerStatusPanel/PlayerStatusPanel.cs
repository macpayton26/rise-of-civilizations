// Stephanie Beltran
// creating a class to update the player panel text from the provided player

using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusPanel : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Text username_text;
    [SerializeField] private Text rank_text;
    [SerializeField] private Text wood_amount_text;
    [SerializeField] private Text rocks_amount_text;

    public void UpdatePanel(Player player)
    {
        if (player == null)
        {
            Debug.Log("PlayerStatusPanel: Player object is null.");
            return;
        }

        if (username_text != null)
        {
            username_text.text = player.getUsername();
        }

        if (rank_text != null)
        {
            rank_text.text = player.getRank();
        }

        if (wood_amount_text != null)
        {
            wood_amount_text.text = player.GetResource(ResourceType.Wood).ToString(); 
        }

        if (rocks_amount_text != null)
        {
            rocks_amount_text.text = player.GetResource(ResourceType.Rocks).ToString(); 
        }
    }
}