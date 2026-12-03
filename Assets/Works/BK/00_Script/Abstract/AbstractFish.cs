using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Works.BK._00_Script.SO
{
    public abstract class AbstractFish : MonoBehaviour
    {
        
        /*크기 비율 = (잡은 크기 - 최소 크기) / (최대 크기 - 최소 크기)
        판매가격 = 최소 판매가격 + (최대 판매가격 - 최소 판매가격) × 크기 비율*/
        public FishDataSO fishData;
        public string fishId;
        public float fishSize;
        public int fishSellPrice;

        protected virtual void Start()
        {
            fishId = fishData.id;
            fishSize = (int)Random.Range(fishData.minSize, fishData.maxSize+1);
            
            float fishPriceRatio = MathF.Round((fishSize-fishData.minSize) /  (fishData.maxSize - fishData.minSize),2); //크기 비율
            fishSellPrice= (int)(fishData.minSellPrice + (fishData.maxSellPrice - fishData.minSellPrice) * fishPriceRatio);
            
            /*Logging.Log("Fish ID: " + fishId);
            Logging.Log("Fish Size: " + fishSize);
            Logging.Log("FishPriceRatio: " + fishPriceRatio);
            Logging.Log("Fish Sell Price: " + fishSellPrice);
            Logging.Log("Fish Name: " + fishData.displayName);*/
        }
    }
}