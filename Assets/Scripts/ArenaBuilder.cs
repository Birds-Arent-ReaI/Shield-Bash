using UnityEngine;

namespace ShieldBash
{
    public static class ArenaBuilder
    {
        public static void Build(ShieldBashMap map)
        {
            GameObject root = new GameObject("Arena - " + map.Name);
            CreateBox("Floor", root.transform, Vector2.zero, new Vector2(17f, 10f), map.FloorColor, false, 2);
            CreateVisualCube("Raised Floor", root.transform, Vector2.zero, new Vector3(17.4f, 10.4f, 0.34f), Color.Lerp(map.FloorColor, Color.white, 0.15f), 0.18f);
            CreateVisualCube("Soft Play Mat", root.transform, Vector2.zero, new Vector3(16.2f, 9.2f, 0.12f), Color.Lerp(map.FloorColor, new Color(0.95f, 0.86f, 0.42f), 0.18f), -0.02f);

            foreach (Rect wall in map.Walls)
            {
                Vector2 center = new Vector2(wall.x + wall.width * 0.5f, wall.y + wall.height * 0.5f);
                CreateBox("Wall", root.transform, center, wall.size, new Color(0.77f, 0.82f, 0.86f), true, 5);
                CreateVisualCube("Chunky Wall", root.transform, center, new Vector3(wall.width, wall.height, 0.72f), new Color(0.96f, 0.79f, 0.46f), -0.34f);
            }

            AddConfetti(root.transform);
        }

        private static void CreateBox(string name, Transform parent, Vector2 position, Vector2 size, Color color, bool solid, int order)
        {
            GameObject box = new GameObject(name);
            box.transform.SetParent(parent);
            box.transform.position = position;
            box.transform.localScale = size;

            SpriteRenderer renderer = box.AddComponent<SpriteRenderer>();
            renderer.sprite = RuntimeSpriteFactory.Square(color);
            renderer.sortingOrder = order;
            renderer.enabled = false;

            if (solid)
            {
                BoxCollider2D collider = box.AddComponent<BoxCollider2D>();
                collider.size = Vector2.one;
            }
        }

        private static void CreateVisualCube(string name, Transform parent, Vector2 position, Vector3 scale, Color color, float z)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent);
            cube.transform.position = new Vector3(position.x, position.y, z);
            cube.transform.localScale = scale;
            Object.Destroy(cube.GetComponent<Collider>());
            cube.GetComponent<Renderer>().material = MaterialFactory.ColorMaterial(color);
        }

        private static void AddConfetti(Transform parent)
        {
            Color[] colors =
            {
                new Color(0.95f, 0.25f, 0.22f),
                new Color(0.24f, 0.62f, 0.95f),
                new Color(0.98f, 0.86f, 0.25f),
                new Color(0.38f, 0.82f, 0.42f)
            };

            for (int i = 0; i < 28; i++)
            {
                Vector2 position = new Vector2(Random.Range(-7.2f, 7.2f), Random.Range(-4.1f, 4.1f));
                Vector3 scale = new Vector3(Random.Range(0.12f, 0.3f), Random.Range(0.05f, 0.12f), 0.03f);
                CreateVisualCube("Floor Confetti", parent, position, scale, colors[i % colors.Length], -0.18f);
            }
        }
    }
}
