using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using Terraria.DataStructures;
using Terraria;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.ID;

namespace Renality.Content.Projectiles.Magic
{
    public class RottenScrewProjectile : ModProjectile
    {
        private const int RaiseDuration = 30; // 0.5 seconds at 60fps
        private const float RaiseHeight = 80f;
        private const float HomingSpeed = 10f;
        private const float HomingTurnSpeed = 0.4f;
        private const float SearchRadius = 1000;

        private Vector2 startPos;
        private Vector2 raiseTargetPos;
        private bool raising = true;
        private bool startedHoming = false;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5; // 5 vertical frames
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Magic; // Now magic damage
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];

            // Pick random frame
            Projectile.frame = Main.rand.Next(5);

            // Initial position
            startPos = player.Center;

            // Random offset angle between -45 and 45 degrees
            float angle = MathHelper.ToRadians(Main.rand.Next(-75, 76));
            Vector2 offset = new Vector2(0, -RaiseHeight).RotatedBy(angle);
            raiseTargetPos = player.Center + offset;

            Projectile.Center = player.Center;
            raising = true;

            Projectile.ai[0] = 0; // Timer
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.ai[0]++;

            if (raising)
            {
                float progress = Projectile.ai[0] / RaiseDuration;
                if (progress >= 1f)
                {
                    progress = 1f;
                    raising = false;
                }

                // Ease out (slows near the end)
                float eased = EaseOutQuad(progress);
                Projectile.Center = Vector2.Lerp(startPos, raiseTargetPos, eased);
                Projectile.velocity = Vector2.Zero;
            }
            else
            {
                // If homing just started
                if (!startedHoming)
                {
                    startedHoming = true;
                    // Spawn a few dust particles (low count to avoid spam with many projectiles)
                    for (int i = 0; i < 2; i++)
                    {
                        int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                                                ModContent.DustType<Dusts.ScrewDust>(), 0f, 0f, 100, default, 1f);
                        Main.dust[dust].noGravity = true;
                    }
                }

                NPC target = FindClosestNPC(SearchRadius);
                if (target != null)
                {
                    Vector2 toTarget = target.Center - Projectile.Center;
                    float distance = toTarget.Length();
                    if (distance > 0f)
                    {
                        toTarget.Normalize();
                        Projectile.velocity = Vector2.Lerp(Projectile.velocity, toTarget * HomingSpeed, HomingTurnSpeed);
                    }
                }
                else
                {
                    // 25% chance of dust when idle without a target
                    if (Main.rand.NextFloat() < 0.25f)
                    {
                        int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                                                ModContent.DustType<Dusts.ScrewDust>(), 0f, 0f, 100, default, 1f);
                        Main.dust[dust].noGravity = true;
                    }

                    // Play sound once before disappearing
                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                    Projectile.Kill();
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Play explosion sound on hit
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
        }

        private float EaseOutQuad(float x) => 1f - (1f - x) * (1f - x);

        private NPC FindClosestNPC(float maxDetectDistance)
        {
            NPC closestNPC = null;
            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            for (int k = 0; k < Main.maxNPCs; k++)
            {
                NPC target = Main.npc[k];
                if (target.CanBeChasedBy())
                {
                    float sqrDistanceToTarget = Vector2.DistanceSquared(Projectile.Center, target.Center);
                    if (sqrDistanceToTarget < sqrMaxDetectDistance)
                    {
                        sqrMaxDetectDistance = sqrDistanceToTarget;
                        closestNPC = target;
                    }
                }
            }

            return closestNPC;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int frameHeight = texture.Height / Main.projFrames[Projectile.type];
            int frameY = Projectile.frame * frameHeight;
            Rectangle sourceRectangle = new Rectangle(0, frameY, texture.Width, frameHeight);

            Vector2 origin = new Vector2(sourceRectangle.Width / 2f, sourceRectangle.Height / 2f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRectangle,
                lightColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false;
        }
    }
}
