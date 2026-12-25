using System.Collections.Generic;
using UnityEngine;

namespace Otutarou
{
    /// <summary>異変を壊したキーの上に染みを付ける。同じキーで繰り返すと濃くなる。</summary>
    public class KeyStains : MonoBehaviour
    {
        [Tooltip("染みの見た目。キーの上面に貼る")]
        [SerializeField] private Renderer stainPrefab;

        [Tooltip("1回で付く濃さ")]
        [SerializeField, Range(0f, 1f)] private float opacityPerBreak = 0.45f;

        [Tooltip("一番濃くなったときの濃さ。上げすぎると刻印が読めなくなる")]
        [SerializeField, Range(0f, 1f)] private float maxOpacity = 0.85f;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private readonly Dictionary<VirtualKey, Renderer> stains = new Dictionary<VirtualKey, Renderer>();
        private readonly Dictionary<VirtualKey, float> opacities = new Dictionary<VirtualKey, float>();
        private MaterialPropertyBlock block;

        /// <summary>指定したキーの染みを1段濃くする。</summary>
        public void Add(VirtualKey key)
        {
            if (key == null || stainPrefab == null) return;

            if (!stains.TryGetValue(key, out Renderer stain))
            {
                stain = Create(key);
                stains.Add(key, stain);
                opacities.Add(key, 0f);
            }

            float opacity = Mathf.Min(maxOpacity, opacities[key] + opacityPerBreak);
            opacities[key] = opacity;

            block ??= new MaterialPropertyBlock();
            Color color = stainPrefab.sharedMaterial.GetColor(BaseColor);
            color.a = opacity;
            block.SetColor(BaseColor, color);
            stain.SetPropertyBlock(block);
        }

        private Renderer Create(VirtualKey key)
        {
            // キーと一緒に沈むよう、絵を貼る位置と同じ親に置く。刻印と異変の絵より少しだけ下。
            Transform anchor = key.PictureAnchor;
            Renderer stain = Instantiate(stainPrefab, anchor.parent);
            stain.transform.SetPositionAndRotation(
                anchor.position + anchor.forward * 0.0015f,
                anchor.rotation * Quaternion.Euler(0f, 0f, 90f * Random.Range(0, 4)));
            return stain;
        }
    }
}
