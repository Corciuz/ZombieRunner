using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeeathHandler : MonoBehaviour
{
    [SerializeField] Canvas gameovercanvas;
    private void Start(){
    gameovercanvas.enabled=false;
    }
    public void handlerdeath(){
        gameovercanvas.enabled=true;
    
        FindObjectOfType<WeaponSwitcher>().enabled=false;
        Time.timeScale=0;
        Cursor.lockState=CursorLockMode.None;
        Cursor.visible=true;
    }
}
