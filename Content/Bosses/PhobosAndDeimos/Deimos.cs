using Anabasis.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Anabasis.Content.Bosses.PhobosAndDeimos
{
    [AutoloadBossHead]
    public class Deimos : BaseMartianMoon
    {
        protected override int PartnerType => ModContent.NPCType<Phobos>(); 

        public override void AI()
        {
            Player target = Main.player[NPC.target];

            if (!target.active || target.dead)
            {
                NPC.TargetClosest();
                target = Main.player[NPC.target];

                if (!target.active || target.dead)
                {
                    NPC.velocity.Y -= 0.2f;
                    NPC.timeLeft = 10;
                    return;
                }
            }

            NPC partnerNPC = Main.npc[partner];

            bool phaseTwo = NPC.life < NPC.lifeMax / 2;
            float speed = phaseTwo ? 9f : 6f;
            float side = -1f;
            Vector2 shootOffset = new Vector2(side * 260f, -150f);
            Vector2 charge = target.Center - NPC.Center;

            Timer ++;

            if (Attack == 0)
            {
                if (Timer >= (phaseTwo ? 20f : 40f))
                {
                    Timer = 0f;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Vector2 shot = target.Center - NPC.Center;
                        if (shot.LengthSquared() > 0f)
                            shot = Vector2.Normalize(shot) * (phaseTwo ? 22f : 19f);

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            NPC.Center,
                            shot,
                            ModContent.ProjectileType<MartianLaser>(),
                            phaseTwo ? 50 : 40,
                            2f,
                            Main.myPlayer
                        );
                    }
                }
                else
                {
                    if (partnerNPC != null && partnerNPC.active)
                        shootOffset += new Vector2(0f, 80f);

                    MoveToward(target.Center + shootOffset, speed);
                }
            } else
            {
                Vector2 toPlayer = target.Center - NPC.Center;
                float distance = toPlayer.Length();
                Vector2 direction = toPlayer.SafeNormalize(Vector2.UnitY);

                bool farAway = distance > 600f;

                float dashInterval = phaseTwo ? 170f : 200f;
                float dashSpeed = phaseTwo ? 37f : 34f;
                float followSpeed = speed / 3;

                if (farAway)
                {
                    dashSpeed = 100f;
                    followSpeed *= 6;
                }

                if (Timer >= dashInterval)
                {
                    Timer = 0f;

                    NPC.velocity = direction * dashSpeed;
                    followingAfterDash = false;
                    NPC.netUpdate = true;

                    dashCount += 1;
                }
                else
                {
                    if (!followingAfterDash)
                    {
                        followingAfterDash = true;
                        Main.NewText("X: " + toPlayer.SafeNormalize(Vector2.UnitX).X + ", Y: " + toPlayer.SafeNormalize(Vector2.UnitX).Y);
                        LastDashOffset = toPlayer.SafeNormalize(Vector2.UnitX) * 26f;
                    }

                    if (followingAfterDash)
                    {
                        MoveToward(target.Center - LastDashOffset, followSpeed);
                    }
                }

                if (dashCount == 8)
                {
                    SwitchAttack();
                    SwitchPartner();
                    dashCount = 0;
                }
            }
        }
    }
}
