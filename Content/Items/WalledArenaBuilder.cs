using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheGreatArena.Content.Items
{
    public class WalledArenaBuilder : ArenaBuilder
    {
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ArenaBuilder>()
                .AddIngredient(ItemID.GrayBrickWall, 4000)
                .Register();
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer || player.noBuilding) return true;
            int targetY = Player.tileTargetY;
            int width = Main.maxTilesX;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                HandleBuilding(targetY, width);
            }
            else
            {
                SendPacket(targetY, width);
            }
            return true;
        }

        internal static new void HandleBuilding(int targetY, int width)
        {
            for (int y = 0; y <= targetY; y++)
            {
                ClearRow(y, width);
                if (y % 100 == 0 && y != 0)
                {
                    PlaceRow(y, width);
                }
            }
        }

        internal static new void ClearRow(int y, int width)
        {
            for (int x = 0; x < width; x++)
            {
                WorldGen.ConvertWall(x, y, WallID.GrayBrick);
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile)
                {
                    continue;
                }

                if (Terraria.ObjectData.TileObjectData.GetTileData(tile) != null)
                {
                    Point16 tl = Terraria.ObjectData.TileObjectData.TopLeft(x, y);
                    int chestIndex = Chest.FindChest(tl.X, tl.Y);
                    if (chestIndex != -1)
                    {
                        Chest.DestroyChestDirect(tl.X, tl.Y, chestIndex);
                    }
                }
                tile.ClearTile();
            }
        }

        private void SendPacket(int targetY, int width)
        {
            const int packetType = 2;
            ModPacket packet = Mod.GetPacket();
            packet.Write(packetType);
            packet.Write(targetY);
            packet.Write(width);
            packet.Send();
        }
    }
}