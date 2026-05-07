using UnityEngine;

namespace ShieldBash
{
    public sealed class BotBrain
    {
        private readonly ShieldBashPlayer self;
        private readonly BotDifficulty difficulty;
        private float nextDecisionAt;
        private Vector2 wander;

        public BotBrain(ShieldBashPlayer self, BotDifficulty difficulty)
        {
            this.self = self;
            this.difficulty = difficulty;
        }

        public AbilityIntent Think(GameBootstrap game)
        {
            AbilityIntent intent = new AbilityIntent();
            ShieldBashPlayer target = FindTarget(game);

            if (Time.time >= nextDecisionAt)
            {
                wander = Random.insideUnitCircle.normalized;
                nextDecisionAt = Time.time + Random.Range(0.35f, 0.9f) * DecisionDelayMultiplier();
            }

            if (target == null)
            {
                intent.Move = wander;
                return intent;
            }

            Vector2 toTarget = target.transform.position - self.transform.position;
            float distance = toTarget.magnitude;
            Vector2 direction = distance > 0.01f ? toTarget / distance : wander;

            float aggression = AggressionMultiplier();
            intent.Move = distance > 1.2f ? direction : -direction;
            intent.Bash = distance < 1.45f && Random.value < 0.055f * aggression;
            intent.Dash = distance > 2.4f && distance < 4.8f && Random.value < 0.022f * aggression;
            intent.ThrowShield = distance > 2f && distance < 7f && Random.value < 0.032f * aggression;
            intent.RecallShield = self.HasThrownShield && Random.value < 0.028f * aggression;
            intent.Guard = distance < 1.6f && Random.value < 0.16f * aggression;
            intent.Shockwave = distance < 1.2f && Random.value < 0.018f * aggression;
            return intent;
        }

        private float AggressionMultiplier()
        {
            if (difficulty == BotDifficulty.Easy) return 0.65f;
            if (difficulty == BotDifficulty.Hard) return 1.45f;
            return 1f;
        }

        private float DecisionDelayMultiplier()
        {
            if (difficulty == BotDifficulty.Easy) return 1.3f;
            if (difficulty == BotDifficulty.Hard) return 0.72f;
            return 1f;
        }

        private ShieldBashPlayer FindTarget(GameBootstrap game)
        {
            ShieldBashPlayer best = null;
            float bestDistance = float.MaxValue;

            foreach (ShieldBashPlayer player in game.Players)
            {
                if (player == self || !player.IsAlive)
                {
                    continue;
                }

                float distance = Vector2.Distance(self.transform.position, player.transform.position);
                if (distance < bestDistance)
                {
                    best = player;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}
