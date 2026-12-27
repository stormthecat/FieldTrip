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
        public void BindSpriteLayeringOnHooks()
        {
            On.PlayerGraphics.AddToContainer += PlayerGraphicsAddToContainer_onHook;
            On.PlayerGraphics.ctor += PlayerGraphicsCtor_onHook;
            On.PlayerGraphics.InitiateSprites += PlayerGraphicsInitSprites_onHook;
            On.PlayerGraphics.Update += PlayerGraphicsUpdate_onHook;

        }
        public void BindSpriteLayeringILHooks()
        {
            try
            {

            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: SpriteLayering IL ran into an init error", ex));
                base.Logger.LogError(ex);
            }
        }
        #region On Hooks
        private void PlayerGraphicsAddToContainer_onHook(On.PlayerGraphics.orig_AddToContainer orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
        {
            orig(self, sLeaser, rCam, newContatiner);
            if (sLeaser.sprites[0].container is null) return;
            int sluppyIndex = sLeaser.getFieldtripSpriteLeaserVals().sluppyContainerIndex;
            if (sluppyIndex < 0)
            {
                base.Logger.LogError("No sluppy container found");
            }
            sLeaser.sprites[0].container.AddChild(sLeaser.containers[sluppyIndex]);
            sLeaser.containers[sluppyIndex].MoveBehindOtherNode(sLeaser.sprites[0]);
        }
        private void PlayerGraphicsCtor_onHook(On.PlayerGraphics.orig_ctor orig, PlayerGraphics self, PhysicalObject ow)
        {
            orig(self, ow);
            if (self.internalContainerObjects is null)
            {
                Debug.Log("SLUGPUP SAFARI: pGraphics internal objects is null, creating a new list");
                self.internalContainerObjects = new List<GraphicsModule.ObjectHeldInInternalContainer>();
            }
        }
        private void PlayerGraphicsInitSprites_onHook(On.PlayerGraphics.orig_InitiateSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            //container for sluppies
            FContainer sluppyContainer = new FContainer();
            sLeaser.containers ??= [];
            sLeaser.getFieldtripSpriteLeaserVals().sluppyContainerIndex = sLeaser.containers.Length;
            Array.Resize(ref sLeaser.containers, sLeaser.containers.Length + 1);
            sLeaser.containers[sLeaser.containers.Length - 1] = sluppyContainer;

            orig(self, sLeaser, rCam);

            self.getFieldtripPlayerGraphicsVals().sLeaser = sLeaser;
        }
        private void PlayerGraphicsUpdate_onHook(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
        {
            orig(self);
            Player player = self?.owner as Player;
            GraphicsModule onBack = player?.slugOnBack?.slugcat?.graphicsModule;
            self.AddObjectToInternalContainer(onBack, 0);
        }

        #endregion
        #region IL Hooks

        #endregion
        #region Misc

        #endregion
    }
}
