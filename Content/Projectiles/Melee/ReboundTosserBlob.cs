using Microsoft.Xna.Framework;
using Renality.Content.Dusts;
using System;
using Terraria.ModLoader;
using Terraria;

namespace Renality.Content.Projectiles.Melee;

public class ReboundTosserBlob : ModProjectile
{
    private static readonly float sqrt2 = (float)Math.Sqrt(2);

    public override void SetDefaults()
    {
        Projectile.width = 34;
        Projectile.height = 34;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = -1; // Infinite bounces unless killed otherwise
        Projectile.timeLeft = 200;
        Projectile.tileCollide = true; // Allow bouncing
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        // Gravity
        Projectile.velocity.Y += 0.3f;
        Projectile.velocity.X *= 0.99f;

        // Light
        Lighting.AddLight(Projectile.Center, 0.2f, 0.7f, 0.3f);

        // Rotation
        if (Projectile.velocity.Length() > 0.1f)
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        // Dust
        if (Main.rand.NextBool(3))
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                ModContent.DustType<BogSlimeDust>(), Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f);

        // if (Projectile.timeLeft < 1)
        // {
        //     float increment = (float)(2.0f * Math.PI) / 10;
        //
        //     for (int i = 0; i < 10; i++)
        //     {
        //         float xVector = (float)Math.Cos(increment * i);
        //         float yVector = (float)Math.Sin(increment * i);
        //         float magnitude = (float)Math.Sqrt(xVector + yVector);
        //         Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
        //             ModContent.DustType<BogSlimeDust>(), xVector / magnitude, yVector / magnitude);
        //     }
        // }
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        // Bounce effect
        if (Projectile.velocity.X != oldVelocity.X)
            Projectile.velocity.X = -(oldVelocity.X * 0.95f);

        if (Projectile.velocity.Y != oldVelocity.Y)
            Projectile.velocity.Y = -(oldVelocity.Y * 0.95f);

        return false; // return false so it doesn't die on collision
    }
}