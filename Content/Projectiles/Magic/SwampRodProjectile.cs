using Microsoft.Xna.Framework;
using Renality.Content.Dusts;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Projectiles.Magic
{
    public class SwampRodProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 150;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.light = 0.3f;
            Projectile.Opacity = 0f; // Start fully transparent

            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            // ---- FADE IN / OUT ----
            const float fadeTime = 30f; // half a second (60 FPS)
            float fadeIn = Utils.GetLerpValue(0f, fadeTime, Projectile.localAI[0], clamped: true);
            float fadeOut = Utils.GetLerpValue(0f, fadeTime, Projectile.timeLeft, clamped: true);
            Projectile.Opacity = fadeIn * fadeOut * 0.5f;

            Projectile.localAI[0]++; // Keep track of how long the projectile has existed

            // ---- DUST TRAIL ----
            if (Main.rand.NextBool(4))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<BogDust>());
                Main.dust[dust].noGravity = true;
                Main.dust[dust].scale = 1.2f;
            }

            // ---- HOMING LOGIC ----
            float maxDetectRadius = 300f;
            float homingStrength = 0.08f;

            NPC closestNPC = FindClosestNPC(maxDetectRadius);
            if (closestNPC != null)
            {
                Vector2 direction = closestNPC.Center - Projectile.Center;
                direction.Normalize();
                direction *= 4f; // Final desired speed (slow moving projectile)

                Projectile.velocity = Vector2.Lerp(Projectile.velocity, direction, homingStrength);
            }

            // ---- ROTATION ----
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        // Helper to find nearest enemy
        private NPC FindClosestNPC(float maxDetectDistance)
        {
            NPC closestNPC = null;
            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            foreach (NPC npc in Main.npc)
            {
                if (npc.CanBeChasedBy())
                {
                    float sqrDistanceToNPC = Vector2.DistanceSquared(npc.Center, Projectile.Center);
                    if (sqrDistanceToNPC < sqrMaxDetectDistance)
                    {
                        sqrMaxDetectDistance = sqrDistanceToNPC;
                        closestNPC = npc;
                    }
                }
            }
            return closestNPC;
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item72 with { Pitch = 1f, Volume = 1.25f }, target.position);

            base.OnHitNPC(target, hit, damageDone);
        }
    }
}
