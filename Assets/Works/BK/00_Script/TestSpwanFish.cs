using TMPro;
using UnityEngine;
using Works.BK._00_Script.SO;

public class TestSpwanFish : MonoBehaviour
{
    [SerializeField]private GameObject[] prefabs;
    [SerializeField] private TextMeshProUGUI _text;
    private GameObject fish;
    private AbstractFish fishData;
    [SerializeField]private PlayerSaveSO playerSave;

    public void SpwanFish()
    {
        fish = Instantiate(prefabs[Random.Range(0, prefabs.Length)]);
       fishData =  fish.transform.GetComponent<AbstractFish>();
       _text.text = fishData.fishData.displayName;
    }

    public void SellFush()
    {
        if(fish == null) return;
        fishData =  fish.transform.GetComponent<AbstractFish>();
        playerSave.money += fishData.fishSellPrice;
        Destroy(fish);
    }
}
