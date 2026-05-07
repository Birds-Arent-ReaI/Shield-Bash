using UnityEngine;

namespace ShieldBash
{
    public struct CharacterLoadout
    {
        public string Name;
        public string Trait;
        public Color Color;
        public float SpeedMultiplier;
        public float BashMultiplier;
        public float CooldownMultiplier;

        public CharacterLoadout(string name, string trait, Color color, float speedMultiplier, float bashMultiplier, float cooldownMultiplier)
        {
            Name = name;
            Trait = trait;
            Color = color;
            SpeedMultiplier = speedMultiplier;
            BashMultiplier = bashMultiplier;
            CooldownMultiplier = cooldownMultiplier;
        }
    }
}

