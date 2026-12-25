using System.Collections.Generic;
using UnityEngine;

namespace Otutarou
{
    /// <summary>
    /// 指1本。付け根・関節・指先の3点を、指先が目標に届くように動かす。
    /// Prefabに置いた姿勢が「元の位置」になる。動かすのは VirtualHand。
    /// </summary>
    public class VirtualFinger : MonoBehaviour
    {
        [Tooltip("どの指か")]
        [SerializeField] private FingerId finger;

        [Header("骨(付け根 → 関節 → 指先 の順で親子にする)")]
        [Tooltip("指の付け根")]
        [SerializeField] private Transform rootBone;

        [Tooltip("指の途中の関節。付け根の子")]
        [SerializeField] private Transform middleBone;

        [Tooltip("キーに当たる指先。関節の子")]
        [SerializeField] private Transform tipBone;

        [Header("仮の箱(本番モデルでは空にする)")]
        [Tooltip("付け根から関節までの箱。指が伸びると一緒に伸びる")]
        [SerializeField] private Transform upperBox;

        [Tooltip("関節から指先までの箱。指が伸びると一緒に伸びる")]
        [SerializeField] private Transform lowerBox;

        private readonly List<VirtualKey> heldKeys = new List<VirtualKey>();
        private Transform hand;
        private Quaternion restRootRotation;
        private Quaternion restMiddleRotation;
        private Vector3 restMiddlePosition;
        private Vector3 restTipPosition;

        // 以下は手(VirtualHand)から見た位置と距離。
        private Vector3 restTip;
        private Vector3 reach;
        private Vector3 reachFrom;

        // 1 ならキーに触れている(手が動いても指先はキーから離れない)。0 なら手と一緒に動く。
        private float contact;
        private float contactFrom;
        private float moveTime = float.MaxValue;

        public FingerId Finger => finger;

        /// <summary>キーを押すために、指先が元の位置からどれだけ伸びているか(手から見た向きと距離)。</summary>
        internal Vector3 Reach => reach;

        internal void Initialize(Transform handTransform)
        {
            hand = handTransform;
            restRootRotation = rootBone.localRotation;
            restMiddleRotation = middleBone.localRotation;
            restMiddlePosition = middleBone.localPosition;
            restTipPosition = tipBone.localPosition;
            restTip = hand.InverseTransformPoint(tipBone.position);
        }

        internal void Press(VirtualKey key)
        {
            heldKeys.Remove(key);
            heldKeys.Add(key);
            StartMove();
        }

        internal void Release(VirtualKey key)
        {
            bool wasTouching = heldKeys.Count > 0 && heldKeys[heldKeys.Count - 1] == key;
            heldKeys.Remove(key);
            if (wasTouching) StartMove();
        }

        internal void ReleaseAll()
        {
            heldKeys.Clear();
            StartMove();
        }

        private void StartMove()
        {
            reachFrom = reach;
            contactFrom = contact;
            moveTime = 0f;
        }

        /// <summary>指先の動きを dt 秒ぶん進める。</summary>
        internal void TickReach(float dt, float pressTime, float releaseTime)
        {
            bool pressing = heldKeys.Count > 0;
            Vector3 target = pressing
                ? hand.InverseTransformPoint(heldKeys[heldKeys.Count - 1].PressPoint.position) - restTip
                : Vector3.zero;

            float duration = pressing ? pressTime : releaseTime;
            moveTime = Mathf.Min(moveTime + dt, duration);
            float t = duration > 0f ? moveTime / duration : 1f;

            // 隣のキーにめり込まないよう、押すときは横移動を先に、戻るときは上へ離れるのを先にする。
            float early = 1f - (1f - t) * (1f - t);
            float late = t * t;
            float sideways = pressing ? early : late;
            float vertical = pressing ? late : early;
            reach = new Vector3(
                Mathf.Lerp(reachFrom.x, target.x, sideways),
                Mathf.Lerp(reachFrom.y, target.y, vertical),
                Mathf.Lerp(reachFrom.z, target.z, sideways));
            contact = Mathf.Lerp(contactFrom, pressing ? 1f : 0f, sideways);
        }

        /// <summary>指先が今の位置に来るように、骨を曲げる。届かないときは指を伸ばす。</summary>
        /// <param name="handOffset">手全体が元の位置から動いた量(手から見た向きと距離)</param>
        internal void Solve(Vector3 handOffset)
        {
            rootBone.localRotation = restRootRotation;
            middleBone.localRotation = restMiddleRotation;
            middleBone.localPosition = restMiddlePosition;
            tipBone.localPosition = restTipPosition;

            Vector3 root = rootBone.position;
            Vector3 tip = hand.TransformPoint(restTip + reach + handOffset * (1f - contact));
            Vector3 toTip = tip - root;
            float distance = toTip.magnitude;
            float upper = Vector3.Distance(root, middleBone.position);
            float lower = Vector3.Distance(middleBone.position, tipBone.position);
            if (distance < 0.0001f || upper + lower < 0.0001f) return;

            // 指の長さで届かない分だけ伸ばす。
            float stretch = Mathf.Max(1f, distance * 1.02f / (upper + lower));
            upper *= stretch;
            lower *= stretch;

            Vector3 direction = toTip / distance;
            Vector3 bend = Vector3.ProjectOnPlane(hand.up, direction).normalized;
            float along = (upper * upper - lower * lower + distance * distance) / (2f * distance);
            float height = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
            Vector3 middle = root + direction * along + bend * height;

            rootBone.rotation = Quaternion.FromToRotation(middleBone.position - root, middle - root) * rootBone.rotation;
            middleBone.position = middle;
            middleBone.rotation = Quaternion.FromToRotation(tipBone.position - middle, tip - middle) * middleBone.rotation;
            tipBone.position = tip;

            FitBox(upperBox, middleBone);
            FitBox(lowerBox, tipBone);
        }

        private static void FitBox(Transform box, Transform end)
        {
            if (box == null) return;
            float length = end.localPosition.magnitude;
            Vector3 position = box.localPosition;
            Vector3 scale = box.localScale;
            position.z = length * 0.5f;
            scale.z = length;
            box.localPosition = position;
            box.localScale = scale;
        }
    }
}
