using System;
using System.Collections.Generic;
using Terraria.ID;
using Terraria;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Renality.Content.Tiles.Herbs;
using Renality.Content.Tiles.BogWoodTiles;
using Renality.Content.Walls;
using Renality.Content.Tiles;
using Microsoft.Xna.Framework;
using Renality.Content.Items.Weapons.Melee;
using Renality.Content.Items.Weapons.Magic;
using Renality.Content.Items.Weapons.Ranger;
using Renality.Content.Items.BogWoodItems;

namespace Renality.Content.ModWorldGen
{
    public class BogWorldGen : ModSystem
    {
        public static int bogTileStartX = int.MaxValue;
        public static int bogTileEndX = int.MinValue;

        // Every tile position where OUR bog trees planted a Trees-type (ID 5) tile. Both our
        // bog trees and vanilla's Mahogany trees share the same universal TileID.Trees, so this
        // is how the cleanup pass tells "ours" apart from a stray tree grown by the vanilla
        // "Jungle Trees" pass (which runs much later than our grass conversion).
        public static readonly HashSet<Point> bogTreeTiles = new HashSet<Point>();

        public static LocalizedText BogBiomePassMessage { get; private set; }
        public static LocalizedText BogTallGrassPassMessage { get; private set; }
        public static LocalizedText BogCleanupPassMessage { get; private set; }
        public static LocalizedText BogVinesPassMessage { get; private set; }
        public static LocalizedText BogLootChestsPassMessage { get; private set; }
        public static LocalizedText BogOresPassMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            BogBiomePassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BogBiomePassMessage)}"));
            BogTallGrassPassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BogTallGrassPassMessage)}"));
            BogCleanupPassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BogCleanupPassMessage)}"));
            BogVinesPassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BogVinesPassMessage)}"));
            BogLootChestsPassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BogLootChestsPassMessage)}"));
            BogOresPassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BogOresPassMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int dirtIndex = tasks.FindIndex(g => g.Name.Equals("Dirt Rock Wall Runner"));
            if (dirtIndex != -1)
            {
                tasks.Insert(dirtIndex + 1, new BogGenPass("Bog Biome", 100f));
                tasks.Insert(dirtIndex + 2, new BogOresGenPass("Bog Shinies", 100f));
            }

            int vinesIndex = tasks.FindIndex(g => g.Name.Equals("Vines"));
            if (vinesIndex != -1)
            {
                tasks.Insert(vinesIndex + 1, new BogTallGrassGenPass("Bog Tall Grass", 100f));
                tasks.Insert(vinesIndex + 2, new BogVinesGenPass("Bog Vines", 100f));
            }

            int endIndex = tasks.FindIndex(g => g.Name.Equals("Remove Broken Traps"));
            if (endIndex != -1)
                tasks.Insert(endIndex + 1, new BogCleanupGenPass("Bog Cleanup", 100f));

            int chestIndex = tasks.FindIndex(g => g.Name.Equals("Water Chests"));
            if (chestIndex != -1)
                tasks.Insert(chestIndex + 1, new BogLootChestsGenPass("Bog Loot being placed", 100f));
        }

        // Small helper so we never touch out-of-bounds tiles.
        public static bool InWorld(int x, int y, int pad = 1) =>
            x >= pad && x < Main.maxTilesX - pad && y >= pad && y < Main.maxTilesY - pad;
    }

    public class BogOresGenPass : GenPass
    {
        public BogOresGenPass(string name, float loadWeight) : base(name, loadWeight)
        {
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BogWorldGen.BogOresPassMessage.Value;

            int width = Main.maxTilesX;
            int height = Main.maxTilesY;
            int startY = (int)(height * 0.66f);
            int endY = height - 240;

            if (BogWorldGen.bogTileStartX == int.MaxValue || BogWorldGen.bogTileEndX == int.MinValue)
                return; // biome not found, bail safely

            for (int x = BogWorldGen.bogTileStartX; x <= BogWorldGen.bogTileEndX; x++)
            {
                // Cheap guard: no GetTileSafely unless coordinates valid
                if (!BogWorldGen.InWorld(x, startY, 1)) continue;

                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y, 1)) continue;

                    if (WorldGen.genRand.NextBool(850))
                    {
                        Tile tile = Main.tile[x, y];
                        if (tile.HasTile && (tile.TileType == TileID.Mud || tile.TileType == ModContent.TileType<BogGrassTile>()))
                        {
                            WorldGen.OreRunner(x, y, WorldGen.genRand.Next(4, 7), WorldGen.genRand.Next(8, 13),
                                (ushort)ModContent.TileType<GloomiteOre>());
                        }
                    }
                }
            }
        }
    }

    public class BogLootChestsGenPass : GenPass
    {
        public BogLootChestsGenPass(string name, float loadWeight) : base(name, loadWeight)
        {
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BogWorldGen.BogLootChestsPassMessage.Value;

            int width = Main.maxTilesX;
            int height = Main.maxTilesY;
            int startY = (int)(height * 0.66f);
            int endY = height - 240;

            if (BogWorldGen.bogTileStartX == int.MaxValue || BogWorldGen.bogTileEndX == int.MinValue)
                return;

            for (int x = BogWorldGen.bogTileStartX + 4; x < BogWorldGen.bogTileEndX - 4; x += 16)
            {
                for (int y = startY; y < endY - 5; y += 16)
                {
                    Tile t = Main.tile[x, y];
                    if (t.TileType != ModContent.TileType<BogGrassTile>() && t.TileType != TileID.Mud)
                        continue;

                    if (!WorldGen.genRand.NextBool(60))
                        continue;

                    // Cabin dimensions
                    int cabinWidth = WorldGen.genRand.Next(6, 9);
                    int cabinHeight = WorldGen.genRand.Next(7, 9);
                    int left = x - cabinWidth / 2;
                    int top = y;
                    int roofHeight = cabinWidth / 2;

                    // Clamp to world bounds (prevent stack issues from safety calls)
                    if (!BogWorldGen.InWorld(left, top - roofHeight, 10)) continue;
                    if (!BogWorldGen.InWorld(left + cabinWidth - 1, top + cabinHeight - 1, 10)) continue;

                    // Bounding box for overlap/protection
                    Rectangle cabinBounds = new Rectangle(left, top - roofHeight, cabinWidth, cabinHeight + roofHeight);

                    // Skip if overlapping a protected structure (temple, marble, etc.)
                    if (!GenVars.structures.CanPlace(cabinBounds))
                        continue;

                    ushort wallType = (ushort)ModContent.WallType<BogBrickWall>();
                    ushort tileType = (ushort)ModContent.TileType<BogBrick>();

                    // Body
                    for (int cx = left; cx < left + cabinWidth; cx++)
                    {
                        for (int cy = top; cy < top + cabinHeight; cy++)
                        {
                            if (!BogWorldGen.InWorld(cx, cy, 1)) continue;

                            bool isEdge = cx == left || cx == left + cabinWidth - 1 || cy == top + cabinHeight - 1;

                            Tile tile = Main.tile[cx, cy];
                            tile.ClearTile();

                            if (isEdge)
                            {
                                tile.HasTile = true;
                                tile.TileType = tileType;
                            }
                            else
                            {
                                tile.WallType = wallType;
                            }
                        }
                    }

                    // Sloped roof
                    for (int r = 0; r < roofHeight; r++)
                    {
                        int roofY = top - 1 - r;
                        int startX = left + r;
                        int endX = left + cabinWidth - r - 1;

                        for (int rx = startX; rx <= endX; rx++)
                        {
                            if (!BogWorldGen.InWorld(rx, roofY, 1)) continue;

                            Tile roofTile = Main.tile[rx, roofY];
                            roofTile.ClearTile();
                            roofTile.HasTile = true;
                            roofTile.TileType = tileType;
                        }
                    }

                    // Chest
                    int chestX = x - WorldGen.genRand.Next(0, 2);
                    int chestY = y + cabinHeight - 2;

                    if (BogWorldGen.InWorld(chestX, chestY, 2))
                    {
                        int chestIndex = WorldGen.PlaceChest(chestX, chestY, (ushort)ModContent.TileType<BogWoodChest>());
                        if (chestIndex >= 0)
                        {
                            Chest chest = Main.chest[chestIndex];
                            if (chest != null)
                                FillChestWithLoot(chest);
                        }
                    }

                    // Doorways
                    for (int dy = 0; dy < 3; dy++)
                    {
                        int lx = left;
                        int rx = left + cabinWidth - 1;
                        int yy = top + cabinHeight - 4 + dy;

                        if (BogWorldGen.InWorld(lx, yy, 1)) Main.tile[lx, yy].ClearTile();
                        if (BogWorldGen.InWorld(rx, yy, 1)) Main.tile[rx, yy].ClearTile();
                    }

                    // Protect the structure AFTER it is built
                    GenVars.structures.AddProtectedStructure(cabinBounds);
                }
            }
        }

        private void FillChestWithLoot(Chest chest)
        {
            // main item
            switch (WorldGen.genRand.Next(3))
            {
                case 0: chest.item[0].SetDefaults(ModContent.ItemType<ZieglersSkewer>()); break;
                case 1: chest.item[0].SetDefaults(ModContent.ItemType<BoggedSixShooter>()); break;
                case 2: chest.item[0].SetDefaults(ModContent.ItemType<SwampRod>()); break;
            }

            int chestSlot = 1;

            if (WorldGen.genRand.NextBool(2))
            {
                chest.item[chestSlot].SetDefaults(ModContent.ItemType<BogWoodItem>());
                chest.item[chestSlot].stack = Main.rand.Next(7, 14);
                chestSlot++;
            }

            if (WorldGen.genRand.NextBool(2))
            {
                chest.item[chestSlot].SetDefaults(ItemID.Gel);
                chest.item[chestSlot].stack = Main.rand.Next(3, 13);
                chestSlot++;
            }

            if (WorldGen.genRand.NextBool(2))
            {
                chest.item[chestSlot].SetDefaults(RandomChestLootBars());
                chest.item[chestSlot].stack = Main.rand.Next(3, 6);
                chestSlot++;
            }

            if (WorldGen.genRand.NextBool(2))
            {
                chest.item[chestSlot].SetDefaults(RandomChestLootPotion());
                chest.item[chestSlot].stack = Main.rand.Next(1, 3);
                chestSlot++;
            }

            if (WorldGen.genRand.NextBool(2))
            {
                chest.item[chestSlot].SetDefaults(RandomChestLootOther());
                chest.item[chestSlot].stack = Main.rand.Next(11, 25);
                chestSlot++;
            }
        }

        public int RandomChestLootPotion()
        {
            switch (WorldGen.genRand.Next(14))
            {
                case 0: return ItemID.LesserHealingPotion;
                case 1: return ItemID.ArcheryPotion;
                case 2: return ItemID.BuilderPotion;
                case 3: return ItemID.FeatherfallPotion;
                case 4: return ItemID.FlipperPotion;
                case 5: return ItemID.GenderChangePotion;
                case 6: return ItemID.GillsPotion;
                case 7: return ItemID.HeartreachPotion;
                case 8: return ItemID.IronskinPotion;
                case 9: return ItemID.NightOwlPotion;
                case 10: return ItemID.RegenerationPotion;
                case 11: return ItemID.SwiftnessPotion;
                case 12: return ItemID.ThornsPotion;
                default: return ItemID.TitanPotion;
            }
        }

        public int RandomChestLootBars()
        {
            switch (WorldGen.genRand.Next(8))
            {
                case 0: return ItemID.IronBar;
                case 1: return ItemID.LeadBar;
                case 2: return ItemID.CopperBar;
                case 3: return ItemID.TinBar;
                case 4: return ItemID.SilverBar;
                case 5: return ItemID.TungstenBar;
                case 6: return ItemID.GoldBar;
                default: return ItemID.PlatinumBar;
            }
        }

        public int RandomChestLootOther()
        {
            switch (WorldGen.genRand.Next(8))
            {
                case 0: return ItemID.Torch;
                case 1: return ItemID.Rope;
                case 2: return ItemID.Bomb;
                case 3: return ItemID.VineRope;
                case 4: return ItemID.Grenade;
                case 5: return ItemID.Bottle;
                case 6: return ItemID.SilverCoin;
                default: return ItemID.WoodenArrow;
            }
        }
    }

    public class BogVinesGenPass : GenPass
    {
        public BogVinesGenPass(string name, float loadWeight) : base(name, loadWeight)
        {
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BogWorldGen.BogTallGrassPassMessage.Value;

            int height = Main.maxTilesY;
            int startY = (int)(height * 0.66f);
            int endY = height;

            if (BogWorldGen.bogTileStartX == int.MaxValue || BogWorldGen.bogTileEndX == int.MinValue)
                return;

            for (int x = BogWorldGen.bogTileStartX; x <= BogWorldGen.bogTileEndX; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y, 2)) continue;

                    Tile t = Main.tile[x, y];
                    Tile up = Main.tile[x, y - 1];

                    if (!t.HasTile && up.HasTile && up.TileType == ModContent.TileType<BogGrassTile>())
                    {
                        t.TileType = (ushort)ModContent.TileType<BogVine>();
                        t.HasTile = true;
                        WorldGen.SquareTileFrame(x, y, true);

                        // Grow some extra vine segments downwards
                        for (int i = 1; i <= 7; i++)
                        {
                            int yy = y + i;
                            if (!BogWorldGen.InWorld(x, yy, 2)) break;

                            Tile down = Main.tile[x, yy];
                            if (!down.HasTile && !WorldGen.genRand.NextBool(12 - i))
                            {
                                down.TileType = (ushort)ModContent.TileType<BogVine>();
                                down.HasTile = true;
                                WorldGen.SquareTileFrame(x, yy, true);
                            }
                        }
                    }
                }
            }
        }
    }

    public class BogCleanupGenPass : GenPass
    {
        public BogCleanupGenPass(string name, float loadWeight) : base(name, loadWeight)
        {
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BogWorldGen.BogTallGrassPassMessage.Value;

            int height = Main.maxTilesY;
            int startY = (int)(height * 0.66f);
            int endY = height - 240;

            if (BogWorldGen.bogTileStartX == int.MaxValue || BogWorldGen.bogTileEndX == int.MinValue)
                return;

            for (int x = BogWorldGen.bogTileStartX; x <= BogWorldGen.bogTileEndX; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y, 2)) continue;

                    Tile tile = Main.tile[x, y];
                    Tile down = Main.tile[x, y + 1];
                    Tile up = Main.tile[x, y - 1];

                    if (tile.HasTile && tile.TileType == ModContent.TileType<BogTallGrass>())
                    {
                        if (down.HasTile && down.TileType == TileID.Mud)
                        {
                            down.TileType = (ushort)ModContent.TileType<BogGrassTile>();
                        }
                        else if (down.TileType != ModContent.TileType<BogGrassTile>() && down.TileType != ModContent.TileType<BogTallGrass>())
                        {
                            tile.HasTile = false;
                            WorldGen.SquareTileFrame(x, y, true);
                        }
                    }

                    if (tile.HasTile && tile.TileType == ModContent.TileType<BogVine>())
                    {
                        if (up.HasTile && up.TileType == TileID.Mud)
                        {
                            up.TileType = (ushort)ModContent.TileType<BogGrassTile>();
                        }
                        else if (up.TileType != ModContent.TileType<BogGrassTile>() && up.TileType != ModContent.TileType<BogVine>())
                        {
                            tile.HasTile = false;
                            WorldGen.SquareTileFrame(x, y, true);
                        }
                    }

                    if (x > BogWorldGen.bogTileStartX && x < BogWorldGen.bogTileEndX && tile.LiquidType == LiquidID.Lava)
                        tile.LiquidType = LiquidID.Water;
                }
            }
        }
    }

    public class BogTallGrassGenPass : GenPass
    {
        public BogTallGrassGenPass(string name, float loadWeight) : base(name, loadWeight)
        {
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BogWorldGen.BogTallGrassPassMessage.Value;

            int height = Main.maxTilesY;
            int startY = (int)(height * 0.66f);
            int endY = height;

            if (BogWorldGen.bogTileStartX == int.MaxValue || BogWorldGen.bogTileEndX == int.MinValue)
                return;

            for (int x = BogWorldGen.bogTileStartX; x <= BogWorldGen.bogTileEndX; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y - 1, 2)) continue;

                    Tile t = Main.tile[x, y];
                    Tile up = Main.tile[x, y - 1];

                    if (t.HasTile && !up.HasTile && t.TileType == ModContent.TileType<BogGrassTile>())
                    {
                        ushort tileType = (ushort)ModContent.TileType<BogTallGrass>();
                        int randomStyle = Main.rand.Next(7);
                        short frameX = (short)(randomStyle * 18);

                        for (int i = 0; i < 3; i++)
                        {
                            int ty = y + i;
                            if (!BogWorldGen.InWorld(x, ty, 2)) break;

                            Tile tall = Main.tile[x, ty];
                            tall.HasTile = true;
                            tall.TileType = tileType;
                            tall.TileFrameX = frameX;
                            tall.TileFrameY = (short)(i * 18);
                        }

                        WorldGen.SquareTileFrame(x, y);
                    }
                }
            }
        }
    }

    public class BogGenPass : GenPass
    {
        public BogGenPass(string name, float loadWeight) : base(name, loadWeight)
        {
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BogWorldGen.BogBiomePassMessage.Value;

            int width = Main.maxTilesX;
            int height = Main.maxTilesY;
            int startY = (int)(height * 0.66f);
            int endY = height;

            // jungle grass -> bog grass
            for (int x = 0; x < width; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y, 1)) continue;

                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && tile.TileType == TileID.JungleGrass)
                    {
                        tile.TileType = (ushort)ModContent.TileType<BogGrassTile>();

                        if (BogWorldGen.bogTileStartX > x) BogWorldGen.bogTileStartX = x;
                        if (BogWorldGen.bogTileEndX < x) BogWorldGen.bogTileEndX = x;
                    }
                }
            }

            // mud + jungle walls -> bog wall
            for (int x = 0; x < width; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y, 1)) continue;

                    Tile t = Main.tile[x, y];
                    if (t.WallType == WallID.MudUnsafe ||
                        t.WallType == WallID.JungleUnsafe ||
                        t.WallType == WallID.JungleUnsafe1 ||
                        t.WallType == WallID.JungleUnsafe2 ||
                        t.WallType == WallID.JungleUnsafe3 ||
                        t.WallType == WallID.JungleUnsafe4)
                    {
                        t.WallType = (ushort)ModContent.WallType<Walls.BogWall>();
                    }
                }
            }

            // bog tree spawns
            for (int x = 0; x < width; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    if (!BogWorldGen.InWorld(x, y - 1, 2)) continue;

                    Tile t = Main.tile[x, y];
                    Tile up = Main.tile[x, y - 1];
                    if (t.HasTile && !up.HasTile && t.TileType == ModContent.TileType<BogGrassTile>() && WorldGen.genRand.NextBool(4))
                    {
                        GrowUndergroundTree(x, y);
                    }
                }
            }
        }

        public static void GrowUndergroundTree(int i, int y)
        {
            int BogGrassTile = ModContent.TileType<BogGrassTile>();

            // Quick bounds and ground checks, avoid GetTileSafely recursion risks
            if (!BogWorldGen.InWorld(i - 1, y, 2) || !BogWorldGen.InWorld(i + 1, y, 2)) return;
            if (Main.tile[i, y].TileType != BogGrassTile || !Main.tile[i, y].HasUnactuatedTile ||
                Main.tile[i, y].IsHalfBlock || Main.tile[i, y].Slope != 0 ||
                ((!Main.tile[i - 1, y].HasTile || Main.tile[i - 1, y].TileType != BogGrassTile) &&
                 (!Main.tile[i + 1, y].HasTile || Main.tile[i + 1, y].TileType != BogGrassTile)))
                return;

            var num = 1;
            int num2 = WorldGen.genRand.Next(5, 15);
            int num3 = num2 + 2;
            if (Main.tile[i, y].TileType == BogGrassTile) num3 += 5;

            if (!WorldGen.EmptyTileCheck(i - num, i + num, y - num3, y - 1, 20))
                return;

            var flag = false;
            var flag2 = false;
            int num4;
            Tile tile;

            for (int j = y - num2; j < y; j++)
            {
                if (!BogWorldGen.InWorld(i, j, 2)) return;

                tile = Main.tile[i, j];
                tile.TileFrameNumber = (byte)WorldGen.genRand.Next(3);
                tile.HasTile = true;
                tile.TileType = 5;
                num4 = WorldGen.genRand.Next(3);
                int num5 = WorldGen.genRand.Next(10);
                if (j == y - 1 || j == y - num2) num5 = 0;

                while (((num5 == 5 || num5 == 7) && flag) || ((num5 == 6 || num5 == 7) && flag2))
                    num5 = WorldGen.genRand.Next(10);

                flag = (num5 == 5 || num5 == 7);
                flag2 = (num5 == 6 || num5 == 7);

                switch (num5)
                {
                    case 1:
                        tile.TileFrameX = 0;
                        tile.TileFrameY = (short)(66 + 22 * num4);
                        break;
                    case 2:
                        tile.TileFrameX = 22;
                        tile.TileFrameY = (short)(0 + 22 * num4);
                        break;
                    case 3:
                        tile.TileFrameX = 44;
                        tile.TileFrameY = (short)(66 + 22 * num4);
                        break;
                    case 4:
                        tile.TileFrameX = 22;
                        tile.TileFrameY = (short)(66 + 22 * num4);
                        break;
                    case 5:
                        tile.TileFrameX = 88;
                        tile.TileFrameY = (short)(0 + 22 * num4);
                        break;
                    case 6:
                        tile.TileFrameX = 66;
                        tile.TileFrameY = (short)(66 + 22 * num4);
                        break;
                    case 7:
                        tile.TileFrameX = 110;
                        tile.TileFrameY = (short)(66 + 22 * num4);
                        break;
                    default:
                        tile.TileFrameX = 0;
                        tile.TileFrameY = (short)(0 + 22 * num4);
                        break;
                }

                if (num5 == 5 || num5 == 7)
                {
                    if (!BogWorldGen.InWorld(i - 1, j, 2)) continue;
                    tile = Main.tile[i - 1, j];
                    tile.HasTile = true;
                    tile.TileType = 5;
                    num4 = WorldGen.genRand.Next(3);
                    if (WorldGen.genRand.Next(3) < 2)
                    {
                        tile.TileFrameX = 44;
                        tile.TileFrameY = (short)(198 + 22 * num4);
                    }
                    else
                    {
                        tile.TileFrameX = 66;
                        tile.TileFrameY = (short)(0 + 22 * num4);
                    }
                }

                if (num5 == 6 || num5 == 7)
                {
                    if (!BogWorldGen.InWorld(i + 1, j, 2)) continue;
                    tile = Main.tile[i + 1, j];
                    tile.HasTile = true;
                    tile.TileType = 5;
                    num4 = WorldGen.genRand.Next(3);
                    if (WorldGen.genRand.Next(3) < 2)
                    {
                        tile.TileFrameX = 66;
                        tile.TileFrameY = (short)(198 + 22 * num4);
                    }
                    else
                    {
                        tile.TileFrameX = 88;
                        tile.TileFrameY = (short)(66 + 22 * num4);
                    }
                }
            }

            int num6 = WorldGen.genRand.Next(3);
            bool flag3 = false, flag4 = false;

            if (Main.tile[i - 1, y].HasUnactuatedTile && !Main.tile[i - 1, y].IsHalfBlock && Main.tile[i - 1, y].Slope == 0 &&
                (Main.tile[i - 1, y].TileType == 2 || Main.tile[i - 1, y].TileType == 23 || Main.tile[i - 1, y].TileType == BogGrassTile || Main.tile[i - 1, y].TileType == 109 || Main.tile[i - 1, y].TileType == 147 || TileLoader.CanGrowModTree(Main.tile[i - 1, y].TileType)))
                flag3 = true;

            if (Main.tile[i + 1, y].HasUnactuatedTile && !Main.tile[i + 1, y].IsHalfBlock && Main.tile[i + 1, y].Slope == 0 &&
                (Main.tile[i + 1, y].TileType == 2 || Main.tile[i + 1, y].TileType == 23 || Main.tile[i + 1, y].TileType == BogGrassTile || Main.tile[i + 1, y].TileType == 109 || Main.tile[i + 1, y].TileType == 147 || TileLoader.CanGrowModTree(Main.tile[i + 1, y].TileType)))
                flag4 = true;

            if (!flag3)
            {
                if (num6 == 0) num6 = 2;
                if (num6 == 1) num6 = 3;
            }

            if (!flag4)
            {
                if (num6 == 0) num6 = 1;
                if (num6 == 2) num6 = 3;
            }

            if (flag3 && !flag4) num6 = 2;
            if (flag4 && !flag3) num6 = 1;

            if (num6 == 0 || num6 == 1)
            {
                if (BogWorldGen.InWorld(i + 1, y - 1, 2))
                {
                    tile = Main.tile[i + 1, y - 1];
                    tile.HasTile = true;
                    tile.TileType = 5;
                    num4 = WorldGen.genRand.Next(3);
                    tile.TileFrameX = 22;
                    tile.TileFrameY = (short)(132 + 22 * num4);
                }
            }

            if (num6 == 0 || num6 == 2)
            {
                if (BogWorldGen.InWorld(i - 1, y - 1, 2))
                {
                    tile = Main.tile[i - 1, y - 1];
                    tile.HasTile = true;
                    tile.TileType = 5;
                    num4 = WorldGen.genRand.Next(3);
                    tile.TileFrameX = 44;
                    tile.TileFrameY = (short)(132 + 22 * num4);
                }
            }

            if (BogWorldGen.InWorld(i, y - 1, 2))
            {
                num4 = WorldGen.genRand.Next(3);
                tile = Main.tile[i, y - 1];
                switch (num6)
                {
                    case 0:
                        tile.TileFrameX = 88;
                        tile.TileFrameY = (short)(132 + 22 * num4);
                        break;
                    case 1:
                        tile.TileFrameX = 0;
                        tile.TileFrameY = (short)(132 + 22 * num4);
                        break;
                    case 2:
                        tile.TileFrameX = 66;
                        tile.TileFrameY = (short)(132 + 22 * num4);
                        break;
                }
            }

            if (BogWorldGen.InWorld(i, y - num2, 2))
            {
                tile = Main.tile[i, y - num2];
                if (!WorldGen.genRand.NextBool(10))
                {
                    num4 = WorldGen.genRand.Next(3);
                    tile.TileFrameX = 22;
                    tile.TileFrameY = (short)(198 + 22 * num4);
                }
                else
                {
                    num4 = WorldGen.genRand.Next(3);
                    tile.TileFrameX = 0;
                    tile.TileFrameY = (short)(198 + 22 * num4);
                }
            }

            WorldGen.RangeFrame(i - 2, y - num2 - 1, i + 2, y + 1);
        }
    }
}