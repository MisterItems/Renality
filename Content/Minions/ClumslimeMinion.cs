using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Effects.Minions;

namespace Renality.Content.Minions
{
    public class ClumslimeMinion : ModProjectile
    {
        // Frame pattern: 1, 2, 3, 2 (as 0-indexed: 0, 1, 2, 1), repeating
        private static readonly int[] framePattern = { 0, 1, 2, 1 };
        private int patternIndex;
        private int frameTimer;

        private int targetNPCIndex = -1;
        private int aiTimer;
        private float rampStartSpeed;

        private const float MaxSpeed = 4f;
        private const float BounceSpeed = 5f;
        private const float AccelTime = 90f;
        private const float TurnRate = 0.1f;
        private const float DetectRange = 700f;
        private const float MaxOwnerDistance = 2000f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3; // 3 stacked frames in the texture
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true; // allows right-click target selection
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;

            Projectile.tileCollide = false; // we handle our own bounce check, same as the enemy version
            Projectile.ignoreWater = true;

            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanCutTiles() => false;

        public override bool MinionContactDamage() => true;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!CheckActive(owner))
                return;

            // Snap back if it somehow ends up stranded far from its owner
            if (Vector2.Distance(Projectile.Center, owner.Center) > MaxOwnerDistance)
            {
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
            }

            NPC target = GetAssignedTarget();

            if (target == null)
            {
                target = FindTargetNPC(owner, DetectRange);
                targetNPCIndex = target?.whoAmI ?? -1;
            }

            Vector2 destination = target != null ? target.Center : owner.Center;
            MoveTowards(destination);

            Animate();
        }

        private bool CheckActive(Player owner)
        {
            if (owner.active && !owner.dead && owner.HasBuff(ModContent.BuffType<ClumslimeBuff>()))
            {
                Projectile.timeLeft = 2; // kept alive by the buff, not its own lifespan
                return true;
            }

            return false;
        }

        private void MoveTowards(Vector2 destination)
        {
            if (TryBounceOffOtherMinions())
                return; // velocity was already set to a bounce-away vector this frame

            Vector2 toDest = (destination - Projectile.Center).SafeNormalize(Vector2.UnitX);

            if (aiTimer < AccelTime)
                aiTimer++;

            float currentSpeed = MathHelper.Lerp(rampStartSpeed, MaxSpeed, aiTimer / AccelTime);

            if (Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = toDest * currentSpeed;
            }
            else
            {
                Vector2 currentDir = Projectile.velocity.SafeNormalize(toDest);
                Vector2 newDir = Vector2.Lerp(currentDir, toDest, TurnRate).SafeNormalize(toDest);
                Projectile.velocity = newDir * currentSpeed;
            }
        }

        private bool TryBounceOffOtherMinions()
        {
            float combinedRadius = (Projectile.width + Projectile.height) / 2f;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (i == Projectile.whoAmI) continue;

                Projectile other = Main.projectile[i];
                if (!other.active || other.type != Projectile.type) continue;

                float dist = Vector2.Distance(Projectile.Center, other.Center);
                if (dist > 0f && dist < combinedRadius)
                {
                    Vector2 pushDir = (Projectile.Center - other.Center).SafeNormalize(Vector2.UnitX);
                    Projectile.velocity = pushDir * BounceSpeed;

                    aiTimer = 0;
                    rampStartSpeed = BounceSpeed;
                    return true;
                }
            }

            return false;
        }

        private void Animate()
        {
            frameTimer++;

            if (frameTimer >= 4)
            {
                frameTimer = 0;
                patternIndex = (patternIndex + 1) % framePattern.Length;
            }

            Projectile.frame = framePattern[patternIndex];
        }

        private NPC FindTargetNPC(Player owner, float maxDetectDistance)
        {
            // Respect a manually selected target (right-click) if the player has one
            if (owner.HasMinionAttackTargetNPC)
            {
                NPC selected = Main.npc[owner.MinionAttackTargetNPC];
                if (selected.active && selected.CanBeChasedBy(Projectile))
                    return selected;
            }

            NPC closest = null;
            float sqrMaxDist = maxDetectDistance * maxDetectDistance;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && npc.CanBeChasedBy(Projectile))
                {
                    float sqrDist = Vector2.DistanceSquared(npc.Center, Projectile.Center);
                    if (sqrDist < sqrMaxDist)
                    {
                        sqrMaxDist = sqrDist;
                        closest = npc;
                    }
                }
            }

            return closest;
        }

        private NPC GetAssignedTarget()
        {
            if (targetNPCIndex < 0 || targetNPCIndex >= Main.maxNPCs)
                return null;

            NPC npc = Main.npc[targetNPCIndex];
            if (npc.active && npc.CanBeChasedBy(Projectile))
                return npc;

            return null;
        }
    }
}