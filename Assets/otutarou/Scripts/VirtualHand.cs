using UnityEngine;

namespace Otutarou
{
    /// <summary>
    /// 片手。キーが押されると、担当の指を動かす。
    /// 普段はキーを隠さないよう手前で待ち、押すときは手全体(body)もキーの方へ出す。
    /// </summary>
    public class VirtualHand : MonoBehaviour
    {
        [Tooltip("つながるキーボード")]
        [SerializeField] private VirtualKeyboard keyboard;

        [Tooltip("キーの方へ出る部分。置いた位置が待つ位置になる。手のひらと指はこの中に入れる")]
        [SerializeField] private Transform body;

        [Header("キーの方へ出る動き")]
        [Tooltip("指だけで届く距離。これより遠い分は、手全体が前へ出て届かせる(キー1個の幅は 0.2)")]
        [SerializeField, Min(0f)] private float fingerOnlyDistance = 0.15f;

        [Tooltip("手全体が前へ出る量。小さいほど指が長く伸び、大きいほど手が大きく動く")]
        [SerializeField, Range(0f, 1f)] private float followAmount = 0.9f;

        private VirtualFinger[] fingers;
        private Vector3 restBodyPosition;

        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            if (keyboard == null)
            {
                Debug.LogWarning("Keyboard が設定されていないため、手は動きません。", this);
                return;
            }
            keyboard.KeyPressed += OnKeyPressed;
            keyboard.KeyReleased += OnKeyReleased;
        }

        private void OnDisable()
        {
            if (keyboard != null)
            {
                keyboard.KeyPressed -= OnKeyPressed;
                keyboard.KeyReleased -= OnKeyReleased;
            }
            foreach (VirtualFinger finger in fingers) finger.ReleaseAll();
        }

        private void LateUpdate()
        {
            if (keyboard != null) Tick(Time.deltaTime);
        }

        private void Initialize()
        {
            fingers = GetComponentsInChildren<VirtualFinger>(true);
            restBodyPosition = body.localPosition;
            foreach (VirtualFinger finger in fingers) finger.Initialize(transform);
        }

        private void Tick(float dt)
        {
            // 複数の指が同時に伸びているときは、遠くへ伸びている指ほど重く数えて平均する。
            Vector3 weightedSum = Vector3.zero;
            float totalWeight = 0f;
            foreach (VirtualFinger finger in fingers)
            {
                finger.TickReach(dt, keyboard.PressTime, keyboard.ReleaseTime);
                Vector3 reach = finger.Reach;
                reach.y = 0f;
                float tooFar = Mathf.Max(0f, reach.magnitude - fingerOnlyDistance);
                weightedSum += reach.normalized * (tooFar * tooFar);
                totalWeight += tooFar;
            }
            Vector3 offset = totalWeight > 0f ? weightedSum / totalWeight * followAmount : Vector3.zero;
            body.localPosition = restBodyPosition + offset;

            foreach (VirtualFinger finger in fingers) finger.Solve(offset);
        }

        private void OnKeyPressed(VirtualKey key)
        {
            FindFinger(key.Finger)?.Press(key);
        }

        private void OnKeyReleased(VirtualKey key)
        {
            FindFinger(key.Finger)?.Release(key);
        }

        private VirtualFinger FindFinger(FingerId id)
        {
            foreach (VirtualFinger finger in fingers)
            {
                if (finger.Finger == id) return finger;
            }
            return null;
        }
    }
}
