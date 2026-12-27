using Microsoft.Xna.Framework;
using Renality.Content.Dusts;
using System;
using Terraria.ModLoader;
using Terraria;
using Terraria.DataStructures;

namespace Renality.Content.Projectiles.Hostile
{
    class BogGodShard : ModProjectile
    {
        private Vector2 initialVelocity;
        private bool initialized = false; // set on first AI() tick, works identically on every machine

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 32;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            if (!initialized)
            {
                // Captured here instead of OnSpawn, since OnSpawn only runs on the
                // machine that called NewProjectile (the server) — AI() runs everywhere.
                initialVelocity = Projectile.velocity;
                initialized = true;
            }

            float maxSpeed = initialVelocity.Length() * 0.4f; // capped speed (was cached from OnSpawn before)

            int elapsed = 300 - Projectile.timeLeft; // ticks since spawn

            // Timing phases
            float slowDownTime = 45f; // 1.5s
            float speedUpTime = 120f; // 2s
            float totalTime = slowDownTime + speedUpTime;

            float speedMult = 1f;

            if (elapsed <= slowDownTime)
            {
                // Lerp from 1 → 0
                float t = elapsed / slowDownTime;
                speedMult = MathHelper.Lerp(1f, 0f, t);
                Projectile.velocity = initialVelocity * speedMult;
            }
            else if (elapsed <= totalTime)
            {
                // Lerp from 0 → 0.7 (max speed)
                float t = (elapsed - slowDownTime) / speedUpTime;
                float currentSpeed = MathHelper.Lerp(0f, maxSpeed, t);

                // --- Homing starts here while still building up ---
                Player target = GetAssignedTarget();
                if (target != null)
                {
                    Vector2 toTarget = target.Center - Projectile.Center;
                    toTarget.Normalize();

                    float homingStrength = 0.08f; // smoother = lower value
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, toTarget * currentSpeed, homingStrength);
                }
                else
                {
                    // If the assigned player is gone, just keep old direction
                    Projectile.velocity = Vector2.Normalize(initialVelocity) * currentSpeed;
                }
            }
            else
            {
                // After 3.5s → stay at max capped speed with homing
                Player target = GetAssignedTarget();
                if (target != null)
                {
                    Vector2 toTarget = target.Center - Projectile.Center;
                    toTarget.Normalize();

                    float homingStrength = 0.1f; // slightly stronger after full speed
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, toTarget * maxSpeed, homingStrength);
                }
                else
                {
                    Projectile.velocity = Vector2.Normalize(initialVelocity) * maxSpeed;
                }
            }

            // Lighting + visuals
            Lighting.AddLight(Projectile.Center, 0.2f, 0.7f, 0.3f);

            if (Projectile.velocity.Length() > 0.1f)
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    ModContent.DustType<BogSlimeDust>(), Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f);
            }
        }

        private Player GetAssignedTarget()
        {
            int targetPlayerIndex = (int)Projectile.ai[0]; // read directly — ai0 is always synced, no caching needed

            if (targetPlayerIndex < 0 || targetPlayerIndex >= Main.maxPlayers)
                return null;

            Player target = Main.player[targetPlayerIndex];
            if (target.active && !target.dead)
                return target;

            return null;
        }
    }
}