using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Renality.Content.Items.BogWoodItems;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using Renality.Content.ModWorldGen;
using Renality.Content.Tiles.Herbs;
using Terraria.GameContent.Biomes;
using MonoMod.Cil;
using Mono.Cecil.Cil;
using System.Reflection;
using Terraria.WorldBuilding;
using Terraria.GameContent.Generation;
using Terraria.IO;
using Microsoft.Xna.Framework.Graphics;
using Renality.Content;
using Renality.Content.Entities.Bosses.BogGod;
using Renality.Content.Items.Weapons.Summoner;
using Renality.Content.Items.Weapons.Magic;
using Renality.Content.Items.Weapons.Ranger;
using Renality.Content.Dusts;
using Renality.Content.Items.Weapons.Melee;
using Renality.Content.Items;
using Terraria.GameContent.Bestiary;
using Terraria.Localization;
using Renality.Content.Tiles.Furniture;
using Renality.Content.Items.FurnitureItems;
using Renality.Content.Items.Accessories;
using Renality.Content.Items.Consumable;
using Renality.Content.Items.Materials;

namespace Renality;

// TODO:

// copy description.txt to description_workshop.txt
// make like 25 worlds in a row to make sure that the memory issue is fixed

// multiplayer checklist:
// health scaling (singleplayer reveng is 18k, death is 27k)

// make EX weapons maybe before release or in a patch
// great coagulator is giant giantsword that when it hits an enemy it spawns shard that have similar AI to the hammers from calamity ULTS
// mech oozeblaster shoots out the blobs that animate into a ball, which then shoot out again even further to the nearest enemy (also higher initial velocity either way)

//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//  --OBLITERATOR & CONCEIVER--

// progression :      providence -> O&C -> servants of dog -> DOG
// based off of black holes and white holes (death and life)
// obliterator tries to kill you using blackholes which fuck up gravity if you are too far away, and cause other projectiles to fly towards into the black hole
// conciever releases barrages of projectiles, locking onto you until the final moment where they stop, before staying stationary or flying into the nearest black holes

// obliterator destroys old/deleted worlds, while the conceiver creates new ones
// they always have mirrored distances from a main converging point in the universe
// summoning them changes their converging point to you, and brings them towards you

// killing each worm drops a bag each, but they cannot be opened until both of them have been defeated (use boss log variable for this)
// each bag also has its own 'special component', where both are used along with the ore (need blossom pickaxe) to create a crafting station for the new gear
// killing them also spawns two different ores on the edges of your world
// "The bounds of your world have intersected with another!"
// light ore from space till start of underground (IGNORES WATER)
// dark ore from underground till before hell
// rekilling boss spawns more in areas where its atleast 20 tiles away from pre-existing ores

// weapons are slightly better/same stage as bloodflare, but armor is more specialized
// light armor is more DPS based (imagine auric armor dps) but makes up for it with less defense
// dark armor is more defense based (imagine auric armor defense) but makes up for it with less damage
// weapons are cool from both sides, but try to do 2 per class (except rogue, fuck rogue)
// allow player to exchange between the two at a price (2 -> 1)
// make light stuff cost less, since it appears in less % of the world than dark stuff
//
//
//
//
//
//
//
//
//
//
//
//

public class Renality : Mod
{
    public class RenalitySystem : ModSystem
    {
        public override void AddRecipeGroups()
        {
            var woodGroup = RecipeGroup.recipeGroups[RecipeGroupID.Wood];
            woodGroup.ValidItems.Add(ModContent.ItemType<BogWoodItem>());
        }
    }

    public override void Load()
    {
        IL_MahoganyTreeBiome.Place += IL_NoBogMahog;
    }

    private static void IL_NoBogMahog(ILContext il)
    {
        FieldInfo field_Point_Y = typeof(Point).GetField(nameof(Point.Y), BindingFlags.Public | BindingFlags.Instance)!;
        var c = new ILCursor(il);
        c.GotoNext(MoveType.Before, i => i.Match(OpCodes.Bge_S));
        ILLabel skipLabel = c.DefineLabel();
        c.EmitLdloc0();
        c.EmitLdfld(field_Point_Y);
        c.EmitDelegate(CanMahogHere);
        c.EmitBrtrue(skipLabel);
        c.EmitPop();
        c.EmitPop();
        c.EmitLdcI4(0);
        c.EmitRet();
        c.MarkLabel(skipLabel);
    }

    public static bool CanMahogHere(int y)
    {
        int height = Main.maxTilesY;
        var startY = (int)(height * 0.66f);
        return y < startY;
    }
}

public class ModIntegrationsSystem : ModSystem
{
    public override void PostSetupContent()
    {
        DoBossChecklistIntegration();
    }

    private void DoBossChecklistIntegration()
    {
        if (!ModLoader.TryGetMod("BossChecklist", out var bossChecklistMod)) return;

        if (bossChecklistMod.Version < new Version(1, 6)) return;

        // The "LogBoss" method requires many parameters, defined separately below:

        var internalName = "BogGod";
        var weight = 6.9f;

        // Used for tracking checklist progress
        var downed = () => DownedBossSystem.downedBogGod;

        var bossType = ModContent.NPCType<BogGod>();
        var spawnItem = ModContent.ItemType<PitifulCrown>();
        var spawnInfo = Language.GetText("Use a Pitiful Crown in the Bog Biome.");

        var collectibles = new List<int>
        {
            //ModContent.ItemType<Pet>(),
            ModContent.ItemType<BogGodRelicItem>(),
            ModContent.ItemType<BogGodTrophyItem>(),

            ModContent.ItemType<OozeBarrier>(),

            ModContent.ItemType<GloomiteOreItem>(),
            ModContent.ItemType<DenseOoze>(),

            ModContent.ItemType<GelrendSplitter>(),
            ModContent.ItemType<OozeGatlingGun>(),
            ModContent.ItemType<RottenScrew>(),
            ModContent.ItemType<BogusStaff>(),
            ModContent.ItemType<Soghip>()
        };

        // By default, it draws the first frame of the boss, omit if you don't need custom drawing
        // But we want to draw the bestiary texture instead, so we create the code for that to draw centered on the intended location

        //var customPortrait = (SpriteBatch sb, Rectangle rect, Color color) =>
        //{
        //    Texture2D texture = ModContent.Request<Texture2D>("ExampleMod/Assets/Textures/Bestiary/BogGod_Preview").Value;
        //    Vector2 centered = new Vector2(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
        //    sb.Draw(texture, centered, color);
        //};

        bossChecklistMod.Call(
            "LogBoss",
            Mod,
            internalName,
            weight,
            downed,
            bossType,
            new Dictionary<string, object>
            {
                ["spawnItems"] = spawnItem,
                ["collectibles"] = collectibles,
                ["spawnInfo"] = spawnInfo
                //["customPortrait"] = customPortrait

                // Other optional arguments as needed are inferred from the wiki
            }
        );

        // Other bosses or additional Mod.Call can be made here.
    }
}