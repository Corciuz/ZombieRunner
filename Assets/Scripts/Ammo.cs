using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammo : MonoBehaviour
{
    [SerializeField] AmmoSlot[]AmmoSlots;
    [System.Serializable]
    private class AmmoSlot{
        public AmmoType AmmoType;
        public int ammoAmount;
    }
    public int getCurrentAmmo(AmmoType ammoType){
        return GetAmmoSlot(ammoType).ammoAmount;
    }
    public void reduceCurretnAmmo(AmmoType ammoType){
        GetAmmoSlot(ammoType).ammoAmount--;
    }
    public void increaseCurretnAmmo(AmmoType ammoType,int ammoAmount){
        GetAmmoSlot(ammoType).ammoAmount+=ammoAmount;
    }
    private AmmoSlot GetAmmoSlot(AmmoType ammoType){
foreach(AmmoSlot slot in AmmoSlots){
if(slot.AmmoType== ammoType){
return slot;
}
}
return null;
    }
}
