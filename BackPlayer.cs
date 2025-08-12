using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace back
{
    public class BackPlayer : ModPlayer
    {
        public Point? DeathPosition { get; private set; } = null;

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            DeathPosition = new Point((int)Player.position.X, (int)Player.position.Y);
            base.Kill(damage, hitDirection, pvp, damageSource);
        }

        // 使用兼容旧版的方法签名
        public override void OnEnterWorld()
        {
            DeathPosition = null;
            base.OnEnterWorld();
        }
    }
}
