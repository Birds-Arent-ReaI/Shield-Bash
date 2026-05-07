using UnityEngine;

namespace ShieldBash
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public sealed class ShieldProjectile : MonoBehaviour
    {
        public ShieldBashPlayer Owner { get; private set; }
        public bool Returning { get; private set; }

        [SerializeField] private float speed = 11f;
        [SerializeField] private float returnSpeed = 14f;
        [SerializeField] private float lifeSeconds = 4f;
        [SerializeField] private float hitForce = 11f;

        private Rigidbody2D body;
        private Transform visual;
        private float expireAt;

        public void Launch(ShieldBashPlayer owner, Vector2 direction, Color color)
        {
            Owner = owner;
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.linearVelocity = direction.normalized * speed;

            CircleCollider2D circle = GetComponent<CircleCollider2D>();
            circle.radius = 0.28f;

            SpriteRenderer renderer = GetComponent<SpriteRenderer>();
            renderer.sprite = RuntimeSpriteFactory.Square(color);
            renderer.sortingOrder = 12;
            renderer.enabled = false;
            transform.localScale = new Vector3(0.55f, 0.55f, 1f);
            visual = BuildVisual(color).transform;
            expireAt = Time.time + lifeSeconds;
        }

        public void Recall()
        {
            Returning = true;
        }

        private void FixedUpdate()
        {
            transform.Rotate(0f, 0f, 900f * Time.fixedDeltaTime);
            if (visual != null)
            {
                visual.Rotate(0f, 0f, 1300f * Time.fixedDeltaTime);
            }

            if (Returning && Owner != null)
            {
                Vector2 toOwner = (Owner.transform.position - transform.position);
                body.linearVelocity = toOwner.normalized * returnSpeed;
                if (toOwner.magnitude < 0.6f)
                {
                    Owner.CatchShield();
                    Destroy(gameObject);
                }
            }

            if (Time.time >= expireAt && Owner != null)
            {
                Recall();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            ShieldBashPlayer player = collision.collider.GetComponent<ShieldBashPlayer>();
            if (player == null || player == Owner)
            {
                Vector2 normal = collision.GetContact(0).normal;
                body.linearVelocity = Vector2.Reflect(body.linearVelocity, normal).normalized * speed;
                return;
            }

            if (player.IsGuarding)
            {
                Owner = player;
                Returning = false;
                body.linearVelocity = Vector2.Reflect(body.linearVelocity, collision.GetContact(0).normal).normalized * speed;
                return;
            }

            Vector2 knockback = (player.transform.position - transform.position).normalized * hitForce;
            player.TakeHit(Owner, knockback);
            Recall();
        }

        private GameObject BuildVisual(Color color)
        {
            GameObject root = new GameObject("Thrown Shield Visual");
            root.transform.SetParent(transform);
            root.transform.localPosition = new Vector3(0f, 0f, -0.25f);

            GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            plate.name = "Shield Plate";
            plate.transform.SetParent(root.transform);
            plate.transform.localPosition = Vector3.zero;
            plate.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            plate.transform.localScale = new Vector3(0.42f, 0.08f, 0.42f);
            Object.Destroy(plate.GetComponent<Collider>());
            plate.GetComponent<Renderer>().material = MaterialFactory.ColorMaterial(color);

            GameObject boss = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            boss.name = "Shield Boss";
            boss.transform.SetParent(root.transform);
            boss.transform.localPosition = new Vector3(0f, 0f, -0.08f);
            boss.transform.localScale = new Vector3(0.18f, 0.18f, 0.08f);
            Object.Destroy(boss.GetComponent<Collider>());
            boss.GetComponent<Renderer>().material = MaterialFactory.ColorMaterial(Color.Lerp(color, Color.white, 0.45f));
            return root;
        }
    }
}
