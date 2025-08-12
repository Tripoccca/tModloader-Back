using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace back
{
    public class BackCommand : ModCommand
    {
        // 确保命令名称唯一，可添加前缀区分（例如"backmod"）
        public override string Command => "back";  // 修改命令名称避免冲突

        public override CommandType Type => CommandType.Chat;
        public override string Description => "传送回最后一次死亡的位置";
        public override string Usage => "/back";  // 更新使用说明

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (caller.Player == null) return;

            var backPlayer = caller.Player.GetModPlayer<BackPlayer>();

            if (caller.Player.dead)
            {
                caller.Reply("你还没复活呢，消停会.", Color.OrangeRed);
                return;
            }

            if (!backPlayer.DeathPosition.HasValue)
            {
                caller.Reply("你还未死亡过", Color.OrangeRed);
                return;
            }

            Point pos = backPlayer.DeathPosition.Value;

            // 使用兼容所有版本的传送方式
            TeleportPlayer(caller.Player, pos.X, pos.Y);

            int tileX = pos.X / 16;
            int tileY = pos.Y / 16;

            caller.Reply($"已传送至死亡地点 [c/ff033e:<{tileX}, {tileY}>]", Color.LimeGreen);
        }

        // 保持原有的TeleportPlayer方法不变
        private void TeleportPlayer(Player player, int x, int y)
        {
            // 尝试使用新版 API (Vector2 + 风格参数)
            var teleportMethod = player.GetType().GetMethod("Teleport", new[]
            {
                typeof(Vector2),
                typeof(int)  // style 参数
            });

            if (teleportMethod != null)
            {
                // 新版 API 可用
                teleportMethod.Invoke(player, new object[]
                {
                    new Vector2(x, y),
                    1  // 传送风格 (1 表示避免卡在方块中)
                });
                return;
            }

            // 尝试使用旧版 API (两个 float 参数)
            teleportMethod = player.GetType().GetMethod("Teleport", new[]
            {
                typeof(float),
                typeof(float)
            });

            if (teleportMethod != null)
            {
                // 旧版 API 可用
                teleportMethod.Invoke(player, new object[]
                {
                    (float)x,
                    (float)y
                });
                return;
            }

            // 回退方案：直接设置位置
            player.position = new Vector2(x, y);
            player.fallStart = (int)(player.position.Y / 16f);
        }
    }
}
