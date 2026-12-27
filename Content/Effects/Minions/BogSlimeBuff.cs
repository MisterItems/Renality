using Terraria;
using Terraria.ModLoader;
using Renality.Content.Minions;

namespace Renality.Content.Effects.Minions
{
    class BogSlimeBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            // If the player has the minion projectile, keep the buff
            if (player.ownedProjectileCounts[ModContent.ProjectileType<BogSlimeMinion>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
            }
            else
            {
                // If no minion, remove the buff
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}
