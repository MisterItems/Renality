using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Enums;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework.Graphics;

namespace Renality.Content.Projectiles.Melee
{
    class GloomiteShortswordProjectile : ModProjectile
    {
        public const int FadeInDuration = 2;
        public const int FadeOutDuration = 2;

        public const int TotalDuration = 10;

        // The "width" of the blade
        public float CollisionWidth => 45f * Projectile.scale;

        public int Timer
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.scale = 1.15f;
            Projectile.aiStyle = ProjAIStyleID.ShortSword;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ownerHitCheck = true;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 20;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Get texture
            var texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;

            // Calculate origin (center of texture)
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);

            // Apply a rotation offset to correct your sprite
            float rotationFix = MathHelper.ToRadians(-45f); // rotate -45 degrees to fix sprite

            // Draw manually
            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                Projectile.rotation + rotationFix, // rotation correction
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false; // don't let vanilla draw it again
        }

    }
}
