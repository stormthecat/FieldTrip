using Mono.Cecil.Cil;
using MonoMod.Cil;
using RWCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static FieldTrip.OptionCriterion;


namespace FieldTrip
{
    public partial class FieldTripMain
    {
        public void BindMiscOnHooks()
        {
            On.Player.Grabability += PlayerGrabability_onHook;

        }
        public void BindMiscILHooks()
        {
            try
            {
                IL.PlayerGraphics.ctor += PlayerGraphicsCtor_ilHook; // fix for a jolly coop bug

                IL.PlayerGraphics.DrawSprites += WorldsFunniest_ilHook; // beeeg brain

            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: Misc IL ran into an init error", ex));
                base.Logger.LogError(ex);
            }
        }
        #region On Hooks
        private Player.ObjectGrabability PlayerGrabability_onHook(On.Player.orig_Grabability orig, Player self, PhysicalObject obj)
        {   //Should be able to pick up and carry adult slugNPCs
            Player.ObjectGrabability defVal = orig(self, obj);
            if (obj is Player playerObj)
            {
                if (playerObj.isNPC && playerObj.playerState.forceFullGrown)
                {
                    return Player.ObjectGrabability.BigOneHand;
                }
            }
            return defVal;
        }
        #endregion
        #region IL Hooks
        private void PlayerGraphicsCtor_ilHook(ILContext il)
        {
            try
            {
                ILCursor c = new ILCursor(il);
                c.GotoNext(MoveType.After,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<PlayerGraphics>("player"),
                    x => x.MatchCallvirt<Player>("get_playerState"),
                    x => x.MatchLdfld<PlayerState>("playerNumber"),
                    x => x.Match(OpCodes.Brtrue_S));
                c.Index--;
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate<Func<int, PlayerGraphics, bool>>((val, graphicsModule) =>
                {
                    Player player = graphicsModule?.player;
                    if (player != null && player.isNPC)
                        return true;
                    return val != 0;
                });

            }
            catch (Exception e)
            {
                base.Logger.LogError("playerGraphicsCtorILHook encountered an error : " + e);
                throw;
            }
        }
        private void WorldsFunniest_ilHook(ILContext il)
        {
            // make head big cause funny
            try
            {
                ILCursor c = new ILCursor(il);
                c.GotoNext(MoveType.After, i => i.MatchMul(),
                    i => i.MatchAdd(),
                    i => i.MatchMul());
                c.EmitDelegate<Func<float, float>>((val) =>
                {
                    if (OptionsMenu.bigHeadModeOption.GetValue())
                        return val * 2;
                    else
                        return val;
                });
            }
            catch (Exception e)
            {
                base.Logger.LogError("fun cancelled : " + e);
                throw;
            }
        }
        #endregion
        #region Misc
        void SetSlugWithFullTummy(Player player, Vector2 coord)
        {
            int foodToAdd = player.MaxFoodInStomach - player.CurrentFood;
            player.SetMalnourished(false);
            player.AddFood((int)Mathf.Max(0, foodToAdd));
            player.SuperHardSetPosition(coord + Custom.RNV());
        }
        #endregion
    }
}
