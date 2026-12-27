using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using global::Renality.Content.Items.BogWoodItems;
using Microsoft.Xna.Framework;
using Renality.Content.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Tiles
{

    public class BogBrick : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = false;

            AddMapEntry(new Color(70, 90, 60));
            DustType = DustID.DungeonGreen;
            HitSound = SoundID.Tink;
            MineResist = 1.5f;
            MinPick = 0;

            // Merge with default blocks
            TileID.Sets.CanBeClearedDuringOreRunner[Type] = true;
            TileID.Sets.Conversion.Grass[Type] = false;

            RegisterItemDrop(ModContent.ItemType<BogBrickItem>());
        }
    }

}
