using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Projectiles.Ranger
{
    class MechOozeBlasterProjectile : ModProjectile
    {
        private int aiTimer; // tracks ticks since fired

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 22;

            Projectile.friendly = true;
            Projectile.penetrate = 5;
            Projectile.localNPCHitCooldown = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.alpha = 50; // start fully visible
        }

        public override void AI()
        {
            aiTimer++;

            // Rotate sprite to match velocity
            if (Projectile.velocity.LengthSquared() > 0.1f)
                Projectile.rotation = Projectile.velocity.ToRotation();

            // --- Movement phases ---
            if (aiTimer <= 10)
            {
                // keep original velocity
            }
            else if (aiTimer <= 30)
            {
                float progress = (aiTimer - 18) / 12f; // 0 → 1
                Projectile.velocity *= 1f - 0.08f; // gradual slowdown

                Projectile.alpha += 15; // ~17 ticks until fully invisible
                if (Projectile.alpha >= 255)
                {
                    Projectile.Kill(); // despawn once invisible
                }
            }
        }
    }
}
