// Stephanie Beltran
// creaing a class to upate the student panel text from the provided player

using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusPanel : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Text username_and_rank_text;
    [SerializeField] private Text wood_amount_text;
    [SerializeField] private Text rock_amount_text;

    public void UpdatePanel(Player player){
        if(player == null){
            Debug.Log("PlayerStatusPanel: Player obect is null.");
            return;
        }
        username_and_rank_text.text = $"{player.getUsername()} \n<size=80%>{player.getRank()}</size>";
        wood_amount_text.text = player.GetResource(ResourceType.Wood).ToString(); 
        rock_amount_text.text = player.GetResource(ResourceType.Rocks).ToString(); 

    }


}
