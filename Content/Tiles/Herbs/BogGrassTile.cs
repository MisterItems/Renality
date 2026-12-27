using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.DataStructures;
using Terraria.Audio;
using Renality.Content.Items.BogWoodItems;
using Renality.Content.Dusts;

namespace Renality.Content.Tiles.Herbs
{
    public class BogGrassTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileBlendAll[Type] = true;

            TileID.Sets.Conversion.Grass[Type] = true;
            TileID.Sets.Grass[Type] = true;
            TileID.Sets.JungleSpecial[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;

            AddMapEntry(new Color(70, 100, 70), CreateMapEntryName());

            DustType = ModContent.DustType<BogDust>();
            MineResist = 0.5f;
            MinPick = 0;

            RegisterItemDrop(ItemID.MudBlock);
        }

        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            Tile up = Main.tile[i, j - 1];
            Tile up2 = Main.tile[i, j - 2];
            Tile up3 = Main.tile[i, j - 3];

            Tile down = Main.tile[i, j + 1];

            if (WorldGen.genRand.NextBool(10) && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                if (!up.HasTile && !up2.HasTile && !up3.HasTile && !(up.LiquidAmount > 0 && up2.LiquidAmount > 0))
                {
                    up.TileType = (ushort)ModContent.TileType<BogTallGrass>();
                    up.HasTile = true;
                    up.TileFrameY = 0;

                    up.TileFrameX = (short)(WorldGen.genRand.Next(10) * 18);
                    WorldGen.SquareTileFrame(i, j - 1, true);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendTileSquare(-1, i, j - 1, 3, TileChangeType.None);
                    }
                }

                for (int l = 0; l <= 5; l++)
                {
                    Tile vineTile = Main.tile[i, j + 1 + l];

                    if (!WorldGen.genRand.NextBool(8 - l) && !vineTile.HasTile && !(vineTile.LiquidAmount > 0))
                    {
                        vineTile.TileType = (ushort)ModContent.TileType<BogVine>();
                        vineTile.HasTile = true;

                        if (Main.netMode == NetmodeID.Server)
                        {
                            NetMessage.SendTileSquare(-1, i, j - 1, 3, TileChangeType.None);
                        }
                    }
                }
            }

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int x = i + dx;
                    int y = j + dy;
                    Tile target = Framing.GetTileSafely(x, y);
                    if (target.HasTile && target.TileType == TileID.Mud)
                    {
                        WorldGen.SpreadGrass(x, y, TileID.Mud, Type, repeat: true);
                        NetMessage.SendTileSquare(-1, x, y, 3, TileChangeType.None);
                    }
                }
            }
        }

        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail && !effectOnly)
            {
                Main.tile[i, j].TileType = TileID.Mud;
            }
        }
    }
}
