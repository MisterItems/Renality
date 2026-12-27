using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace Renality.Content.Items.Materials
{
    class DenseOoze : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 2;
            Item.maxStack = 9999;
            Item.rare = 3;

            Item.value = Item.sellPrice(silver: 5);
        }

        //public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        //{
        //    Texture2D texture = ModContent.Request<Texture2D>("Renality/Content/Items/Materials/DenseOoze").Value;
        //    spriteBatch.Draw(texture, position, frame, drawColor, 0f, origin, scale * 1.25f, SpriteEffects.None, 0);

        //    return false;
        //}
    }
}
