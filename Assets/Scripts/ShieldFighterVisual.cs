using UnityEngine;

namespace ShieldBash
{
    public sealed class ShieldFighterVisual : MonoBehaviour
    {
        private Transform body;
        private Transform shield;
        private Transform face;

        public static ShieldFighterVisual Attach(Transform parent, Color color, int playerNumber)
        {
            GameObject root = new GameObject("Toy Fighter Visual");
            root.transform.SetParent(parent);
            root.transform.localPosition = new Vector3(0f, 0f, -0.08f);
            root.transform.localRotation = Quaternion.identity;
            ShieldFighterVisual visual = root.AddComponent<ShieldFighterVisual>();
            visual.Build(color, playerNumber);
            return visual;
        }

        public void Face(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.05f || shield == null)
            {
                return;
            }

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            shield.localRotation = Quaternion.Euler(0f, 0f, angle - 90f);
            shield.localPosition = new Vector3(direction.x * 0.34f, direction.y * 0.34f, -0.42f);
            face.localPosition = new Vector3(direction.x * 0.12f, direction.y * 0.12f, -0.49f);
        }

        public void SetGuarding(bool guarding)
        {
            if (body == null)
            {
                return;
            }

            float scale = guarding ? 1.08f : 1f;
            body.localScale = Vector3.Lerp(body.localScale, new Vector3(0.74f * scale, 0.74f * scale, 0.42f), 0.25f);
            shield.localScale = Vector3.Lerp(shield.localScale, guarding ? new Vector3(0.55f, 0.18f, 0.08f) : new Vector3(0.44f, 0.15f, 0.07f), 0.25f);
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private void Build(Color color, int playerNumber)
        {
            body = CreatePrimitive("Body", PrimitiveType.Sphere, transform, new Vector3(0f, 0f, -0.08f), new Vector3(0.74f, 0.74f, 0.42f), color).transform;
            CreatePrimitive("Belly Shine", PrimitiveType.Sphere, body, new Vector3(0.13f, 0.17f, -0.42f), new Vector3(0.28f, 0.20f, 0.05f), Color.Lerp(color, Color.white, 0.55f));
            face = CreatePrimitive("Face", PrimitiveType.Cube, transform, new Vector3(0.1f, 0.1f, -0.52f), new Vector3(0.2f, 0.06f, 0.04f), Color.black).transform;
            shield = CreatePrimitive("Shield", PrimitiveType.Cube, transform, new Vector3(0.34f, 0f, -0.42f), new Vector3(0.44f, 0.15f, 0.07f), Color.Lerp(color, Color.white, 0.25f)).transform;
            CreatePrimitive("Shield Stripe", PrimitiveType.Cube, shield, new Vector3(0f, 0f, -0.07f), new Vector3(0.75f, 0.18f, 0.5f), Color.white);

            GameObject label = new GameObject("Player Label");
            label.transform.SetParent(transform);
            label.transform.localPosition = new Vector3(-0.18f, 0.55f, -0.5f);
            TextMesh text = label.AddComponent<TextMesh>();
            text.text = "P" + playerNumber;
            text.characterSize = 0.16f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
        }

        private GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent, Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent);
            primitive.transform.localPosition = localPosition;
            primitive.transform.localRotation = Quaternion.identity;
            primitive.transform.localScale = localScale;
            Object.Destroy(primitive.GetComponent<Collider>());
            primitive.GetComponent<Renderer>().material = MaterialFactory.ColorMaterial(color);
            return primitive;
        }
    }
}
