using Microsoft.Xna.Framework;
using Renality.Content.Biomes.Bog;
using Renality.Content.Items.Banners;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Entities.Hostile
{
    class BogBouncer : ModNPC
    {
        // Frame pattern: 1, 2, 3, 2 (as 0-indexed: 0, 1, 2, 1), repeating
        private static readonly int[] framePattern = { 0, 1, 2, 1 };
        private int patternIndex;
        private int frameTimer;

        private int targetPlayerIndex = -1;
        private int aiTimer;
        private float rampStartSpeed;
        private Vector2 lastVelocity;

        private const float MaxSpeed = 3f;
        private const float BounceSpeed = 2f;
        private const float AccelTime = 180f;
        private const float TurnRate = 0.05f;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 3; // 3 stacked frames in the texture
        }

        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 26;

            NPC.damage = 20;
            NPC.defense = 2;
            NPC.lifeMax = 55;

            NPC.knockBackResist = 0.6f;
            NPC.value = Item.buyPrice(0, 0, 2, 0);

            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;

            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            Banner = NPC.type;
            BannerItem = ModContent.ItemType<BogBouncerBanner>();

            SpawnModBiomes = new int[1] { ModContent.GetInstance<BogBiome>().Type };
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player target = FindClosestPlayer(2000f);
            targetPlayerIndex = target?.whoAmI ?? -1;

            aiTimer = 0;
            rampStartSpeed = 0f;
            NPC.velocity = Vector2.Zero;
            lastVelocity = Vector2.Zero;
        }

        public override void AI()
        {
            Player target = GetAssignedTarget();

            if (target == null)
            {
                target = FindClosestPlayer(2000f);
                targetPlayerIndex = target?.whoAmI ?? -1;
            }

            if (target == null)
                return;

            Vector2 toTarget = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);

            // Look ahead one frame - only genuine full solid blocks count, platforms/half-blocks
            // are ignored via acceptTopSurfaces: false.
            Vector2 projectedPosition = NPC.position + NPC.velocity;
            bool hitSolidBlock = NPC.velocity != Vector2.Zero &&
                                 Collision.SolidCollision(projectedPosition, NPC.width, NPC.height, false);

            if (hitSolidBlock)
            {
                // Clean, exact 180-degree reversal of our own authoritative velocity - no
                // engine-side sliding/adjustment involved, since tile collision is disabled.
                NPC.velocity = -NPC.velocity * BounceSpeed;

                aiTimer = 0;
                rampStartSpeed = BounceSpeed;
            }
            else
            {
                if (aiTimer < AccelTime)
                    aiTimer++;

                float currentSpeed = MathHelper.Lerp(rampStartSpeed, MaxSpeed, aiTimer / AccelTime);

                if (NPC.velocity == Vector2.Zero)
                {
                    NPC.velocity = toTarget * currentSpeed;
                }
                else
                {
                    Vector2 currentDir = NPC.velocity.SafeNormalize(toTarget);
                    Vector2 newDir = Vector2.Lerp(currentDir, toTarget, TurnRate).SafeNormalize(toTarget);
                    NPC.velocity = newDir * currentSpeed;
                }
            }

            NPC.spriteDirection = 1; // fixed orientation - no left/right flip
        }

        public override void FindFrame(int frameHeight)
        {
            frameTimer++;

            if (frameTimer >= 4)
            {
                frameTimer = 0;
                patternIndex = (patternIndex + 1) % framePattern.Length;
            }

            int frameIndex = framePattern[patternIndex];
            NPC.frame.Y = frameIndex * frameHeight;
        }

        private Player FindClosestPlayer(float maxDetectDistance)
        {
            Player closest = null;
            float sqrMaxDist = maxDetectDistance * maxDetectDistance;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active && !player.dead)
                {
                    float sqrDist = Vector2.DistanceSquared(player.Center, NPC.Center);
                    if (sqrDist < sqrMaxDist)
                    {
                        sqrMaxDist = sqrDist;
                        closest = player;
                    }
                }
            }

            return closest;
        }

        private Player GetAssignedTarget()
        {
            if (targetPlayerIndex < 0 || targetPlayerIndex >= Main.maxPlayers)
                return null;

            Player p = Main.player[targetPlayerIndex];
            if (p.active && !p.dead)
                return p;

            return null;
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
                    "A slime that has learned how to fly, but not very well. Tries to go after you but always ends up hitting a wall.")
            });
        }
    }
}