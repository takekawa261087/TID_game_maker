using System.Collections.Generic;
using UnityEngine;

namespace Otutarou
{
    /// <summary>
    /// 異変を壊したときの残骸を出す。異変に対処したら Break(キー) を呼ぶ。
    /// </summary>
    public class FragmentSpawner : MonoBehaviour
    {
        [Tooltip("残骸の種類。この中から無作為に選ぶ")]
        [SerializeField] private Fragment[] fragmentPrefabs;

        [Tooltip("キーに残る染み")]
        [SerializeField] private KeyStains stains;

        [Header("数")]
        [Tooltip("1回壊したときに出る数")]
        [SerializeField, Min(0)] private int countPerBreak = 8;

        [Tooltip("残しておく上限。超えると古い物から縮んで消える")]
        [SerializeField, Min(0)] private int maxCount = 80;

        [Tooltip("縮んで消えるまでの時間(秒)")]
        [SerializeField, Min(0f)] private float shrinkTime = 0.4f;

        [Header("飛び散り方")]
        [Tooltip("キーの上面から飛び出す速さ(最小、最大)")]
        [SerializeField] private Vector2 launchSpeed = new Vector2(1.8f, 3.6f);

        [Tooltip("飛び出す向き。0 でキーの上面の向き(手前に飛ぶ)、1 で真上")]
        [SerializeField, Range(0f, 1f)] private float upward = 0.8f;

        [Tooltip("横に広がる速さ")]
        [SerializeField, Min(0f)] private float spreadSpeed = 1.3f;

        [Tooltip("回転の速さ")]
        [SerializeField, Min(0f)] private float spinSpeed = 12f;

        [Header("大きさ")]
        [Tooltip("大きさの倍率(最小、最大)。1 で約 0.05(キー1個の幅は 0.2)")]
        [SerializeField] private Vector2 sizeRange = new Vector2(0.5f, 3f);

        [Tooltip("小さい物の多さ。1 で大小が均等、大きいほど小さい物が増えて大きい物が減る")]
        [SerializeField, Min(1f)] private float smallBias = 2.5f;

        [Header("重さと速さ")]
        [Tooltip("重力の強さ。大きいほど早く落ちて重く見える(1 で普通の重力)")]
        [SerializeField, Min(0f)] private float gravityScale = 2.5f;

        [Tooltip("残骸の速さの上限。手やキーに弾かれても、これより速くは飛ばない")]
        [SerializeField, Min(0.1f)] private float maxSpeed = 5f;

        [Tooltip("粘り。大きいほど、着地した残骸がキーの上に残りやすい。0 で粘らずに転がり落ちる")]
        [SerializeField, Min(0f)] private float stickiness = 20f;

        // キーの外へ落ちた残骸を片付ける深さ。
        private const float FallDistance = 4f;

        private readonly List<Fragment> fragments = new List<Fragment>();

        /// <summary>指定したキーから残骸を飛び散らせ、染みを付ける。</summary>
        public void Break(VirtualKey key)
        {
            if (key == null) return;

            for (int i = 0; i < countPerBreak; i++)
            {
                // 範囲を個数で等分して1つずつ選び、毎回必ず大小が混ざるようにする。
                float t = (i + Random.value) / countPerBreak;
                Spawn(key, Mathf.Lerp(sizeRange.x, sizeRange.y, Mathf.Pow(t, smallBias)));
            }
            if (stains != null) stains.Add(key);

            fragments.RemoveAll(fragment => fragment == null);
            int excess = fragments.Count - maxCount;
            for (int i = 0; i < excess; i++) fragments[i].ShrinkAndDestroy(shrinkTime);
            if (excess > 0) fragments.RemoveRange(0, excess);
        }

        private void Spawn(VirtualKey key, float size)
        {
            if (fragmentPrefabs == null || fragmentPrefabs.Length == 0) return;

            Transform top = key.transform;
            Vector2 side = Random.insideUnitCircle;
            Vector3 sideways = top.right * side.x + top.forward * side.y;
            Vector3 direction = Vector3.Slerp(top.up, Vector3.up, upward);
            Vector3 position = key.PictureAnchor.position + sideways * 0.06f + top.up * 0.03f;

            Fragment prefab = fragmentPrefabs[Random.Range(0, fragmentPrefabs.Length)];
            Fragment fragment = Instantiate(prefab, position, Random.rotation, transform);
            fragment.Launch(
                size,
                direction * Random.Range(launchSpeed.x, launchSpeed.y) + sideways * spreadSpeed,
                Random.insideUnitSphere * spinSpeed,
                gravityScale,
                maxSpeed,
                stickiness);
            fragments.Add(fragment);
        }

        private void FixedUpdate()
        {
            for (int i = fragments.Count - 1; i >= 0; i--)
            {
                Fragment fragment = fragments[i];
                if (fragment != null && fragment.transform.position.y > transform.position.y - FallDistance) continue;
                fragments.RemoveAt(i);
                if (fragment != null) Destroy(fragment.gameObject);
            }
        }
    }
}
