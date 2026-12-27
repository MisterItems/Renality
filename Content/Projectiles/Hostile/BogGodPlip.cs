using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Dusts;

namespace Renality.Content.Projectiles.Hostile
{
    public class BogGodPlip : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            int elapsed = 1200 - Projectile.timeLeft;

            Projectile.velocity *= 1.02f;

            Lighting.AddLight(Projectile.Center, 0.2f, 0.7f, 0.3f);

            if (Projectile.velocity.Length() > 0.1f)
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    ModContent.DustType<BogSlimeDust>(), Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f);
            }
        }


    }
}
