using UnityEngine;

namespace Otutarou
{
    /// <summary>残骸1つ。飛ばし方は FragmentSpawner が決める。</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Fragment : MonoBehaviour
    {
        // 出た直後は、押している指やキーに埋まっているので、抜け出すまで当たらないようにする。
        private const float NoCollisionTime = 0.06f;

        // 飛び散る勢いを殺さないよう、出てしばらくは粘らない。
        private const float StickDelay = 0.3f;

        // 止まった物を休ませる(力を加え続けると、物理計算が休めない)。
        private const float RestSpeed = 0.03f;
        private const float RestDelay = 0.3f;

        private Rigidbody body;
        private float gravityScale = 1f;
        private float stickiness;
        private float normalDamping;
        private float normalAngularDamping;
        private bool touching;
        private float age;
        private float slowTime;
        private float shrinkDuration;
        private float shrinkTime = -1f;
        private Vector3 shrinkFrom;

        internal void Launch(float size, Vector3 velocity, Vector3 spin, float gravity, float maxSpeed, float stick)
        {
            body = GetComponent<Rigidbody>();
            gravityScale = gravity;
            stickiness = stick;
            normalDamping = body.linearDamping;
            normalAngularDamping = body.angularDamping;
            transform.localScale *= size;
            body.mass *= size * size;
            body.maxLinearVelocity = maxSpeed;
            body.maxDepenetrationVelocity = maxSpeed * 0.5f;
            body.detectCollisions = false;
            body.linearVelocity = velocity;
            body.angularVelocity = spin;
        }

        /// <summary>その場で縮んで消える。</summary>
        internal void ShrinkAndDestroy(float duration)
        {
            body.isKinematic = true;
            shrinkDuration = duration;
            shrinkTime = 0f;
            shrinkFrom = transform.localScale;
        }

        private void FixedUpdate()
        {
            Step(Time.fixedDeltaTime);
        }

        private void OnCollisionStay(Collision collision)
        {
            // 残骸どうしでは粘らない(出た直後に固まってしまう)。
            if (collision.rigidbody == null || collision.rigidbody.isKinematic) touching = true;
        }

        private void Step(float dt)
        {
            if (body == null || body.isKinematic || body.IsSleeping()) return;

            age += dt;
            if (!body.detectCollisions && age >= NoCollisionTime) body.detectCollisions = true;

            bool sticking = touching && stickiness > 0f && age >= StickDelay;
            touching = false;
            body.linearDamping = sticking ? stickiness : normalDamping;
            body.angularDamping = sticking ? stickiness : normalAngularDamping;
            if (sticking) return;

            slowTime = body.linearVelocity.magnitude < RestSpeed ? slowTime + dt : 0f;
            if (slowTime < RestDelay)
            {
                body.AddForce(Physics.gravity * (gravityScale - 1f), ForceMode.Acceleration);
            }
        }

        private void Update()
        {
            if (shrinkTime < 0f) return;
            shrinkTime += Time.deltaTime;
            if (shrinkTime >= shrinkDuration)
            {
                Destroy(gameObject);
                return;
            }
            transform.localScale = shrinkFrom * (1f - shrinkTime / shrinkDuration);
        }
    }
}
