using UnityEngine;

public class type_gamestart : type_gamemanager
{
    public void OnClick() 
    {
        //ゲームのアニメーションをのちに付与
        type_Canvas.SetActive(false);
    }
}
