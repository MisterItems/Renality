using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Dusts;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using System;

namespace Renality.Content.Projectiles.Ranger
{
    class OozeGatlingGunProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            Main.projFrames[Projectile.type] = 4; // 4 frames stacked vertically
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 360;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.scale = 1.6f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / Main.projFrames[Type];
            int startY = frameHeight * Projectile.frame;
            Rectangle sourceRectangle = new Rectangle(0, startY, texture.Width, frameHeight);

            Vector2 origin = sourceRectangle.Size() / 2f;
            float offsetX = 20f;
            origin.X = Projectile.spriteDirection == 1 ? sourceRectangle.Width - offsetX : offsetX;

            Color drawColor = Projectile.GetAlpha(lightColor);
            Main.EntitySpriteDraw(texture,
                Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                sourceRectangle, drawColor, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            return false;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.2f; // Gravity

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            if (Projectile.velocity != Vector2.Zero)
                Projectile.rotation = Projectile.velocity.ToRotation();

            if (Main.rand.NextBool(10))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<BogSlimeDust>());
                Main.dust[dust].velocity *= 0.5f;
                Main.dust[dust].noGravity = false;
            }
        }

        // Replace only the OnKill method in your OozeGatlingGunProjectile class with this:

        public override void OnKill(int timeLeft)
        {
            // Play ooze explosion sound
            SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -0.2f, Volume = 1.2f }, Projectile.position);

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player owner = Main.player[Projectile.owner];
                int explosionRadius = 124;
                int aoeDamage = (int)(Projectile.damage * 0.75f);
                float aoeKnockback = 2f;

                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (npc == null || !npc.active || npc.life <= 0)
                        continue;

                    bool isTargetDummy = npc.type == NPCID.TargetDummy;
                    if (!isTargetDummy && !npc.CanBeChasedBy(Projectile))
                        continue;

                    float dist = Vector2.Distance(Projectile.Center, npc.Center);
                    if (dist <= explosionRadius)
                    {
                        int hitDirection = npc.Center.X > Projectile.Center.X ? 1 : -1;
                        owner.ApplyDamageToNPC(npc, aoeDamage, aoeKnockback, hitDirection, crit: false);
                        npc.netUpdate = true;
                    }
                }
            }

            // --- Visual ooze burst circle ---
            int dustCount = 40; // more particles = smoother circle
            float ringRadius = 32f; // distance from center
            for (int i = 0; i < dustCount; i++)
            {
                float angle = MathHelper.TwoPi * i / dustCount;
                Vector2 offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * ringRadius;

                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center + offset,
                    ModContent.DustType<BogSlimeDust>(),
                    offset.SafeNormalize(Vector2.Zero) * 3f, // push dust outward
                    100,
                    default,
                    1.5f
                );
                dust.noGravity = true;
            }
        }




    }
}
