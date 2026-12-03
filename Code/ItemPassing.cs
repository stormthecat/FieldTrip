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
        public void BindItemPassingOnHooks()
        {
            On.Player.CanIPickThisUp += canIPickThisUpdate;
            On.MoreSlugcats.SlugNPCAI.PassingGrab += passingGrabHook;
            On.Player.GrabUpdate += grabUpdateHook;
            On.MoreSlugcats.SlugNPCAI.Update += SlugNPCUpdateHook_On;

        }
        public void BindItemPassingILHooks()
        {
            try
            {
                IL.PlayerGraphics.MSCUpdate += playerGraphicsMSCUpdateHook;
                IL.Player.GrabUpdate += grabUpdateILHook;
                IL.MoreSlugcats.SlugNPCAI.Update += SlugNPCUpdateHook;
                IL.MoreSlugcats.SlugNPCAI.Move += slugNPCMoveHook;

            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: ItemPassing IL ran into an init error", ex));
                base.Logger.LogError(ex);
            }
        }
        #region On Hooks
        private bool canIPickThisUpdate(On.Player.orig_CanIPickThisUp orig, Player self, PhysicalObject obj)
        {
            bool defVal = orig(self, obj);
            if (KeepItemEnabledOptionEligible(obj))
                return false;
            else if (obj != null && AmIASlugpupOnHead(self) && AmIGrabbedByAPlayer(obj))
                return false;
            else
                return defVal;
        }
        #endregion
        #region IL Hooks

        #endregion
        #region Misc
        public void ReceiveSnack(Player player)
        {
            if (player?.AI == null || player.onBack == null) // early return if conditions not met
            {
                return;
            }

            Player lowerScug = player.onBack;
            Player baseScug = null;
            while (lowerScug != null) // get bottommost scug
            {
                baseScug = lowerScug;
                lowerScug = lowerScug.onBack;
            }

            // do social memory stuff
            SocialMemory.Relationship orInitiateRelationship = player.State.socialMemory.GetOrInitiateRelationship(baseScug.abstractCreature.ID);
            orInitiateRelationship.InfluenceLike(1f);
            orInitiateRelationship.InfluenceTempLike(1f);
            Custom.Log(new string[]
            {
                orInitiateRelationship.ToString()
            });
        }
        #endregion
    }
}
