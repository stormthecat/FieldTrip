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
            On.PlayerGraphics.ctor += playerGraphicsCtorHook;
            On.PlayerGraphics.Update += playerGraphicsUpdateHook;
            On.PlayerGraphics.InitiateSprites += playerGraphicsInitSpritesHook;
            On.PlayerGraphics.AddToContainer += playerGraphicsAddToContainerHook;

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

        #endregion
        #region IL Hooks

        #endregion
        #region Misc

        #endregion
    }
}
