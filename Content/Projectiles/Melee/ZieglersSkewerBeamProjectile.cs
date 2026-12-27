using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Terraria.Audio;

namespace Renality.Content.Projectiles.Melee
{
    public class ZieglersSkewerBeamProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5; // trailing afterimage
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            DrawOriginOffsetY = -26;
            Projectile.width = 52;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 60; // lives 1 second
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            // Light green glow
            Lighting.AddLight(Projectile.Center, 0f, 0.8f, 0.4f);

            // Rotate sprite to match velocity
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

            // Slight dust effect
            if (Main.rand.NextBool(3))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
                Main.dust[dust].velocity *= 0.5f;
                Main.dust[dust].noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            // Play Enchanted Sword beam impact sound
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);

            // Spawn BogDust on death
            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    ModContent.DustType<Dusts.SkewerBeamDust>(),
                    Projectile.velocity.X * 0.5f,
                    Projectile.velocity.Y * 0.5f
                );
            }
        }


    }
}
