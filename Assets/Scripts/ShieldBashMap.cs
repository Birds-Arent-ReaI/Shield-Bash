using System.Collections.Generic;
using UnityEngine;

namespace ShieldBash
{
    public sealed class ShieldBashMap
    {
        public string Name;
        public Color FloorColor;
        public List<Rect> Walls = new List<Rect>();
        public List<Vector2> Spawns = new List<Vector2>();
    }

    public static class ShieldBashMapLibrary
    {
        public static readonly ShieldBashMap[] Maps =
        {
            BoxCourt(),
            Crossfire(),
            RicochetRing(),
            SplitBridge()
        };

        private static ShieldBashMap BoxCourt()
        {
            ShieldBashMap map = Base("Box Court", new Color(0.11f, 0.15f, 0.18f));
            map.Walls.Add(new Rect(-8.5f, -5.25f, 17f, 0.5f));
            map.Walls.Add(new Rect(-8.5f, 4.75f, 17f, 0.5f));
            map.Walls.Add(new Rect(-8.5f, -5f, 0.5f, 10f));
            map.Walls.Add(new Rect(8f, -5f, 0.5f, 10f));
            map.Walls.Add(new Rect(-1f, -0.35f, 2f, 0.7f));
            return map;
        }

        private static ShieldBashMap Crossfire()
        {
            ShieldBashMap map = Base("Crossfire", new Color(0.13f, 0.12f, 0.16f));
            AddBounds(map);
            map.Walls.Add(new Rect(-0.3f, -4f, 0.6f, 3f));
            map.Walls.Add(new Rect(-0.3f, 1f, 0.6f, 3f));
            map.Walls.Add(new Rect(-6f, -0.3f, 3f, 0.6f));
            map.Walls.Add(new Rect(3f, -0.3f, 3f, 0.6f));
            return map;
        }

        private static ShieldBashMap RicochetRing()
        {
            ShieldBashMap map = Base("Ricochet Ring", new Color(0.09f, 0.16f, 0.14f));
            AddBounds(map);
            map.Walls.Add(new Rect(-5.6f, -3.4f, 2.4f, 0.5f));
            map.Walls.Add(new Rect(3.2f, -3.4f, 2.4f, 0.5f));
            map.Walls.Add(new Rect(-5.6f, 2.9f, 2.4f, 0.5f));
            map.Walls.Add(new Rect(3.2f, 2.9f, 2.4f, 0.5f));
            map.Walls.Add(new Rect(-0.5f, -0.5f, 1f, 1f));
            return map;
        }

        private static ShieldBashMap SplitBridge()
        {
            ShieldBashMap map = Base("Split Bridge", new Color(0.16f, 0.13f, 0.10f));
            AddBounds(map);
            map.Walls.Add(new Rect(-1.15f, -4.6f, 0.5f, 3.7f));
            map.Walls.Add(new Rect(0.65f, -4.6f, 0.5f, 3.7f));
            map.Walls.Add(new Rect(-1.15f, 0.9f, 0.5f, 3.7f));
            map.Walls.Add(new Rect(0.65f, 0.9f, 0.5f, 3.7f));
            return map;
        }

        private static ShieldBashMap Base(string name, Color floorColor)
        {
            ShieldBashMap map = new ShieldBashMap { Name = name, FloorColor = floorColor };
            map.Spawns.Add(new Vector2(-5.7f, 3.1f));
            map.Spawns.Add(new Vector2(5.7f, -3.1f));
            map.Spawns.Add(new Vector2(-5.7f, -3.1f));
            map.Spawns.Add(new Vector2(5.7f, 3.1f));
            map.Spawns.Add(new Vector2(0f, 3.55f));
            map.Spawns.Add(new Vector2(0f, -3.55f));
            return map;
        }

        private static void AddBounds(ShieldBashMap map)
        {
            map.Walls.Add(new Rect(-8.5f, -5.25f, 17f, 0.5f));
            map.Walls.Add(new Rect(-8.5f, 4.75f, 17f, 0.5f));
            map.Walls.Add(new Rect(-8.5f, -5f, 0.5f, 10f));
            map.Walls.Add(new Rect(8f, -5f, 0.5f, 10f));
        }
    }
}

