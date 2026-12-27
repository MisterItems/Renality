using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Effects.Minions;
using Renality.Content.Projectiles.Magic;
using System;
using Renality.Content.Minions.Projectiles;

namespace Renality.Content.Minions
{
    class BogSlimeMinion : ModProjectile
    {
        // ===== Tunables =====
        private const float DetectionRange = 750f;   // Increased from 500f
        private const float AttackRange = 350f;      // Slightly increased
        private const int ShootCooldown = 50;        // Faster shooting
        private const int IdleFrameTime = 24;        // Faster idle animation

        private const float Gravity = 0.35f;
        private const float MaxFallSpeed = 10f;
        private const float GroundFriction = 0.90f;
        private const float AirFriction = 0.98f;

        // Movement speeds increased
        private const float HopSpeedX_Follow = 4.0f;
        private const float HopSpeedX_Attack = 5.0f;
        private const float HopSpeedY_Short = -7.0f;
        private const float HopSpeedY_Long = -9.5f;

        private const float LeashTeleportDist = 1200f;
        private const float LeashKeepClose = 600f;

        // ===== State =====
        private int frameCounter;
        private int attackCooldown;
        private int fireDelay;
        private int postFireTimer;
        private int retargetTimer;
        private bool onGround;

        // Flying recall state
        private bool isRecalling;

        // store target index in ai[0] as int, -1 = none
        private ref float TargetIndexRef => ref Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 26;
            Projectile.netImportant = true;
            Projectile.friendly = false;
            Projectile.minionSlots = 1f;
            Projectile.alpha = 75;

            Projectile.aiStyle = -1;
            Projectile.minion = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;

            Projectile.timeLeft = 18000 * 5;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.DamageType = DamageClass.Summon;

            TargetIndexRef = -1;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            NPC target = GetTarget();
            fallThrough = target != null && target.Center.Y > Projectile.Bottom.Y + 12f;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = 0f;
            if (Projectile.velocity.Y != oldVelocity.Y && oldVelocity.Y > 0f)
                Projectile.velocity.Y = 0f;
            return false;
        }

        public override bool MinionContactDamage()
        {
            return false;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                player.ClearBuff(ModContent.BuffType<BogSlimeBuff>());
                return;
            }
            if (player.HasBuff(ModContent.BuffType<BogSlimeBuff>()))
                Projectile.timeLeft = 2;

            float distToPlayer = Vector2.Distance(Projectile.Center, player.Center);

            // Teleport if too far
            if (distToPlayer > LeashTeleportDist)
            {
                Projectile.Center = player.Center + new Vector2(Main.rand.Next(-40, 41), -20);
                Projectile.velocity = Vector2.Zero;
                isRecalling = false;
            }
            // Enter flying recall mode if too far away
            else if (distToPlayer > LeashKeepClose)
            {
                isRecalling = true;
            }
            else if (distToPlayer < 200f)
            {
                isRecalling = false;
            }

            if (isRecalling)
            {
                FlyBackToPlayer(player);
                return;
            }

            ApplyGravityAndFriction();

            // Acquire target if needed
            retargetTimer--;
            if (retargetTimer <= 0 || !ValidTarget(GetTarget()))
            {
                retargetTimer = 20;
                AcquireTarget(player);
            }

            NPC target = GetTarget();

            if (attackCooldown > 0) attackCooldown--;
            if (postFireTimer > 0) postFireTimer--;

            if (fireDelay > 0)
            {
                fireDelay--;
                Projectile.velocity.X *= 0.8f;
                Projectile.frame = 2;

                if (fireDelay == 0)
                    FireShot(player, target);

                return;
            }

