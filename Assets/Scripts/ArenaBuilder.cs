using UnityEngine;

namespace ShieldBash
{
    public static class ArenaBuilder
    {
        public static void Build(ShieldBashMap map)
        {
            GameObject root = new GameObject("Arena - " + map.Name);
            CreateBox("Floor", root.transform, Vector2.zero, new Vector2(17f, 10f), map.FloorColor, false, 2);

            foreach (Rect wall in map.Walls)
            {
                Vector2 center = new Vector2(wall.x + wall.width * 0.5f, wall.y + wall.height * 0.5f);
                CreateBox("Wall", root.transform, center, wall.size, new Color(0.77f, 0.82f, 0.86f), true, 5);
            }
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

            if (solid)
            {
                BoxCollider2D collider = box.AddComponent<BoxCollider2D>();
                collider.size = Vector2.one;
            }
        }
    }
}

