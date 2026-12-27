using Microsoft.Xna.Framework;
using Renality.Content.Dusts;
using System;
using Terraria.ModLoader;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace Renality.Content.Projectiles.Melee
{
    class GreatCoagulatorShard : ModProjectile
    {
        private Vector2 initialVelocity;
        private bool hasFiredAtTarget;

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 32;
            Projectile.friendly = true; // now damages NPCs
            Projectile.hostile = false; // no longer damages players
            Projectile.penetrate = 1;
            Projectile.timeLeft = 200; // despawns automatically after 200 frames
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Offset the initial upward direction by a random -45 to 45 degrees
            float randomAngle = MathHelper.ToRadians(Main.rand.NextFloat(-45f, 45f));
            Projectile.velocity = Projectile.velocity.RotatedBy(randomAngle);

            // Save (randomized) velocity so we know how fast to fire once we lock on
            initialVelocity = Projectile.velocity;
        }

        public override void AI()
        {
            float slowDownTime = 20f; // ticks to come to a full stop
            int elapsed = 200 - Projectile.timeLeft;

            if (!hasFiredAtTarget)
            {
                if (elapsed <= slowDownTime)
                {
                    // Phase 1: lerp down to a halt
                    float t = elapsed / slowDownTime;
                    float speedMult = MathHelper.Lerp(1f, 0f, t);
                    Projectile.velocity = initialVelocity * speedMult;
                }
                else
                {
                    // Fully stopped - look for the nearest valid enemy to commit to
                    Projectile.velocity = Vector2.Zero;

                    float shotSpeed = Math.Max(initialVelocity.Length(), 15f);
                    NPC target = FindClosestEnemy(800f);

                    if (target != null)
                    {
                        Vector2 toTarget = target.Center - Projectile.Center;

                        // Lock in direction + speed once, then leave it alone - constant velocity from here on
                        Projectile.velocity = toTarget.SafeNormalize(Vector2.UnitY) * shotSpeed;
                    }
                    else
                    {
                        // No target found - just fire straight up instead of continuing to wait
                        Projectile.velocity = Vector2.UnitY * -1f * shotSpeed;
                    }

                    hasFiredAtTarget = true;
                    SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
                }
            }
            // Once hasFiredAtTarget is true, we don't touch velocity again - it travels in a straight line


            if (Projectile.velocity.Length() > 0.1f)
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Main.rand.NextBool(5))
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    ModContent.DustType<BogSlimeDust>(), Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f);
            }
        }

        private NPC FindClosestEnemy(float maxDetectDistance)
        {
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
    }
}