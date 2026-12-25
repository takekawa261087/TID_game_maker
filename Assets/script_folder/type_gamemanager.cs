using UnityEngine;

public class type_gamemanager : MonoBehaviour
{
    //type_○○　○○の箇所はゲームオブジェクト名
    protected GameObject type_Canvas;
    void Start()
    {
        type_Canvas = GameObject.Find("Canvas");
    }

    void Update()
    {
        
    }
}