            if (target != null)
            {
                float dist = Vector2.Distance(Projectile.Center, target.Center);

                if (dist > AttackRange || !HasLineOfSight(target))
                {
                    HopToward(target.Center, HopSpeedX_Attack, dist > 450f ? HopSpeedY_Long : HopSpeedY_Short);
                    PlayIdleFrames();
                }
                else
                {
                    Projectile.velocity.X *= 0.85f;

                    if (attackCooldown <= 0)
                    {
                        fireDelay = 6;
                        attackCooldown = ShootCooldown;
                        Projectile.frame = 2;
                    }
                    else
                    {
                        PlayIdleFrames();
                    }
                }
            }
            else
            {
                Vector2 idleAnchor = player.Center + new Vector2(60 * (1 + Projectile.minionPos % 3) * (player.direction), -8);
                HopToward(idleAnchor, HopSpeedX_Follow, HopSpeedY_Short);
                PlayIdleFrames();
            }
        }

        private void ApplyGravityAndFriction()
        {
            // much smaller check
            onGround = Collision.SolidCollision(
                new Vector2(Projectile.position.X, Projectile.position.Y + Projectile.height),
                Projectile.width,
                0);

            if (!onGround)
            {
                Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + Gravity, MaxFallSpeed);
                Projectile.velocity.X *= AirFriction;
            }
            else
            {
                Projectile.velocity.Y = 0f;
                Projectile.velocity.X *= GroundFriction;
                if (Math.Abs(Projectile.velocity.X) < 0.05f)
                    Projectile.velocity.X = 0f;
            }

            if (Math.Abs(Projectile.velocity.X) > 0.1f)
                Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
        }


        private void HopToward(Vector2 targetPos, float xSpeed, float jumpSpeedY)
        {
            if (!onGround)
                return;

            float dx = targetPos.X - Projectile.Center.X;
            float dir = Math.Sign(dx);
            Projectile.velocity.X = dir * xSpeed;

            bool obstacleAhead = Collision.SolidCollision(Projectile.Center + new Vector2(dir * (Projectile.width / 2 + 4), 0f), 8, Projectile.height - 2);
            if (Math.Abs(dx) > 12f || obstacleAhead)
                Projectile.velocity.Y = jumpSpeedY;
        }

        private void PlayIdleFrames()
        {
            if (postFireTimer > 0)
            {
                Projectile.frame = 3;
                return;
            }

            frameCounter++;
            if (frameCounter >= IdleFrameTime)
            {
                frameCounter = 0;
                Projectile.frame = (Projectile.frame == 0) ? 1 : 0;
            }
        }

        private void FireShot(Player owner, NPC target)
        {
            Projectile.frame = 3;
            postFireTimer = 8;

            if (owner.whoAmI != Main.myPlayer)
                return;

            Vector2 shootDir;
            if (target != null)
                shootDir = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            else
                shootDir = new Vector2(owner.direction, -0.2f).SafeNormalize(Vector2.UnitY);

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                Projectile.Center,
                shootDir * 8f,
                ModContent.ProjectileType<BogSlimeScrewProjectile>(),
                Projectile.damage,
                Projectile.knockBack,
                owner.whoAmI
            );
        }

        private void AcquireTarget(Player owner)
        {
            if (owner.HasMinionAttackTargetNPC)
            {
                int idx = owner.MinionAttackTargetNPC;
                if (idx >= 0 && idx < Main.maxNPCs && ValidTarget(Main.npc[idx]))
                {
                    TargetIndexRef = idx;
                    return;
                }
            }

            float bestDist2 = DetectionRange * DetectionRange;
            int bestIdx = -1;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!ValidTarget(npc)) continue;
                float d2 = Vector2.DistanceSquared(Projectile.Center, npc.Center);
                if (d2 < bestDist2)
                {
                    bestDist2 = d2;
                    bestIdx = i;
                }
            }
            TargetIndexRef = bestIdx;
        }

        private NPC GetTarget()
        {
            int idx = (int)TargetIndexRef;
            if (idx < 0 || idx >= Main.maxNPCs) return null;
            NPC npc = Main.npc[idx];
            if (!ValidTarget(npc))
            {
                TargetIndexRef = -1;
                return null;
            }
            return npc;
        }

        private static bool ValidTarget(NPC npc)
            => npc != null && npc.active && !npc.friendly && !npc.dontTakeDamage && npc.CanBeChasedBy();

        private bool HasLineOfSight(NPC npc)
        {
            return Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1);
        }

        private void FlyBackToPlayer(Player player)
        {
            Vector2 toPlayer = player.Center - Projectile.Center;
            float speed = 12f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toPlayer.SafeNormalize(Vector2.Zero) * speed, 0.1f);

            Projectile.tileCollide = false;

            // Emit BogDust while flying back
            if (Main.rand.NextBool(3))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<Dusts.BogDust>(), 0, 0, 150, default, 1.2f);
                Main.dust[dust].noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int frameHeight = tex.Height / Main.projFrames[Projectile.type];
            int frameY = Projectile.frame * frameHeight;
            Rectangle src = new Rectangle(0, frameY, tex.Width, frameHeight);

            Vector2 origin = new Vector2(src.Width / 2f, src.Height / 2f);
            Main.EntitySpriteDraw(
                tex,
                Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                src,
                Projectile.GetAlpha(lightColor),
                0f,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0f
            );
            return false;
        }
    }
}
