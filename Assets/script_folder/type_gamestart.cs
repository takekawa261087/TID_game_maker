using UnityEngine;

public class type_gamestart : type_gamemanager
{
    public void OnClick() 
    {
        //ゲームのアニメーションをのちに付与
        type__Start_menu_plan.SetActive(false);
    }
}
