using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Renality.Content.Items.Accessories
{
    class OozeBarrier : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 66;
            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.expert = true;
            Item.accessory = true;
            Item.scale = 0.5f;


            Item.defense = 7;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.noKnockback = true;
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D texture = ModContent.Request<Texture2D>("Renality/Content/Items/Accessories/OozeBarrier").Value;
            spriteBatch.Draw(texture, position, frame, drawColor, 0f, origin, scale * 1.25f, SpriteEffects.None, 0);

            return false;
        }
    }
}