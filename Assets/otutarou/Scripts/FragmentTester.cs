using UnityEngine;

namespace Otutarou
{
    /// <summary>
    /// 試遊での確認用。異変の仕組みができるまで、押したキーから残骸を出して動きを見られるようにする。
    /// </summary>
    public class FragmentTester : MonoBehaviour
    {
        [Tooltip("確認用: オンにすると、A〜Zと数字キーを押すたびに残骸が出る。本番では必ずオフにする")]
        [SerializeField] private bool breakOnKeyPress;

        [SerializeField] private VirtualKeyboard keyboard;
        [SerializeField] private FragmentSpawner spawner;

        private void OnEnable()
        {
            if (keyboard != null) keyboard.KeyPressed += OnKeyPressed;
        }

        private void OnDisable()
        {
            if (keyboard != null) keyboard.KeyPressed -= OnKeyPressed;
        }

        private void OnKeyPressed(VirtualKey key)
        {
            if (breakOnKeyPress && spawner != null && key.CanHaveAnomaly) spawner.Break(key);
        }
    }
}
