using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Items.Weapons.Melee;
using Renality.Content.Items.Weapons.Ranger;
using Renality.Content.Items.Weapons.Magic;
using Renality.Content.Items.Weapons.Summoner;
using Renality.Content.Tiles;
using Renality.Content.Items.FurnitureItems;
using Renality.Content.Dusts;
using Renality.Content.Projectiles.Hostile;
using Terraria.Audio;
using System.Reflection.Metadata;
using Renality.Content.Biomes.Bog;
using Renality.Content.Entities.Hostile;
using Renality.Content.Items.TreasureBags;
using Renality.Content.Items.Materials;

namespace Renality.Content.Entities.Bosses.BogGod
{
    [AutoloadBossHead]
    public class BogGod : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = 166;
            NPC.height = 122;
            NPC.damage = 35;
            NPC.defense = 20;
            NPC.lifeMax = 9000;

            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath64;
            NPC.value = Item.buyPrice(0, 20, 0, 0);
            NPC.knockBackResist = 0f;

            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.npcSlots = 10f;

            // +25% max health for every player beyond the first
            int activePlayers = 0;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (Main.player[i].active)
                    activePlayers++;
            }

            if (activePlayers < 1) activePlayers = 1;

            NPC.lifeMax = (int)(NPC.lifeMax * (1f + 0.25f * (activePlayers - 1)));

            Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/DreadnautilusFanmadeBossTheme");

            SpawnModBiomes = new int[] { ModContent.GetInstance<Biomes.Bog.BogBiome>().Type };
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 9;
            NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[0]);
            writer.Write(NPC.localAI[1]);
            writer.Write(NPC.localAI[2]);
            writer.Write(NPC.localAI[3]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            NPC.localAI[2] = reader.ReadSingle();
            NPC.localAI[3] = reader.ReadSingle();
        }

        public override void FindFrame(int frameHeight)
        {
            int phase = (int)NPC.localAI[0];
            int timer = (int)NPC.localAI[1];

            if (phase == 1) // Rising
            {
                NPC.frame.Y = 2 * frameHeight; // frame 3 (jumping)
            }
            else if (phase == 2) // Falling (slam)
            {
                if (timer < 6) // first 0.1s (6 ticks @ 60fps)
                {
                    int frameIndex = 3 + (timer / 2); // 4→5→6
                    NPC.frame.Y = frameIndex * frameHeight;
                }
                else
                {
                    NPC.frame.Y = 5 * frameHeight; // hold on frame 6
                }
            }
            else // Idle
            {
                int idleFrame = (int)((Main.GameUpdateCount / 20) % 2); // frames 1–2
                NPC.frame.Y = idleFrame * frameHeight;
            }
        }


        public override void AI()
        {
            Player target = Main.player[NPC.target];

            bool inBogBiome = target.InModBiome<Biomes.Bog.BogBiome>();

            bool expertMode = Main.expertMode;
            bool masterMode = Main.masterMode;

            bool twoThirdsHealth = NPC.life <= 2 * NPC.lifeMax / 3;
            bool oneThirdsHealth = NPC.life <= NPC.lifeMax / 3;

            float lowerHealthHastenMult = 1f - (twoThirdsHealth ? 0.25f : 0f) - (oneThirdsHealth ? 0.25f : 0f);
            int lowerHealthHastenAdd = (twoThirdsHealth ? 1 : 0) + (oneThirdsHealth ? 1 : 0);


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

            NPC.timeLeft = 18000;


            // NPC.localAI[0] is the current phase
            // NPC.localAI[1] is the timer per phase
            // NPC.localAI[2] is the attack cycle counter
            // NPC.localAI[3] is attack specific variable

            // 0 : attack selector (pause)
            // 1 : slam attack (rise)
            // 2 : slam attack (fall)
            // 3 : spray attack
            // 4 : bouncy glob attack
            // 5 : homing shard shotgun
            // 6 : orber spawn


            NPC.localAI[1]++; // timer


            // attack selector phase & going down to ground
            if (NPC.localAI[0] == 0)
            {
                float windupTime = 90f * lowerHealthHastenMult;
                float slamTime = 40f * lowerHealthHastenMult;

                if (NPC.localAI[1] < windupTime)
                {
                    NPC.velocity = Vector2.Zero;
                    NPC.ai[0] = NPC.Center.X;
                    NPC.ai[1] = NPC.Center.Y;
                }
                else
                {
                    float slamProgress = (NPC.localAI[1] - windupTime) / slamTime;
                    slamProgress = MathHelper.Clamp(slamProgress, 0f, 1f);

                    int startTileX = (int)(NPC.Center.X / 16f);
                    int startTileY = (int)(NPC.Center.Y / 16f);

                    int groundY = startTileY;

                    for (int y = startTileY; y < Main.maxTilesY - 10; y++)
                    {
                        if (Main.tile[startTileX, y].HasUnactuatedTile &&
                            Main.tileSolid[Main.tile[startTileX, y].TileType])
                        {
                            float tileWorldY = y * 16f;
                            if (tileWorldY >= target.Center.Y)
                            {
                                groundY = y;
                                break;
                            }
                        }
                    }

                    Vector2 endPos = new Vector2(NPC.Center.X, groundY * 16f - NPC.height / 2f - 8);
                    Vector2 startPos = NPC.Center;

                    NPC.Center = Vector2.Lerp(startPos, endPos, slamProgress);

                    if ((NPC.localAI[1] - windupTime) >= slamTime || Vector2.Distance(NPC.Center, endPos) < 4f)
                    {
                        NPC.Center = endPos;
                        NPC.velocity = Vector2.Zero;

                        SoundEngine.PlaySound(SoundID.Item167 with { Pitch = 0.0f, Volume = 1.5f }, NPC.Center);
                        SoundEngine.PlaySound(SoundID.Item155 with { Pitch = 0.0f, Volume = 1f }, NPC.Center);

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            for (int i = 0; i < 20; i++)
                                Dust.NewDust(NPC.position, NPC.width, NPC.height, ModContent.DustType<BogSlimeDust>(),
                                    Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(-2, 0));
                        }

                        // --- Phase switching logic ---
                        NPC.localAI[1] = 0;
                        PickAttack(twoThirdsHealth, oneThirdsHealth); // now also sets NPC.netUpdate internally
                    }
                }
            }
            // slam attack (rise)
            else if (NPC.localAI[0] == 1)
            {
                float waitTime = NPC.localAI[3] > 0 ? 30f : 0f;
                float riseTime = (masterMode ? 30f : 45f) / (inBogBiome ? 1f : 3f);

                if (NPC.localAI[1] < waitTime)
                {
                    NPC.velocity = Vector2.Zero;
                    return;
                }

                float riseTimer = NPC.localAI[1] - waitTime;

                Vector2 targetPos = target.Center + new Vector2(0f, -25 * 16f);

                Vector2 move = targetPos - NPC.Center;
                float speed = move.Length() / (riseTime - riseTimer + 1f);

                float speedCap = masterMode ? 25f : 14f;
                if (speed > speedCap) speed = speedCap;

                move.Normalize();
                move *= speed;
                NPC.velocity = move;

                if (riseTimer >= riseTime)
                {
                    NPC.localAI[0] = 2;
                    NPC.localAI[1] = 0;
                    NPC.netUpdate = true; // already existed here

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        NPC.ai[0] = target.Center.X;
                        NPC.ai[1] = target.Center.Y;
                        NPC.ai[2] = NPC.Center.X;
                        NPC.ai[3] = NPC.Center.Y;
                    }
                }
            }
            // slam attack (fall)
            else if (NPC.localAI[0] == 2)
            {
                float slamTime = 20f / (inBogBiome ? 1f : 3f);
                Vector2 startPos = new Vector2(NPC.ai[2], NPC.ai[3]);

                int startTileX = (int)(NPC.ai[2] / 16f);
                int startTileY = (int)(NPC.ai[3] / 16f);

                int groundY = startTileY;

                for (int y = startTileY; y < Main.maxTilesY - 10; y++)
                {
                    if (Main.tile[startTileX, y].HasUnactuatedTile && Main.tileSolid[Main.tile[startTileX, y].TileType])
                    {
                        float tileWorldY = y * 16f;
                        if (tileWorldY >= target.Center.Y)
                        {
                            groundY = y;
                            break;
                        }
                    }
                }

                Vector2 endPos = new Vector2(NPC.ai[2], groundY * 16f - NPC.height / 2f + 5);

                float progress = NPC.localAI[1] / slamTime;
                progress = MathHelper.Clamp(progress, 0f, 1f);

                NPC.Center = Vector2.Lerp(startPos, endPos, progress);

                if (NPC.localAI[1] >= slamTime || Vector2.Distance(NPC.Center, endPos) < 4f)
                {
                    NPC.Center = endPos;
                    NPC.ai[0] = endPos.X;
                    NPC.ai[1] = endPos.Y;

                    SoundEngine.PlaySound(SoundID.Item167 with { Pitch = 0.0f, Volume = 1.5f }, NPC.Center);
                    SoundEngine.PlaySound(SoundID.Item155 with { Pitch = 0.0f, Volume = 1f }, NPC.Center);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, ModContent.DustType<BogSlimeDust>(),
                                Main.rand.NextFloat(-6, 6), Main.rand.NextFloat(-3, 0));

                        int totalProjectiles;
                        if (masterMode)
                            totalProjectiles = 10;
                        else if (expertMode)
                            totalProjectiles = 8;
                        else
                            totalProjectiles = 6;

                        float spread = MathHelper.ToRadians(masterMode ? 180f : 155f);

                        for (int i = 0; i < totalProjectiles - 1; i++)
                        {
                            float lerp = i / (float)(totalProjectiles - 2);
                            float angle = MathHelper.Lerp(-spread / 2f, spread / 2f, lerp);
                            Vector2 shootDir = -Vector2.UnitY;
                            Vector2 dir = shootDir.RotatedBy(angle) * (masterMode ? 10f : 7f);

                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(),
                                NPC.Center,
                                dir,
                                ModContent.ProjectileType<BogGodBlob>(),
                                20,
                                2f,
                                Main.myPlayer
                            );
                        }
                    }


                    NPC.localAI[1] = 0;
                    int attackAmount = 4 - lowerHealthHastenAdd;

                    if (NPC.localAI[3] >= attackAmount)
                        NPC.localAI[0] = 0;
                    else
                    {
                        NPC.localAI[0] = 1;
                        NPC.localAI[3]++;
                    }

                    NPC.netUpdate = true; // SYNC FIX: this transition (fall -> pause or fall -> rise again) never synced before
                }
            }
            // spray attack
            else if (NPC.localAI[0] == 3)
            {
                Player closest = Main.player[NPC.target];

                if (!closest.active || closest.dead)
                {
                    NPC.TargetClosest(false);
                    closest = Main.player[NPC.target];
                    if (!closest.active || closest.dead)
                    {
                        NPC.velocity.Y -= 0.04f;
                        NPC.EncourageDespawn(10);
                        return;
                    }
                }

                Vector2 targetPos = closest.Center + new Vector2(0f, -30 * 16f);
                float approachTime = 120f;
                float progress = MathHelper.Clamp(NPC.localAI[1] / approachTime, 0f, 1f);

                if (progress < 1f)
                {
                    NPC.Center = Vector2.Lerp(NPC.Center, targetPos, 0.05f);
                }
                else
                {
                    Vector2 move = targetPos - NPC.Center;
                    float speed = 8f;
                    if (move.Length() > speed)
                    {
                        move.Normalize();
                        move *= speed;
                    }

                    NPC.velocity = move;
                }

                // --- Attack timing ---
                float interval = 135f;
                if (expertMode)
                    interval = 105f;
                if (masterMode)
                    interval = 80f;

                interval *= lowerHealthHastenMult / (inBogBiome ? 1f : 3f);

                if (NPC.localAI[1] % (int)interval == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item155 with { Pitch = 0.5f, Volume = 1f }, NPC.Center);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int totalProjectiles;
                        if (masterMode)
                            totalProjectiles = 24;
                        else if (expertMode)
                            totalProjectiles = 18;
                        else
                            totalProjectiles = 14;

                        float minX = -20f;
                        float maxX = 20f;

                        for (int i = 0; i < totalProjectiles; i++)
                        {
                            float lerp = i / (float)(totalProjectiles - 1);
                            float velocityX = MathHelper.Lerp(minX, maxX, lerp);

                            Vector2 dir = new Vector2(velocityX, 0f);

                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(),
                                NPC.Center,
                                dir,
                                ModContent.ProjectileType<BogGodPlop>(),
                                25,
                                2f,
                                Main.myPlayer
                            );
                        }

                        for (int i = 0; i < totalProjectiles; i++)
                        {
                            float lerp = i / (float)(totalProjectiles - 1);
                            float velocityX = MathHelper.Lerp(minX / 6, maxX / 6, lerp);

                            Vector2 dir = new Vector2(velocityX, 0f);

                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(),
                                NPC.Center,
                                dir,
                                ModContent.ProjectileType<BogGodPlop>(),
                                25,
                                2f,
                                Main.myPlayer
                            );
                        }
                    }
                }

                // --- End condition ---
                float attackDuration = 600f * lowerHealthHastenMult;
                if (NPC.localAI[1] >= attackDuration)
                {
                    NPC.localAI[0] = 0;
                    NPC.localAI[1] = 0;
                    NPC.netUpdate = true; // SYNC FIX: spray -> pause transition never synced before
                }
            }
            // bouncy glob attack
            // NPC.ai[0] = anchor X, NPC.ai[1] = anchor/landing Y (set once in PickAttack, when selected)
            // NPC.ai[2] = sub-phase: 0 = initial wait, 1 = rising, 2 = falling, 3 = cooldown between bounces
            // NPC.localAI[3] = number of bounces completed so far
            else if (NPC.localAI[0] == 4)
            {
                float initialWaitTime = 30f;
                float riseTime = (masterMode ? 20f : 30f) / (inBogBiome ? 1f : 3f);
                float fallTime = 20f / (inBogBiome ? 1f : 3f);
                float cooldownTime = (masterMode ? 20f : 30f);
                int totalBounces = 3;
                float bounceHeight = 18 * 16f;

                Vector2 anchorPos = new Vector2(NPC.ai[0], NPC.ai[1]);
                Vector2 peakPos = anchorPos - new Vector2(0f, bounceHeight);
                int bounceSubPhase = (int)NPC.ai[2];

                if (bounceSubPhase == 0) // Initial wait before the first bounce
                {
                    NPC.velocity = Vector2.Zero;
                    NPC.Center = anchorPos;

                    if (NPC.localAI[1] >= initialWaitTime)
                    {
                        NPC.ai[2] = 1;
                        NPC.localAI[1] = 0;
                        NPC.netUpdate = true; // SYNC FIX
                    }
                }
                else if (bounceSubPhase == 1) // Rising
                {
                    float progress = MathHelper.Clamp(NPC.localAI[1] / riseTime, 0f, 1f);
                    NPC.Center = Vector2.Lerp(anchorPos, peakPos, progress);

                    if (NPC.localAI[1] >= riseTime)
                    {
                        NPC.Center = peakPos;
                        NPC.ai[2] = 2;
                        NPC.localAI[1] = 0;
                        NPC.netUpdate = true; // SYNC FIX
                    }
                }
                else if (bounceSubPhase == 2) // Falling
                {
                    float progress = MathHelper.Clamp(NPC.localAI[1] / fallTime, 0f, 1f);
                    NPC.Center = Vector2.Lerp(peakPos, anchorPos, progress);

                    if (NPC.localAI[1] >= fallTime || Vector2.Distance(NPC.Center, anchorPos) < 4f)
                    {
                        NPC.Center = anchorPos;
                        NPC.velocity = Vector2.Zero;

                        SoundEngine.PlaySound(SoundID.Item167 with { Pitch = 0.0f, Volume = 1.5f }, NPC.Center);
                        SoundEngine.PlaySound(SoundID.Item155 with { Pitch = -0.5f, Volume = 1f }, NPC.Center);

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            for (int i = 0; i < 20; i++)
                                Dust.NewDust(NPC.position, NPC.width, NPC.height, ModContent.DustType<BogSlimeDust>(),
                                    Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(-2, 0));

                            float[] baseAnglesDeg = { 157.5f, 112.5f, 67.5f, 22.5f };
                            float globSpeed = masterMode ? 15f : (expertMode ? 13f : 11f);

                            foreach (float baseAngleDeg in baseAnglesDeg)
                            {
                                float jitteredDeg = baseAngleDeg + Main.rand.NextFloat(-20f, 20f);
                                float angleRad = MathHelper.ToRadians(jitteredDeg);

                                Vector2 dir = new Vector2(
                                    (float)Math.Cos(angleRad),
                                    -(float)Math.Sin(angleRad)
                                ) * globSpeed;

                                Projectile.NewProjectile(
                                    NPC.GetSource_FromAI(),
                                    NPC.Center,
                                    dir,
                                    ModContent.ProjectileType<BogGodGlob>(),
                                    15,
                                    2f,
                                    Main.myPlayer
                                );
                            }
                        }

                        NPC.localAI[3]++;

                        if (NPC.localAI[3] >= totalBounces)
                        {
                            NPC.localAI[0] = 0;
                            NPC.localAI[1] = 0;
                            NPC.localAI[3] = 0;
                        }
                        else
                        {
                            NPC.ai[2] = 3;
                            NPC.localAI[1] = 0;
                        }

                        NPC.netUpdate = true; // SYNC FIX: both branches above (attack end or cooldown) never synced before
                    }
                }
                else // bounceSubPhase == 3, cooldown between bounces
                {
                    NPC.velocity = Vector2.Zero;

                    if (NPC.localAI[1] >= cooldownTime)
                    {
                        NPC.ai[2] = 1;
                        NPC.localAI[1] = 0;
                        NPC.netUpdate = true; // SYNC FIX
                    }
                }
            }

            // homing shard shotgun
            else if (NPC.localAI[0] == 5)
            {
                NPC.localAI[3]++;

                int shardInterval = (int)(60 * lowerHealthHastenMult / (inBogBiome ? 1f : 3f));
                int totalShards;
                float minSpeed, maxSpeed;

                if (masterMode)
                {
                    totalShards = 9;
                    minSpeed = 18f;
                    maxSpeed = 22f;
                }
                else if (expertMode)
                {
                    totalShards = 6;
                    minSpeed = 13f;
                    maxSpeed = 17f;
                }
                else
                {
                    totalShards = 3;
                    minSpeed = 8f;
                    maxSpeed = 12f;
                }


                if (NPC.localAI[3] >= shardInterval)
                {
                    NPC.localAI[3] = 0;
                    SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.0f, Volume = 1.5f }, NPC.Center);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        for (int i = 0; i < Main.maxPlayers; i++)
                        {
                            Player player = Main.player[i];
                            if (player.active && !player.dead)
                            {
                                Vector2 baseDir = player.Center - NPC.Center;
                                baseDir.Normalize();

                                for (int j = 0; j < totalShards; j++)
                                {
                                    float randomAngle = MathHelper.ToRadians(Main.rand.NextFloat(-20f, 20f));
                                    float speed = Main.rand.NextFloat(minSpeed, maxSpeed);

                                    Vector2 dir = baseDir.RotatedBy(randomAngle) * speed;

                                    Projectile.NewProjectile(
                                        NPC.GetSource_FromAI(),
                                        NPC.Center,
                                        dir,
                                        ModContent.ProjectileType<BogGodShard>(),
                                        15,
                                        2f,
                                        Main.myPlayer,
                                        player.whoAmI
                                    );
                                }
                            }
                        }
                    }
                }

                if (NPC.localAI[1] >= 60)
                {
                    NPC.localAI[0] = 0;
                    NPC.localAI[3] = 0;
                    NPC.netUpdate = true; // SYNC FIX: shard -> pause transition never synced before
                }
            }
            // orber spawn
            else if (NPC.localAI[0] == 6)
            {
                NPC.localAI[3]++;

                int orberInterval = (masterMode ? 20 : 30) / (inBogBiome ? 1 : 3);
                int orberSpawnDuration = 300;

                if (NPC.localAI[3] > orberInterval)
                {
                    NPC.localAI[3] = 0;
                    SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.0f, Volume = 2f }, NPC.Center);


                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        NPC.ai[0]++; // running counter used to give each spawned orber a stable, synced ID
                        int newOrber = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y,
                            ModContent.NPCType<BogSlimeOrber>());
                        if (newOrber >= 0 && newOrber < Main.maxNPCs)
                            Main.npc[newOrber].ai[1] = NPC.ai[0];

                        if (masterMode)
                        {
                            NPC.ai[0]++;
                            int secondOrber = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y,
                                ModContent.NPCType<BogSlimeOrber>());
                            if (secondOrber >= 0 && secondOrber < Main.maxNPCs)
                                Main.npc[secondOrber].ai[1] = NPC.ai[0];
                        }

                        NPC.netUpdate = true;
                    }
                }

                if (NPC.localAI[1] >= orberSpawnDuration)
                {
                    NPC.localAI[0] = 0;
                    NPC.localAI[3] = 0;
                    NPC.netUpdate = true;
                }
            }
        }


        private void PickAttack(bool twoThirdsHealth, bool oneThirdsHealth)
        {
            NPC.localAI[2]++;
            NPC.localAI[3] = 0;

            if (!twoThirdsHealth)
            {
                if (NPC.localAI[2] == 1)
                {
                    NPC.localAI[0] = 1;
                }
                else if (NPC.localAI[2] == 2)
                {
                    NPC.localAI[0] = 3;
                }
                else
                {
                    NPC.localAI[0] = 4;

                    NPC.localAI[2] = 0;
                }
            }
            else if (!oneThirdsHealth)
            {
                if (NPC.localAI[2] == 1)
                {
                    NPC.localAI[0] = 1;
                }
                else if (NPC.localAI[2] == 2)
                {
                    NPC.localAI[0] = 3;
                }
                else if (NPC.localAI[2] == 3)
                {
                    NPC.localAI[0] = 4;
                }
                else if (NPC.localAI[2] == 4)
                {
                    NPC.localAI[0] = 5;
                }
                else
                {
                    NPC.localAI[0] = 6;

                    NPC.localAI[2] = 0;
                }
            }
            else
            {
                if (NPC.localAI[2] == 1)
                    NPC.localAI[0] = 1;
                else if (NPC.localAI[2] == 2)
                    NPC.localAI[0] = 3;
                else if (NPC.localAI[2] == 3)
                    NPC.localAI[0] = 5;
                else if (NPC.localAI[2] == 4)
                    NPC.localAI[0] = 4;
                else if (NPC.localAI[2] == 5)
                    NPC.localAI[0] = 5;
                else
                {
                    NPC.localAI[0] = 6;

                    NPC.localAI[2] = 0;
                }
            }

            if (NPC.localAI[0] == 4)
            {
                NPC.ai[0] = NPC.Center.X;
                NPC.ai[1] = NPC.Center.Y;
                NPC.ai[2] = 0;
                NPC.localAI[3] = 0;
            }

            NPC.netUpdate = true; // SYNC FIX: every attack selection (the most important transition of all) never synced before
        }


        [Obsolete("BossLoot is deprecated. Use ModifyNPCLoot instead.")]
        public override void BossLoot(ref string name, ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // 4 is 1/4
            // 1 is 1/1
            // 30 is 1/30 etc. etc.

            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<BogGodTreasureBag>()));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<BogGodRelicItem>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BogGodTrophyItem>(), 10, 1, 1));

            LeadingConditionRule notExpertRule = new LeadingConditionRule(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<GelrendSplitter>(), 3, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<OozeGatlingGun>(), 3, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<RottenScrew>(), 3, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<BogusStaff>(), 3, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Soghip>(), 3, 1, 1));

            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<GloomiteOreItem>(), 1, 35, 65));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<DenseOoze>(), 1, 30, 40));

            npcLoot.Add(notExpertRule);
            //if (!Main.expertMode)
            //{
            //    npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GelrendSplitter>(), 3, 1, 1));
            //    npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OozeGatlingGun>(), 3, 1, 1));
            //    npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RottenScrew>(), 3, 1, 1));
            //    npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BogusStaff>(), 3, 1, 1));
            //    npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Soghip>(), 3, 1, 1));

            //    npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GloomiteOreItem>(), 1, 35, 65));
            //}
        }

        // public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        // {
        //     bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        //     {
        //         new FlavorTextBestiaryInfoElement(
        //             "A phenomenon just like the king and queen. This mass of Bog Slimes self-proclaimed itself to be a God of the Bog, not like it means much, since you just beat them to death."),
        //     });
        // }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                ModContent.GetInstance<BogBiome>().ModBiomeBestiaryInfoElement,
                new FlavorTextBestiaryInfoElement(
                    "A phenomenon just like the king and queen. This mass of Bog Slimes self-proclaimed itself to be a God of the Bog, not like it means much, since you just beat them to death.")
            });
        }

        public override void OnKill()
        {
            // This sets downedMinionBoss to true, and if it was false before, it initiates a lantern night
            NPC.SetEventFlagCleared(ref DownedBossSystem.downedBogGod, -1);

            // Since this hook is only ran in singleplayer and serverside, we would have to sync it manually.
            // Thankfully, vanilla sends the MessageID.WorldData packet if a BOSS was killed automatically, shortly after this hook is ran

            // If your NPC is not a boss and you need to sync the world (which includes ModSystem, check DownedBossSystem), use this code:

            //if (Main.netMode == NetmodeID.Server) 
            //{
            //	NetMessage.SendData(MessageID.WorldData);
            //}
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D engineTexture =
                ModContent.Request<Texture2D>("Renality/Content/Entities/Bosses/BogGod/BogGodEngine").Value;
            Vector2 engineOrigin = new Vector2(engineTexture.Width / 2f, engineTexture.Height / 2f);

            Vector2 engineOffset = new Vector2(0f, 16f);

            if (NPC.localAI[0] == 2) // Recovery phase
            {
                // Engine sinks deeper into the bog, no wiggle
                engineOffset = new Vector2(0f, 24f); // push it down (adjust as needed)
            }
            else
            {
                // --- Wiggle effect ---
                float wiggleTime = Main.GameUpdateCount * 0.08f; // time factor
                float offsetX = (float)Math.Sin(wiggleTime) * 6f; // wiggle side to side
                float offsetY = (float)Math.Cos(wiggleTime * 1.3f) * 4f; // slight up/down wobble

                engineOffset = new Vector2(offsetX, offsetY);
            }

            Vector2 enginePosition = (NPC.Center - screenPos) + engineOffset;

            // Draw engine first (behind)
            spriteBatch.Draw(engineTexture, enginePosition, null, Color.White, 0f, engineOrigin, 0.9f,
                SpriteEffects.None, 0f);

            // --- Draw boss body ---
            Texture2D npcTexture = TextureAssets.Npc[NPC.type].Value;
            Vector2 npcOrigin =
                new Vector2(npcTexture.Width / 2f, npcTexture.Height / Main.npcFrameCount[NPC.type] / 2f);
            Vector2 npcPosition = NPC.Center - screenPos;

            Color bodyColor = Color.White * 0.9f;

            spriteBatch.Draw(npcTexture, npcPosition, NPC.frame, bodyColor, NPC.rotation, npcOrigin, 1.2f,
                SpriteEffects.None, 0f);

            return false;
        }
    }
}