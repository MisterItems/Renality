using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.Audio;
using Terraria.ID;
using Microsoft.Xna.Framework.Graphics;

namespace Renality.Content.Projectiles.Melee
{
    class GelrendSplitterProjectile : ModProjectile
    {
        private const int SwordThrustDuration = 20;
        private const int SlashDuration = 120;
        private const float SwordThrustDistance = 16f * 12f;
        private const float SlashDistance = 16f * 75f;

        private Vector2 startPos;
        private Vector2 dir;
        private bool initialized = false; // captured on first AI() tick instead of OnSpawn

        public override void SetDefaults()
        {
            Projectile.width = 68;
            Projectile.height = 110;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ownerHitCheck = false;
            Projectile.extraUpdates = 0;
            Projectile.timeLeft = SwordThrustDuration + SlashDuration;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (!initialized)
            {
                // Projectile.Center and Projectile.velocity are both part of the
                // spawn packet itself, so this is identical on every machine —
                // unlike OnSpawn, which only ran on the owning client.
                startPos = Projectile.Center;
                dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                initialized = true;
            }

            int t = (SwordThrustDuration + SlashDuration) - Projectile.timeLeft;

            if (t < SwordThrustDuration)
            {
                // Thrust phase
                float progress = t / (float)SwordThrustDuration;
                float eased = EaseOutQuad(progress);
                float dist = SwordThrustDistance * eased;
                Projectile.Center = startPos + dir * dist;
                Projectile.frame = 0;

                // Ensure full damage in thrust phase
                Projectile.damage = Projectile.originalDamage;
            }
            else
            {
                // Play sound exactly once when slash starts
                if (Projectile.frame == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item60, Projectile.Center);
                    Projectile.damage = Projectile.originalDamage / 2; // Half damage for slash
                }

                // Slash phase
                int slashT = t - SwordThrustDuration;
                float progress = slashT / (float)SlashDuration;
                float eased = EaseOutQuad(progress);
                float dist = SwordThrustDistance + (SlashDistance - SwordThrustDistance) * eased;
                Projectile.Center = startPos + dir * dist;
                Projectile.frame = 1;
            }

            Projectile.rotation = dir.ToRotation();
            Projectile.spriteDirection = dir.X >= 0 ? 1 : -1;
        }

        private float EaseOutQuad(float x) => 1f - (1f - x) * (1f - x);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;

            int frameHeight = texture.Height;
            int frameWidth = texture.Width / 2; // two frames side by side
            Rectangle source = new Rectangle(Projectile.frame * frameWidth, 0, frameWidth, frameHeight);

            Vector2 origin = new Vector2(frameWidth / 2f, frameHeight / 2f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                source,
                lightColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None,
                0
            );

            return false;
        }
    }
}