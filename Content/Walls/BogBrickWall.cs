using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace Renality.Content.Walls
{
    class BogBrickWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            DustType = DustID.DungeonGreen;
            AddMapEntry(new Color(50, 60, 40));
            Main.wallHouse[Type] = true;
        }
    }
}
