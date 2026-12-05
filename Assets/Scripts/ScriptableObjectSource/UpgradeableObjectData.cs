using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "UpgradeableObjectData", menuName = "Scriptable Objects/UpgradeableObjectData")]
[Serializable]
public class UpgradeableObjectData : ScriptableObject {
    [SerializeField] private int buy_price;
    [SerializeField] private string description;
    [SerializeField] public Sprite sprite;
    [SerializeField] public List<UpgradeableObjectData> nextUpgrades;

    public bool CanPurchase() {
        return GameData.money >= buy_price;
    }

}
