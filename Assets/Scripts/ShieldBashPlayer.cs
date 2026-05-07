using System.Collections;
using UnityEngine;

namespace ShieldBash
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public sealed class ShieldBashPlayer : MonoBehaviour
    {
        public int PlayerNumber { get; private set; }
        public bool IsBot { get; private set; }
        public bool IsAlive { get; private set; } = true;
        public bool IsGuarding => Time.time < guardUntil;
        public bool HasThrownShield => activeShield != null;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5.8f;
        [SerializeField] private float dashSpeed = 14f;
        [SerializeField] private float dashDuration = 0.12f;
        [SerializeField] private float dashCooldown = 0.75f;

        [Header("Shield")]
        [SerializeField] private float bashForce = 12f;
        [SerializeField] private float bashRange = 1.05f;
        [SerializeField] private float bashCooldown = 0.45f;
        [SerializeField] private float guardDuration = 0.38f;
        [SerializeField] private float throwCooldown = 0.6f;
        [SerializeField] private float shockwaveCooldown = 2.2f;

        private GameBootstrap game;
        private Rigidbody2D body;
        private SpriteRenderer sprite;
        private BotBrain botBrain;
        private Color playerColor;
        private Vector2 facing = Vector2.right;
        private Vector2 spawnPoint;
        private float nextDashAt;
        private float nextBashAt;
        private float nextThrowAt;
        private float nextShockwaveAt;
        private float guardUntil;
        private float invulnerableUntil;
        private ShieldProjectile activeShield;
        private ShieldFighterVisual visual;

        public void Initialize(GameBootstrap game, int playerNumber, bool isBot, CharacterLoadout character, BotDifficulty botDifficulty, Vector2 spawnPoint)
        {
            this.game = game;
            PlayerNumber = playerNumber;
            IsBot = isBot;
            playerColor = character.Color;
            this.spawnPoint = spawnPoint;
            moveSpeed *= character.SpeedMultiplier;
            dashSpeed *= character.SpeedMultiplier;
            bashForce *= character.BashMultiplier;
            bashCooldown *= character.CooldownMultiplier;
            dashCooldown *= character.CooldownMultiplier;
            throwCooldown *= character.CooldownMultiplier;
            shockwaveCooldown *= character.CooldownMultiplier;

            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.linearDamping = 8f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D circle = GetComponent<CircleCollider2D>();
            circle.radius = 0.36f;

            sprite = GetComponent<SpriteRenderer>();
            sprite.sprite = RuntimeSpriteFactory.Square(character.Color);
            sprite.sortingOrder = 10;
            sprite.enabled = false;
            transform.localScale = new Vector3(0.72f, 0.72f, 1f);
            transform.position = spawnPoint;
            visual = ShieldFighterVisual.Attach(transform, character.Color, playerNumber);

            botBrain = isBot ? new BotBrain(this, botDifficulty) : null;
        }

        private void Update()
        {
            if (!IsAlive)
            {
                return;
            }

            AbilityIntent intent = IsBot ? botBrain.Think(game) : ShieldBashInput.ReadHuman(PlayerNumber - 1);
            if (intent.Move.sqrMagnitude > 0.05f)
            {
                facing = intent.Move.normalized;
            }

            if (intent.Bash)
            {
                TryBash();
            }

            if (intent.Guard)
            {
                guardUntil = Mathf.Max(guardUntil, Time.time + guardDuration * Time.deltaTime * 8f);
            }

            if (intent.Dash)
            {
                TryDash();
            }

            if (intent.ThrowShield)
            {
                TryThrowShield();
            }

            if (intent.RecallShield && activeShield != null)
            {
                activeShield.Recall();
            }

            if (intent.Shockwave)
            {
                TryShockwave();
            }

            Vector2 velocity = intent.Move * moveSpeed;
            if (Time.time < invulnerableUntil)
            {
                velocity += facing * 1.5f;
            }
            body.linearVelocity = Vector2.Lerp(body.linearVelocity, velocity, 0.35f);

            sprite.color = IsGuarding ? Color.Lerp(playerColor, Color.white, 0.55f) : playerColor;
            visual.Face(facing);
            visual.SetGuarding(IsGuarding);
        }

        public void TakeHit(ShieldBashPlayer attacker, Vector2 force)
        {
            if (!IsAlive || Time.time < invulnerableUntil)
            {
                return;
            }

            if (IsGuarding)
            {
                body.AddForce(-force * 0.35f, ForceMode2D.Impulse);
                return;
            }

            body.AddForce(force, ForceMode2D.Impulse);
            StartCoroutine(Knockout(attacker));
        }

        public void CatchShield()
        {
            activeShield = null;
        }

        private void TryBash()
        {
            if (Time.time < nextBashAt)
            {
                return;
            }

            nextBashAt = Time.time + bashCooldown;
            body.AddForce(facing * bashForce * 0.42f, ForceMode2D.Impulse);

            RaycastHit2D wallHit = Physics2D.Raycast((Vector2)transform.position + facing * 0.45f, facing, 0.55f);
            if (wallHit.collider != null && wallHit.collider.GetComponent<ShieldBashPlayer>() == null)
            {
                body.AddForce(-facing * bashForce * 0.6f, ForceMode2D.Impulse);
            }

            foreach (Collider2D hit in Physics2D.OverlapCircleAll((Vector2)transform.position + facing * 0.55f, bashRange))
            {
                ShieldBashPlayer target = hit.GetComponent<ShieldBashPlayer>();
                if (target == null || target == this)
                {
                    continue;
                }

                Vector2 force = (target.transform.position - transform.position).normalized * bashForce;
                target.TakeHit(this, force);
            }
        }

        private void TryDash()
        {
            if (Time.time < nextDashAt)
            {
                return;
            }

            nextDashAt = Time.time + dashCooldown;
            invulnerableUntil = Time.time + dashDuration;
            body.AddForce(facing * dashSpeed, ForceMode2D.Impulse);
        }

        private void TryThrowShield()
        {
            if (Time.time < nextThrowAt || activeShield != null)
            {
                return;
            }

            nextThrowAt = Time.time + throwCooldown;
            GameObject shieldObject = new GameObject("P" + PlayerNumber + " Shield");
            shieldObject.transform.position = (Vector2)transform.position + facing * 0.75f;
            shieldObject.AddComponent<Rigidbody2D>();
            shieldObject.AddComponent<CircleCollider2D>();
            shieldObject.AddComponent<SpriteRenderer>();
            activeShield = shieldObject.AddComponent<ShieldProjectile>();
            activeShield.Launch(this, facing, Color.Lerp(playerColor, Color.white, 0.35f));
        }

        private void TryShockwave()
        {
            if (Time.time < nextShockwaveAt)
            {
                return;
            }

            nextShockwaveAt = Time.time + shockwaveCooldown;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, 1.65f))
            {
                ShieldBashPlayer target = hit.GetComponent<ShieldBashPlayer>();
                if (target == null || target == this)
                {
                    continue;
                }

                Vector2 force = (target.transform.position - transform.position).normalized * (bashForce * 0.8f);
                target.TakeHit(this, force);
            }
        }

        private IEnumerator Knockout(ShieldBashPlayer attacker)
        {
            IsAlive = false;
            visual.SetVisible(false);
            body.simulated = false;
            game.ScoreKnockout(attacker, this);
            yield return new WaitForSeconds(1.25f);
            transform.position = spawnPoint;
            body.linearVelocity = Vector2.zero;
            body.simulated = true;
            visual.SetVisible(true);
            IsAlive = true;
            invulnerableUntil = Time.time + 1f;
        }
    }
}
