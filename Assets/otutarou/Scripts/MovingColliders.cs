using System.Collections.Generic;
using UnityEngine;

namespace Otutarou
{
    /// <summary>
    /// キーと手の当たり判定を、残骸を押せる形にする。
    /// 見た目の動きに直接付けた当たり判定は、物を自然に押せない。
    /// そこで実行時に当たり判定だけの分身を作り、物理の動かし方で見た目を追いかけさせる。
    /// </summary>
    public class MovingColliders : MonoBehaviour
    {
        [Tooltip("動く物の親(キー全体、左手、右手)。この中の Collider がすべて対象になる")]
        [SerializeField] private Transform[] roots;

        [Tooltip("残骸を弾く速さの上限。手はとても速いので、これより速い動きのときは弾かず、静かに押しのける")]
        [SerializeField, Min(0f)] private float maxPushSpeed = 3f;

        private struct Follower
        {
            public Transform Source;
            public Rigidbody Body;
        }

        private readonly List<Follower> followers = new List<Follower>();
        private GameObject container;

        private void Awake()
        {
            Build();
        }

        private void FixedUpdate()
        {
            Follow(Time.fixedDeltaTime);
        }

        private void OnEnable()
        {
            if (container != null) container.SetActive(true);
        }

        private void OnDisable()
        {
            if (container != null) container.SetActive(false);
        }

        private void OnDestroy()
        {
            if (container != null) Destroy(container);
        }

        private void Build()
        {
            container = new GameObject("MovingColliders(実行中だけ)");
            foreach (Transform root in roots)
            {
                if (root == null) continue;
                foreach (Collider source in root.GetComponentsInChildren<Collider>(true))
                {
                    if (source.enabled && !source.isTrigger) AddFollower(source);
                }
            }
        }

        private void AddFollower(Collider source)
        {
            var copy = new GameObject(source.name);
            copy.transform.SetParent(container.transform, false);
            copy.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
            copy.transform.localScale = source.transform.lossyScale;

            Rigidbody body = copy.AddComponent<Rigidbody>();
            body.isKinematic = true;

            if (!CopyCollider(source, copy))
            {
                Debug.LogWarning($"{source.GetType().Name} には対応していません: {source.name}", source);
                Destroy(copy);
                return;
            }
            source.enabled = false;
            followers.Add(new Follower { Source = source.transform, Body = body });
        }

        private static bool CopyCollider(Collider source, GameObject target)
        {
            Collider added;
            switch (source)
            {
                case BoxCollider box:
                    var newBox = target.AddComponent<BoxCollider>();
                    newBox.center = box.center;
                    newBox.size = box.size;
                    added = newBox;
                    break;
                case SphereCollider sphere:
                    var newSphere = target.AddComponent<SphereCollider>();
                    newSphere.center = sphere.center;
                    newSphere.radius = sphere.radius;
                    added = newSphere;
                    break;
                case CapsuleCollider capsule:
                    var newCapsule = target.AddComponent<CapsuleCollider>();
                    newCapsule.center = capsule.center;
                    newCapsule.radius = capsule.radius;
                    newCapsule.height = capsule.height;
                    newCapsule.direction = capsule.direction;
                    added = newCapsule;
                    break;
                case MeshCollider mesh:
                    var newMesh = target.AddComponent<MeshCollider>();
                    newMesh.convex = mesh.convex;
                    newMesh.sharedMesh = mesh.sharedMesh;
                    added = newMesh;
                    break;
                default:
                    return false;
            }
            added.sharedMaterial = source.sharedMaterial;
            return true;
        }

        private void Follow(float dt)
        {
            foreach (Follower follower in followers)
            {
                Transform source = follower.Source;
                if (source == null) continue;

                // 止まっている物まで動かすと、乗っている残骸が休めない。
                if (source.position != follower.Body.position || source.rotation != follower.Body.rotation)
                {
                    if (Vector3.Distance(source.position, follower.Body.position) <= maxPushSpeed * dt)
                    {
                        follower.Body.Move(source.position, source.rotation);
                    }
                    else
                    {
                        // 速さを持たせずに移す。重なった残骸は、物理がゆっくり外へ押し出す。
                        follower.Body.position = source.position;
                        follower.Body.rotation = source.rotation;
                    }
                }

                // 指は伸び縮みする。
                Vector3 scale = source.lossyScale;
                if (follower.Body.transform.localScale != scale) follower.Body.transform.localScale = scale;
            }
        }
    }
}
