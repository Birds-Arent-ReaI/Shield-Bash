using UnityEngine;

namespace ShieldBash
{
    public sealed class BotBrain
    {
        private readonly ShieldBashPlayer self;
        private float nextDecisionAt;
        private Vector2 wander;

        public BotBrain(ShieldBashPlayer self)
        {
            this.self = self;
        }

        public AbilityIntent Think(GameBootstrap game)
        {
            AbilityIntent intent = new AbilityIntent();
            ShieldBashPlayer target = FindTarget(game);

            if (Time.time >= nextDecisionAt)
            {
                wander = Random.insideUnitCircle.normalized;
                nextDecisionAt = Time.time + Random.Range(0.35f, 0.9f);
            }

            if (target == null)
            {
                intent.Move = wander;
                return intent;
            }

            Vector2 toTarget = target.transform.position - self.transform.position;
            float distance = toTarget.magnitude;
            Vector2 direction = distance > 0.01f ? toTarget / distance : wander;

            intent.Move = distance > 1.2f ? direction : -direction;
            intent.Bash = distance < 1.45f && Random.value < 0.06f;
            intent.Dash = distance > 2.4f && distance < 4.8f && Random.value < 0.025f;
            intent.ThrowShield = distance > 2f && distance < 7f && Random.value < 0.035f;
            intent.RecallShield = self.HasThrownShield && Random.value < 0.03f;
            intent.Guard = distance < 1.6f && Random.value < 0.2f;
            intent.Shockwave = distance < 1.2f && Random.value < 0.02f;
            return intent;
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
