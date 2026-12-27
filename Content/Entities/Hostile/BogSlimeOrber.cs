using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Renality.Content.Dusts;
using Renality.Content.Projectiles.Hostile;
using Terraria.GameContent.Bestiary;
using Terraria.Audio;

namespace Renality.Content.Entities.Hostile
{
    class BogSlimeOrber : ModNPC
    {
        private int frameIndex = 0;
        private int frameTimer = 0;

        private int lifeTimer = 0; // counts ticks alive

        // Animation order (frame indices start at 0)
        private readonly int[] frameOrder = { 0, 1, 2, 3, 4, 3, 2, 1, 0, 5, 6, 7, 8, 7, 6, 5 };

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 9;
        }

        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 48;
            NPC.damage = 0;
            NPC.defense = 5;
            NPC.lifeMax = 100;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1; // custom AI
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0f;
            NPC.netAlways = true;

            SpawnModBiomes = new int[] { ModContent.GetInstance<Biomes.Bog.BogBiome>().Type };
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement("A plate of ooze that takes the shape of a floating petri dish. Swiftly explodes after some time."),
            });
        }

        private bool hasExploded = false; // server sets this; synced to clients via ExtraAI

        public override void SendExtraAI(System.IO.BinaryWriter writer)
        {
            writer.Write(hasExploded);
        }

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            bool wasExploded = hasExploded;
            hasExploded = reader.ReadBoolean();

            // Fires exactly once on each client, the instant they learn the server exploded it
            if (hasExploded && !wasExploded)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath64 with { Pitch = 1.0f, Volume = 1f }, NPC.Center);
            }
        }

        private bool isApproaching = true; // starts true: accelerates toward player on spawn

        public override void AI()
        {
            lifeTimer++;

            Player target = Main.player[NPC.target];

            if (!target.active || target.dead)
            {
                NPC.TargetClosest(false);
                target = Main.player[NPC.target];
                if (!target.active || target.dead)
                {
                    NPC.velocity.Y -= 0.04f;
                    NPC.EncourageDespawn(10);
                    return;
                }
            }

            NPC.timeLeft = 1805; // prevent despawn while near boss/player

            // --- Approach / hold logic ---
            const float tileSize = 16f;
            float nearDistance = 10f * tileSize; // 160px — stop accelerating, start decelerating
            float farDistance = 15f * tileSize; // 240px — resume accelerating

            float acceleration = 0.08f; // px/tick^2 while closing in
            float deceleration = 0.18f; // px/tick^2 while holding position
            float maxSpeed = 6f;

            float distance = Vector2.Distance(NPC.Center, target.Center);

            if (isApproaching)
            {
                if (distance <= nearDistance)
                    isApproaching = false;
            }
            else
            {
                if (distance >= farDistance)
                    isApproaching = true;
            }

            if (isApproaching)
            {
                Vector2 direction = target.Center - NPC.Center;
                if (direction != Vector2.Zero)
                    direction.Normalize();

                NPC.velocity += direction * acceleration;

                if (NPC.velocity.Length() > maxSpeed)
                {
                    NPC.velocity.Normalize();
                    NPC.velocity *= maxSpeed;
                }
            }
            else
            {
                // decelerate smoothly down to exactly zero, not just asymptotically
                float speed = NPC.velocity.Length();
                if (speed > 0f)
                {
                    float newSpeed = Math.Max(speed - deceleration, 0f);
                    NPC.velocity = newSpeed > 0f ? NPC.velocity * (newSpeed / speed) : Vector2.Zero;
                }
            }

            NPC.rotation = 0f;
            NPC.spriteDirection = 1;

            if (lifeTimer >= 500 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                hasExploded = true;
                NPC.netUpdate = true; // make sure this state change goes out immediately

                if (Main.netMode == NetmodeID.SinglePlayer)
                    SoundEngine.PlaySound(SoundID.NPCDeath64 with { Pitch = 1.0f, Volume = 1f }, NPC.Center);

                int totalProjectiles;
                if (Main.masterMode)
                    totalProjectiles = 10;
                else if (Main.expertMode)
                    totalProjectiles = 8;
                else
                    totalProjectiles = 6;

                float spread = MathHelper.ToRadians(360f);

                for (int i = 0; i < totalProjectiles - 1; i++)
                {
                    float lerp = i / (float)(totalProjectiles - 2);
                    float angle = MathHelper.Lerp(-spread / 2f, spread / 2f, lerp);
                    Vector2 shootDir = -Vector2.UnitY;
                    Vector2 dir = shootDir.RotatedBy(angle);

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center,
                        dir,
                        ModContent.ProjectileType<BogGodPlip>(),
                        20,
                        2f,
                        Main.myPlayer
                    );
                }

                NPC.active = false; // despawn
            }
        }

        public override void FindFrame(int frameHeight)
        {
            frameTimer++;
            if (frameTimer >= 4)
            {
                frameTimer = 0;
                frameIndex++;
                if (frameIndex >= frameOrder.Length)
                    frameIndex = 0;
            }

            NPC.frame.Y = frameOrder[frameIndex] * frameHeight;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            float progress = MathHelper.Clamp(lifeTimer / 500f, 0f, 1f);

            // Blend from normal color to very red
            Color tintedColor = Color.Lerp(drawColor, Color.Red, progress);

            Texture2D texture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            Rectangle frame = NPC.frame;
            Vector2 origin = new Vector2(texture.Width / 2f, frame.Height / 2f);

            spriteBatch.Draw(texture, drawPos, frame, tintedColor, 0f, origin, 1f, SpriteEffects.None, 0f);

            return false; // skip default draw
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, ModContent.DustType<BogSlimeDust>(), Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2));
                }
            }
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return 0f;
        }
    }
}