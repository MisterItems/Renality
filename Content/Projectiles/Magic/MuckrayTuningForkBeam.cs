using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Renality.Content.Projectiles.Magic
{
    public class MuckrayTuningForkBeam : ModProjectile
    {
        private const float BeamLength = 400f;
        private const float BeamThickness = 24f;

        public override void SetDefaults()
        {
            Projectile.width = 714;
            Projectile.height = 24;

            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 100;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 24;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Travel at a constant speed of 75, in whatever direction it was fired
            Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 75f;
        }

        public override void AI()
        {
            // Recompute every tick from velocity instead of caching it once in OnSpawn,
            // since velocity is reliably synced to every client but rotation isn't.
            Projectile.rotation = Projectile.velocity.ToRotation();

            Lighting.AddLight(Projectile.Center, 0.3f, 0.9f, 0.5f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * BeamLength;
            float collisionPoint = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(), start, end, BeamThickness, ref collisionPoint);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.damage = (int)(Projectile.damage * 0.8f);
            if (Projectile.damage < 1)
                Projectile.damage = 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new Vector2(0f, texture.Height / 2f);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            if (Projectile.velocity.X < 0f)
                Main.spriteBatch.Draw(texture, drawPos, null, lightColor, Projectile.rotation, origin, 1f, SpriteEffects.FlipVertically, 0f);
            else
                Main.spriteBatch.Draw(texture, drawPos, null, lightColor, Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);

            return false;
        }
    }
}