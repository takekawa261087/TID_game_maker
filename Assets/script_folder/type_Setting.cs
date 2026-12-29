using System;
using UnityEngine;

public class type_Setting : type_gamemanager
{
    public void OnClick() 
    {
        if (type__Start_menu_plan.activeSelf)
        {
            type__Start_menu_plan.SetActive(false);
            type__Setting_menu.SetActive(true);
        }
        else
        {
            type__Start_menu_plan.SetActive(true);
            type__Setting_menu.SetActive(false);
        }
    }
}
