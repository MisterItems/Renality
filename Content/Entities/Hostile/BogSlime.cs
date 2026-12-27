using System;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Renality.Content.Biomes.Bog;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Renality.Content.Dusts;
using Renality.Content.Items.Banners;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;

namespace Renality.Content.Entities.Hostile
{
    class BogSlime : ModNPC
    {
        private bool wasOnGround;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 2;
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 31;
            NPC.knockBackResist = 0.6f;
            NPC.value = Item.buyPrice(0, 0, 2, 0);
            NPC.alpha = 60;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            AnimationType = NPCID.BlueSlime;
            Banner = NPC.type;
            BannerItem = ModContent.ItemType<BogSlimeBanner>();
            SpawnModBiomes = new int[1] { ModContent.GetInstance<BogBiome>().Type };

            NPC.aiStyle = NPCAIStyleID.Slime;

            NPC.damage = 25;
            NPC.defense = 8;
            NPC.lifeMax = 85;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // Drop gel like normal slimes
            npcLoot.Add(ItemDropRule.Common(ItemID.Gel, chanceDenominator: 1, minimumDropped: 1, maximumDropped: 3));
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(
                    "A common slime found in the bogs. Will attempt to ooze you when provoked (or whenever it feels like it).")
            });
        }

        public override void AI()
        {
            // Normal slime AI damage adjustment
            NPC.damage = (NPC.velocity.Y == 0f || NPC.velocity.Length() < 3f) ? 0 : NPC.defDamage;

            // --- Detect landing ---
            bool onGround = NPC.velocity.Y == 0f || NPC.collideY;

            if (onGround && !wasOnGround) // just landed
            {
                LandImpact();
            }

            wasOnGround = onGround;
        }


        private void LandImpact()
        {
            // Sound
            SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -0.2f, Volume = 0.2f }, NPC.position);

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int explosionRadius = 124;
                int aoeDamage = (int)(NPC.damage * 0.75f);
                float aoeKnockback = 2f;

                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player = Main.player[i];
                    if (player.active && !player.dead)
                    {
                        float dist = Vector2.Distance(NPC.Center, player.Center);
                        if (dist <= explosionRadius)
                        {
                            int direction = player.Center.X > NPC.Center.X ? 1 : -1;
                            player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), aoeDamage, direction);
                        }
                    }
                }
            }

            // Dust ring
            int dustCount = 40;
            float ringRadius = 32f;
            for (int i = 0; i < dustCount; i++)
            {
                float angle = MathHelper.TwoPi * i / dustCount;
                Vector2 offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * ringRadius;

                Dust dust = Dust.NewDustPerfect(
                    NPC.Center + offset,
                    ModContent.DustType<BogSlimeDust>(),
                    offset.SafeNormalize(Vector2.Zero) * 3f,
                    100,
                    default,
                    1.5f
                );
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (hurtInfo.Damage > 0)
                target.AddBuff(197, 120, true); // Oozed debuff
        }
    }
}