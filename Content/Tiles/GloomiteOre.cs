using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;
using Renality.Content.Items.Materials;

namespace Renality.Content.Tiles
{
    public class GloomiteOre : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMerge[Type][TileID.Mud] = true;
            Main.tileMerge[TileID.Mud][Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileShine[Type] = 975;
            Main.tileShine2[Type] = true;
            Main.tileOreFinderPriority[Type] = 410;
            Main.tileLighted[Type] = false;

            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.JungleSpecial[Type] = true;
            TileID.Sets.Ore[Type] = true;

            HitSound = SoundID.Tink;
            MineResist = 1.05f;
            MinPick = 65;
            DustType = 42;


            AddMapEntry(new Color(50, 80, 75), CreateMapEntryName());

            RegisterItemDrop(ModContent.ItemType<GloomiteOreItem>());
        }

        public override bool CanExplode(int i, int j)
        {
            return false;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}