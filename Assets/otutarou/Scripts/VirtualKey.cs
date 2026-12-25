using UnityEngine;
using UnityEngine.InputSystem;

namespace Otutarou
{
    /// <summary>
    /// 画面内のキー1つ分。押されると movingPart だけが沈む。
    /// キー全体(このオブジェクト)は動かさないので、揺らすなどの異変はこのオブジェクトの Transform に対して行える。
    /// </summary>
    public class VirtualKey : MonoBehaviour
    {
        [Tooltip("対応する現実のキー。文字ではなく、キーボード上の位置で対応する(名前は英語配列のもの)")]
        [SerializeField] private Key key;

        [Tooltip("このキーを押す担当の指")]
        [SerializeField] private FingerId finger;

        [Header("部品(モデルを差し替えるときに使う)")]
        [Tooltip("押すと沈む部分。キーのモデルはこの中に入れる")]
        [SerializeField] private Transform movingPart;

        [Tooltip("指先が当たる位置")]
        [SerializeField] private Transform pressPoint;

        [Tooltip("異変の絵などを貼る位置。キーの上面にあり、キーと一緒に沈む")]
        [SerializeField] private Transform pictureAnchor;

        [Tooltip("刻印の文字")]
        [SerializeField] private TextMesh label;

        private Vector3 restPosition;
        private bool initialized;
        private float amount;

        /// <summary>対応する現実のキー。</summary>
        public Key Key => key;

        /// <summary>担当の指。</summary>
        public FingerId Finger => finger;

        /// <summary>押されている間 true。</summary>
        public bool IsPressed { get; private set; }

        /// <summary>異変の対象にしてよいキー(A〜Zと数字)なら true。</summary>
        public bool CanHaveAnomaly =>
            (key >= Key.A && key <= Key.Z) || (key >= Key.Digit1 && key <= Key.Digit0);

        /// <summary>指先が当たる位置。</summary>
        public Transform PressPoint => pressPoint;

        /// <summary>異変の絵などを貼る位置。</summary>
        public Transform PictureAnchor => pictureAnchor;

        /// <summary>刻印の文字。書き換えると見た目だけが変わり、対応する現実のキーは変わらない。</summary>
        public string Label
        {
            get => label != null ? label.text : string.Empty;
            set { if (label != null) label.text = value; }
        }

        /// <summary>現実のキーが押されたままか(前のフレーム)。VirtualKeyboard が使う。</summary>
        internal bool WasPhysicallyDown { get; set; }

        internal void SetPressed(bool pressed)
        {
            IsPressed = pressed;
        }

        /// <summary>沈む・戻る動きを dt 秒ぶん進める。</summary>
        internal void Tick(float dt, float pressTime, float releaseTime, float pressDepth)
        {
            float target = IsPressed ? 1f : 0f;
            float time = IsPressed ? pressTime : releaseTime;
            amount = time > 0f ? Mathf.MoveTowards(amount, target, dt / time) : target;
            ApplyDepth(pressDepth);
        }

        /// <summary>すぐに元の高さへ戻す。</summary>
        internal void ResetPose()
        {
            IsPressed = false;
            amount = 0f;
            ApplyDepth(0f);
        }

        private void ApplyDepth(float pressDepth)
        {
            if (movingPart == null) return;
            if (!initialized)
            {
                restPosition = movingPart.localPosition;
                initialized = true;
            }
            movingPart.localPosition = restPosition + Vector3.down * (pressDepth * amount);
        }
    }
}
