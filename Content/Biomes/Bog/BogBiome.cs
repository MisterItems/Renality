using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Entities.Hostile;
using Microsoft.Xna.Framework;

namespace Renality.Content.Biomes.Bog
{
    public class BogBiome : ModBiome
    {
        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle =>
            ModContent.GetInstance<BogBackgroundStyle>();

        public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/darkjungle");

        public override ModWaterStyle WaterStyle => ModContent.Find<ModWaterStyle>("Renality/BogWater");

        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

        // Populate the Bestiary Filter
        public override string BestiaryIcon => "Renality/Content/Biomes/Bog/BogBiome_Icon";
        public override string BackgroundPath => "Renality/Content/Biomes/Bog/BogBiome_Background";
        public override Color? BackgroundColor => null;

        public override string MapBackground => BackgroundPath;

        public override bool IsBiomeActive(Player player)
        {
            return (player.ZoneRockLayerHeight || player.ZoneDirtLayerHeight) &&
                   ModContent.GetInstance<BogBiomeTileCount>().bogBlockCount >= 200;
        }
    }

    public class BogBiomeNPCSpawns : GlobalNPC
    {
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.InModBiome(ModContent.GetInstance<BogBiome>()))
            {
                pool.Clear(); // Optional: only bog NPCs spawn here

                // Add your custom spawns:
                pool[ModContent.NPCType<BogSlime>()] = 0.7f;
                pool[ModContent.NPCType<BogBouncer>()] = 1f;
            }
        }

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (player.InModBiome(ModContent.GetInstance<BogBiome>()))
            {
                spawnRate = 200;
                maxSpawns = 10;
            }
        }
    }
}