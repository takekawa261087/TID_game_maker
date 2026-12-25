using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Otutarou
{
    /// <summary>
    /// 現実のキーボードの入力を読み、画面内のキーを動かす。
    /// 他のスクリプトは KeyPressed / KeyReleased で入力を受け取り、GetKey でキーを取得できる。
    /// </summary>
    public class VirtualKeyboard : MonoBehaviour
    {
        [Header("キーの動き")]
        [Tooltip("押してから沈みきるまでの時間(秒)。指が届く時間も同じになる")]
        [SerializeField, Min(0f)] private float pressTime = 0.05f;

        [Tooltip("離してから元に戻るまでの時間(秒)。指が戻る時間も同じになる")]
        [SerializeField, Min(0f)] private float releaseTime = 0.1f;

        [Tooltip("キーが沈む深さ(キー1個の幅は 0.2)")]
        [SerializeField, Min(0f)] private float pressDepth = 0.05f;

        [Header("打鍵音(空のままなら鳴らない)")]
        [Tooltip("音を鳴らす AudioSource")]
        [SerializeField] private AudioSource audioSource;

        [Tooltip("押したときの音")]
        [SerializeField] private AudioClip pressSound;

        [Tooltip("離したときの音")]
        [SerializeField] private AudioClip releaseSound;

        [Tooltip("打鍵音の大きさ")]
        [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;

        private readonly Dictionary<Key, VirtualKey> keysByCode = new Dictionary<Key, VirtualKey>();
        private VirtualKey[] keys;
        private bool acceptInput = true;

        /// <summary>画面内のキーが押された瞬間に呼ばれる。</summary>
        public event Action<VirtualKey> KeyPressed;

        /// <summary>画面内のキーが離された瞬間に呼ばれる。</summary>
        public event Action<VirtualKey> KeyReleased;

        public float PressTime => pressTime;
        public float ReleaseTime => releaseTime;

        /// <summary>すべてのキー。</summary>
        public IReadOnlyList<VirtualKey> Keys
        {
            get
            {
                CollectKeys();
                return keys;
            }
        }

        /// <summary>
        /// false にすると入力を受け付けなくなり、押されているキーはすべて離される。
        /// true に戻した後は、押し直したキーから反応する。
        /// </summary>
        public bool AcceptInput
        {
            get => acceptInput;
            set
            {
                acceptInput = value;
                if (!value) ReleaseAll();
            }
        }

        /// <summary>キーを指定して取得する。画面内にないキーなら null。</summary>
        public VirtualKey GetKey(Key key)
        {
            CollectKeys();
            return keysByCode.TryGetValue(key, out VirtualKey found) ? found : null;
        }

        /// <summary>A〜Z(小文字も可)と 0〜9 の文字でキーを取得する。それ以外の文字なら null。</summary>
        public VirtualKey GetKey(char character)
        {
            char c = char.ToUpperInvariant(character);
            if (c >= 'A' && c <= 'Z') return GetKey(Key.A + (c - 'A'));
            if (c >= '1' && c <= '9') return GetKey(Key.Digit1 + (c - '1'));
            if (c == '0') return GetKey(Key.Digit0);
            return null;
        }

        private void Awake()
        {
            CollectKeys();
        }

        private void Update()
        {
            ReadInput(Keyboard.current);
            foreach (VirtualKey key in keys)
            {
                key.Tick(Time.deltaTime, pressTime, releaseTime, pressDepth);
            }
        }

        private void OnDisable()
        {
            ReleaseAll();
            foreach (VirtualKey key in Keys)
            {
                if (key != null) key.ResetPose();
            }
        }

        private void ReadInput(Keyboard keyboard)
        {
            foreach (VirtualKey key in keys)
            {
                KeyControl control = keyboard != null && key.Key != Key.None ? keyboard[key.Key] : null;
                bool down = control != null && control.isPressed;
                bool newPress = control != null
                    && (control.wasPressedThisFrame || (down && !key.WasPhysicallyDown));
                bool released = !down || control.wasReleasedThisFrame;
                key.WasPhysicallyDown = down;

                // 1フレームの間に「離して押す」「押して離す」が起きても、両方を知らせる。
                if (key.IsPressed && released) Release(key, true);
                if (acceptInput && newPress && !key.IsPressed)
                {
                    Press(key);
                    if (!down) Release(key, true);
                }
            }
        }

        private void Press(VirtualKey key)
        {
            key.SetPressed(true);
            PlaySound(pressSound);
            KeyPressed?.Invoke(key);
        }

        private void Release(VirtualKey key, bool withSound)
        {
            // KeyPressed を受け取った側が AcceptInput を false にすると、すでに離されていることがある。
            if (!key.IsPressed) return;
            key.SetPressed(false);
            if (withSound) PlaySound(releaseSound);
            KeyReleased?.Invoke(key);
        }

        private void ReleaseAll()
        {
            foreach (VirtualKey key in Keys)
            {
                if (key != null) Release(key, false);
            }
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip != null && audioSource != null) audioSource.PlayOneShot(clip, soundVolume);
        }

        private void CollectKeys()
        {
            if (keys != null) return;
            keys = GetComponentsInChildren<VirtualKey>(true);
            foreach (VirtualKey key in keys)
            {
                if (!keysByCode.TryAdd(key.Key, key))
                {
                    Debug.LogWarning($"同じキー {key.Key} が2つあります: {key.name}", key);
                }
            }
        }
    }
}
