using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class type_gamemanager : MonoBehaviour
{
    //type_○○　○○の箇所はゲームオブジェクト名
    protected GameObject type__Start_menu_plan;
    protected GameObject type__Setting_menu;
    void Start()
    {
        type__Start_menu_plan = GameObject.Find("_Start_menu_plan");
        type__Setting_menu = GameObject.Find("_Setting_menu");

        //FalseObject
        StartCoroutine(FalseObject());
    }
    IEnumerator FalseObject()
    {
        yield return new WaitForSeconds(0.001f);
        type__Setting_menu.SetActive(false);
    }

    void OnEnable()
    {
        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput += OnTextInput;
        }
    }
    void OnDisable()
    {
        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput -= OnTextInput;
        }
    }

    void OnTextInput(char c)
    {
        Debug.Log(c);
    }
}
