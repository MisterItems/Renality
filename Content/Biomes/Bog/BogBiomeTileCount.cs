using Renality.Content.Tiles.Herbs;
using Renality.Content.Walls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;

namespace Renality.Content.Biomes.Bog
{
    public class BogBiomeTileCount : ModSystem
    {
        public int bogBlockCount;

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            bogBlockCount = tileCounts[ModContent.TileType<BogGrassTile>()] + tileCounts[ModContent.WallType<BogWall>()];
        }
    }
}
