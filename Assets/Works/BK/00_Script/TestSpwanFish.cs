using TMPro;
using UnityEngine;
using Works.BK._00_Script.SO;

public class TestSpwanFish : MonoBehaviour
{
    [SerializeField] private FishDataSO[] fishes;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private PlayerSaveSO playerSave;
    private FishDataSO _data;
    private CaughtFish _fish;

    private void Awake()
    {
        playerSave.Load();
    }

    public void SpwanFish()
    {
        _data = fishes[Random.Range(0, fishes.Length)];
        _fish = _data.Catch();
        _text.text = $"{_data.displayName} {_fish.size}cm";
    }

    public void SellFush()
    {
        if (_fish == null) return;
        playerSave.money += _data.PriceOf(_fish.size);
        playerSave.Save();
        _fish = null;
    }
}
