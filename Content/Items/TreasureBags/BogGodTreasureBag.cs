using Renality.Content.Entities.Bosses.BogGod;
using Renality.Content.Items.Accessories;
using Renality.Content.Items.FurnitureItems;
using Renality.Content.Items.Materials;
using Renality.Content.Items.Weapons.Magic;
using Renality.Content.Items.Weapons.Melee;
using Renality.Content.Items.Weapons.Ranger;
using Renality.Content.Items.Weapons.Summoner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.TreasureBags
{
    class BogGodTreasureBag : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 44;
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.expert = true;

            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
        }

        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
        }

        public override bool CanRightClick()
        {
            return true;
        }

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<BogGod>()));


            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<GloomiteOreItem>(), 1, 35, 65));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<DenseOoze>(), 1, 20, 30));

            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<OozeBarrier>(), 1, 1, 1));

            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<BogGodTrophyItem>(), 10, 1, 1));

            itemLoot.Add(ItemDropRule.OneFromOptions(1, new[]
            {
                ModContent.ItemType<GelrendSplitter>(),
                ModContent.ItemType<OozeGatlingGun>(),
                ModContent.ItemType<RottenScrew>(),
                ModContent.ItemType<BogusStaff>(),
                ModContent.ItemType<Soghip>()
            }));

            itemLoot.Add(ItemDropRule.OneFromOptions(1, new[]
            {
                ModContent.ItemType<GelrendSplitter>(),
                ModContent.ItemType<OozeGatlingGun>(),
                ModContent.ItemType<RottenScrew>(),
                ModContent.ItemType<BogusStaff>(),
                ModContent.ItemType<Soghip>()
            }));

            itemLoot.Add(ItemDropRule.OneFromOptions(2, new[]
            {
                ModContent.ItemType<GelrendSplitter>(),
                ModContent.ItemType<OozeGatlingGun>(),
                ModContent.ItemType<RottenScrew>(),
                ModContent.ItemType<BogusStaff>(),
                ModContent.ItemType<Soghip>()
            }));
        }
    }
}