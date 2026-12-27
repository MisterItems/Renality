using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria;
using Terraria.GameContent.Generation;
using Microsoft.Xna.Framework;
using Renality.Content.Items.Herbs;
using Terraria.Enums;
using Renality.Content.Dusts;

namespace Renality.Content.Tiles.Herbs
{
    public class BogTallGrass : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            //Main.tileWaterDeath[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
            

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1xX);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = [16,16,16];
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            DustType = ModContent.DustType<BogDust>();
            HitSound = SoundID.Grass;

            AddMapEntry(new Color(130, 160, 100));
            base.SetStaticDefaults();
        }

        public override bool CanPlace(int i, int j)
        {
            // j is the top of the 3-tile-tall object; check 3 tiles below
            int anchorTileType = Framing.GetTileSafely(i, j + 3).TileType;

            return anchorTileType == ModContent.TileType<BogGrassTile>() || Main.tileSolid[anchorTileType];
        }




        public override void DropCritterChance(int i, int j, ref int wormChance, ref int grassHopperChance, ref int jungleGrubChance)
        {
            if (Main.rand.NextBool(200))
            {
                int critter = NPC.NewNPC(new EntitySource_TileBreak(i, j), i * 16 + 10, j * 16, NPCID.Snail);
                Main.npc[critter].TargetClosest();
                Main.npc[critter].velocity.Y = Main.rand.NextFloat(-5f, -2.1f);
                Main.npc[critter].velocity.X = Main.rand.NextFloat(0f, 2.6f) * (float)(-Main.npc[critter].direction);
                Main.npc[critter].direction *= -1;
                Main.npc[critter].netUpdate = true;
            }
        }

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            offsetY = 3;
            height = 48;
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            Vector2 worldPosition = new Vector2(i, j).ToWorldCoordinates();
            Player nearestPlayer = Main.player[Player.FindClosest(worldPosition, 16, 16)];
            if (nearestPlayer.active)
            {
                if ((Main.mouseItem.IsAir ? nearestPlayer.HeldItem : Main.mouseItem).type == ItemID.Sickle)
                    yield return new Item(ItemID.Hay, Main.rand.Next(2, 4 + 1));

                if (Main.rand.NextBool(35))
                    yield return new Item(ModContent.ItemType<BogSeeds>());
            }
        }
    }
}
