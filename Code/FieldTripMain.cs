using BepInEx;
using DevInterface;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using RWCustom;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Management.Instrumentation;
using System.Reflection;
using System.Security;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using Watcher;
using static System.Net.Mime.MediaTypeNames;
using static FieldTrip.OptionCriterion;
using On;
using IL;


/*
 * !!!TODO LIST!!!
 * 
 * 
 *  0 = not done
 *  / = partially done
 *  X = done
 *  ? = on hold
 * 
 */

namespace FieldTrip
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    //[BepInPlugin("yeliah.slugpupFieldtrip", "Slugpup Field Trip", "1.0.0")]


    public partial class FieldTripMain : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "yeliah.slugpupFieldtrip";
        public const string PLUGIN_NAME = "Slugpup Safari";
        public const string PLUGIN_VERSION = "2.0.0";

        private OptionsMenu optionsMenuInstance;
        private bool initialized;
        private int layer = 0;
        private int containerNum = 5;

        public object Playergraphics { get; private set; }

        private void OnEnable()
        {
            On.RainWorld.OnModsInit += this.RainWorld_OnModsInit;
        }

        private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            if (this.initialized)
            {
                return;
            }
            this.initialized = true;

            BindStackingOnHooks();
            BindWarpingOnHooks();
            BindProtectionsOnHooks();
            BindItemPassingOnHooks();
            BindMiscOnHooks();
            BindSpriteLayeringOnHooks();

            this.optionsMenuInstance = new OptionsMenu(this);
            try
            {
                global::MachineConnector.SetRegisteredOI("yeliah.slugpupFieldtrip", optionsMenuInstance);
            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: OnModsInit options failed init error {0}{1}", this.optionsMenuInstance, ex));
                base.Logger.LogError(ex);
            }

            try
            {
                BindStackingILHooks();
                BindWarpingILHooks();
                BindProtectionsILHooks();
                BindItemPassingILHooks();
                BindMiscILHooks();
                BindSpriteLayeringILHooks();
            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: OnModsInit IL ran into an init error", ex));
                base.Logger.LogError(ex);
            }

            // IDetours
            try
            {
                IDetour isVisible = new Hook(
                    typeof(Player).GetMethod("get_VisibilityBonus", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance), IsVisible_Patch);

            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: OnModsInit IDetour failed init error", ex));
                base.Logger.LogError(ex);
            }
        }

        public float IsVisible_Patch(Func<Player, float> orig_IsVisible, Player self)
        {
            float defVal = orig_IsVisible(self);
            return (self?.onBack != null) ? self.onBack.VisibilityBonus : defVal;
        }
        /*int moveFromHeart(Room room, int offset) //TODO: finish rewriting this
        {
            for (int i = 0; i < room.abstractRoom.entities.Count; i++)
            {
                AbstractPhysicalObject obj = room.abstractRoom.entities[i] as AbstractPhysicalObject;
                if (obj.realizedObject is Player plr) //ensure all slugonback data is reset!
                    SlugpupTumble(plr);
                obj.LoseAllStuckObjects();
                //skip player and energy cell
                if (obj.realizedObject == null || obj.realizedObject is EnergyCell || obj is AbstractCreature)
                {
                    continue;
                }
                AbstractPhysicalObject objCopy = null;
                objCopy = SaveState.AbstractPhysicalObjectFromString(obj.world, obj.ToString());
                //skip if copy failed :(
                if (objCopy == null)
                {
                    Debug.Log("SLUGPUP SAFARI (entities): " + obj.realizedObject.ToString() + " failed to copy and is null");
                    continue;
                }
                else
                    obj.Destroy();
                objCopy.Abstractize(objCopy.pos);
                objCopy.Move(new WorldCoordinate(room.world.GetAbstractRoom("MS_bitterstart").index, 35 + offset, 13, -1));
                Debug.Log("SLUGPUP SAFARI: Moving Obj - " + objCopy.ToString() + ", New Coord is " + objCopy.pos.ToString());
                offset++;
            }
            for (int i = 0; i < room.abstractRoom.creatures.Count; i++)
            {
                AbstractCreature obj = room.abstractRoom.creatures[i];
                if (obj.realizedObject is Player plr) //ensure all slugonback data is reset!
                    SlugpupTumble(plr);
                obj.LoseAllStuckObjects();
                //skip player and energy cell
                if (obj.realizedObject == null || obj.creatureTemplate.type == CreatureTemplate.Type.Slugcat)
                {
                    continue;
                }
                AbstractCreature objCopy = SaveState.AbstractCreatureFromString(obj.world, SaveState.AbstractCreatureToStringSingleRoomWorld(obj), true);
                
                //skip if copy failed :(
                if (objCopy == null)
                {
                    Debug.Log("SLUGPUP SAFARI (creatures): " + obj.realizedObject.ToString() + " failed to copy and is null");
                    continue;
                }
                else
                    obj.Destroy();
                objCopy.Abstractize(objCopy.pos);
                objCopy.Move(new WorldCoordinate(room.world.GetAbstractRoom("MS_bitterstart").index, 35 + offset, 13, -1));
                //force pup positions
                if (objCopy.realizedObject is Player)
                {
                    int foodToAdd = (objCopy.realizedObject as Player).MaxFoodInStomach - (objCopy.realizedObject as Player).CurrentFood;

                    (objCopy.realizedObject as Player).SuperHardSetPosition(new Vector2(35, 13) + Custom.RNV());

                }

                Debug.Log("SLUGPUP SAFARI: Moving Creature - " + objCopy.ToString() + ", New Coord is " + objCopy.pos.ToString());
                offset++;

            }
            for (int i = 0; i < room.abstractRoom.entitiesInDens.Count; i++)
            {
                AbstractCreature obj = room.abstractRoom.entitiesInDens[i] as AbstractCreature;
                if (obj.realizedObject is Player plr) //ensure all slugonback data is reset!
                    SlugpupTumble(plr);
                obj.LoseAllStuckObjects();
                //skip player and energy cell
                if (obj.realizedObject == null || obj.creatureTemplate.type == CreatureTemplate.Type.Slugcat)
                {
                    continue;
                }
                AbstractCreature objCopy = SaveState.AbstractCreatureFromString(obj.world, SaveState.AbstractCreatureToStringSingleRoomWorld(obj), true);

                //skip if copy failed :(
                if (objCopy == null)
                {
                    Debug.Log("SLUGPUP SAFARI (entities in dens): " + obj.realizedObject.ToString() + " failed to copy and is null");
                    continue;
                }
                else
                    obj.Destroy();
                objCopy.Abstractize(objCopy.pos);
                objCopy.Move(new WorldCoordinate(room.world.GetAbstractRoom("MS_bitterstart").index, 35 + offset, 13, -1));
                //force pup positions
                if (objCopy.realizedObject is Player)
                {
                    int foodToAdd = (objCopy.realizedObject as Player).MaxFoodInStomach - (objCopy.realizedObject as Player).CurrentFood;

                    (objCopy.realizedObject as Player).SuperHardSetPosition(new Vector2(35, 13) + Custom.RNV());

                }

                Debug.Log("SLUGPUP SAFARI: Moving Den Creature - " + objCopy.ToString() + ", New Coord is " + objCopy.pos.ToString());
                offset++;

            }
            return offset;
           
        }*/
        int moveFromHeart(Room room, int offset) //TODO: finish rewriting this
        {
            /*for (int i = 0; i < room.abstractRoom.entities.Count; i++)
            {
                AbstractPhysicalObject obj = room.abstractRoom.entities[i] as AbstractPhysicalObject;
                if (obj.realizedObject is Player plr) //ensure all slugonback data is reset!
                    SlugpupTumble(plr);
                obj.LoseAllStuckObjects();
                //skip player and energy cell
                if (obj.realizedObject == null || (obj.realizedObject is EnergyCell cell && cell.stage >= 0))
                {
                    continue;
                }
                AbstractPhysicalObject objCopy = SaveState.AbstractPhysicalObjectFromString(obj.world, obj.ToString());
                if (objCopy == null)    //skip if copy failed :(
                {
                    Debug.Log("SLUGPUP SAFARI (entities): " + obj.realizedObject.ToString() + " failed to copy and is null");
                    continue;
                }
                obj.Destroy();
                objCopy.Abstractize(objCopy.pos);
                objCopy.Move(new WorldCoordinate(room.world.GetAbstractRoom("MS_bitterstart").index, 35 + offset, 13, -1));
                if (objCopy.realizedObject is Player copyPlr)
                {
                    copyPlr.SuperHardSetPosition(new Vector2(35, 13) + Custom.RNV());
                }
                Debug.Log("SLUGPUP SAFARI: Moving Obj - " + objCopy.ToString() + ", New Coord is " + objCopy.pos.ToString());
                offset++;
            }*/
            MoveEntitiesToBitterHeart(room.abstractRoom.entities, room, ref offset);
            //MoveAbsCreaturesToBitterHeart(room.abstractRoom.creatures, room, ref offset);
            MoveEntitiesToBitterHeart(room.abstractRoom.entitiesInDens, room, ref offset);

            return offset;

        }
        //TODO: find root cause of doublespeed on warping without exiting
        void MoveAbsObjToBitterHeart(AbstractPhysicalObject obj, Room room, ref int offset)
        {
            if (obj?.realizedObject is Player plr) //ensure all slugonback data is reset!
                SlugpupTumble(plr);
            obj?.LoseAllStuckObjects();

            //skip player and energy cell
            if (obj?.realizedObject == null || (obj is AbstractCreature crit && crit.creatureTemplate.type == CreatureTemplate.Type.Slugcat) || 
                (obj.realizedObject is EnergyCell cell && cell.stage >= 0))
                return;

            bool isCreature = obj is AbstractCreature;

            AbstractPhysicalObject objCopy;
            if (isCreature)
                objCopy = SaveState.AbstractCreatureFromString(obj.world, SaveState.AbstractCreatureToStringSingleRoomWorld(obj as AbstractCreature), true);
            else
                objCopy = SaveState.AbstractPhysicalObjectFromString(obj.world, obj.ToString());
            //skip if copy failed :(
            if (objCopy == null)
            {
                Debug.Log("SLUGPUP SAFARI (entities): " + obj.realizedObject.ToString() + " failed to copy and is null");
                return;
            }
            else
                obj.Destroy();
            objCopy.Abstractize(objCopy.pos);
            objCopy.Move(new WorldCoordinate(room.world.GetAbstractRoom("MS_bitterstart").index, 35 + offset, 13, -1));
            if (objCopy.realizedObject is Player copyPlr)
            {
                Debug.Log("SLUGPUP SAFARI: Setting Position of Slugpup - " + objCopy.ToString());
                copyPlr.SuperHardSetPosition(new Vector2(35, 13) + Custom.RNV());
            }
            Debug.Log("SLUGPUP SAFARI: Moving Entity - " + objCopy.ToString() + ", New Coord is " + objCopy.pos.ToString());
            offset++;
        }
        void MoveEntitiesToBitterHeart(List<AbstractWorldEntity> entities, Room room, ref int offset)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                AbstractPhysicalObject obj = entities[i] as AbstractPhysicalObject;
                MoveAbsObjToBitterHeart(obj, room, ref offset);
            }
        }
        void MoveAbsCreaturesToBitterHeart(List<AbstractCreature> creatures, Room room, ref int offset)
        {
            for (int i = 0; i < creatures.Count; i++)
            {
                MoveAbsObjToBitterHeart(creatures[i], room, ref offset);
            }
        }

        void slugOnBackUpdateHook(On.Player.SlugOnBack.orig_Update orig, Player.SlugOnBack self, bool eu)
        {
            if (self.slugcat != null)
            {
                //iterate over grasps
                for (int i = 0; i < 2; i++)
                {
                    if (DoIHaveASlugInThisGrasp(self.owner, i) && self.counter > 10)
                    {
                        int pupTowerSize = 0;
                        //reset grab counter
                        self.counter = 0;
                        self.increment = false;
                        Player slugInHand = (Player) self.owner.grasps[i].grabbed;
                        Player nextSlug = self.slugcat;
                        //find the topmost slug
                        if (!nextSlug.dead||self.owner.CanIPutDeadSlugOnBack(nextSlug))
                        {
                            //ensure Player.SlugOnBack != null
                            if (nextSlug.slugOnBack == null)
                            {
                                nextSlug.slugOnBack = new Player.SlugOnBack(nextSlug);
                                nextSlug.slugOnBack = new Player.SlugOnBack(nextSlug);
                                pupTowerSize++;

                            }
                            while (DoIHaveASlugOnMyBack(nextSlug))
                            {
                                pupTowerSize++;
                                nextSlug = nextSlug.slugOnBack.slugcat;
                                //pupTowerSize++;
                                if (nextSlug.slugOnBack == null)
                                {
                                    nextSlug.slugOnBack = new Player.SlugOnBack(nextSlug);
                                    nextSlug.slugOnBack = new Player.SlugOnBack(nextSlug);
                                    pupTowerSize++;

                                }
                            }
                        }
                        //Debug.Log("SLUGUP SAFARI:\n\tStack size= " + pupTowerSize + "\n\tMax stack is infinite= " + OptionsMenu.infinitePupStack.Value + "\n\tMax stack value= " + OptionsMenu.maxStack.Value);
                        //remove slug from hand and place it at the top of the stack
                       if (OptionsMenu.infinitePupStackOption.GetValue() || pupTowerSize + 1 < OptionsMenu.maxStackOption.GetValue())
                        {
                            nextSlug.slugOnBack.SlugToBack(slugInHand);
                            self.owner.ReleaseGrasp(i);
                            AdjustTower(self.owner);
                        }

                        
                        
                    }
                }
            }
            orig(self, eu);
        }

        private void grabUpdateHook(On.Player.orig_GrabUpdate orig, Player self, bool eu)
        {
            bool shouldIIncrement = false;
            for (int n = 0; n < 2; n++)
            {
                if (DoIHaveASlugNPCInThisGrasp(self, n))
                {
                    Player heldPlayer = self.grasps[n].grabbed as Player; // self.grasps[n] can be null, hence the nested if statements
                    if (!heldPlayer.dead || self.CanIPutDeadSlugOnBack(heldPlayer))
                    {
                        if (self.input[0].pckp)
                        {
                            //confiscate item from slug in hand with grab + up
                            shouldIIncrement = true;
                            if (self.input[0].y == 1 && heldPlayer.grasps[0] != null)
                            {
                                Debug.Log("Confiscating " + heldPlayer.grasps[0].grabbed.ToString() + " from " + heldPlayer.ToString());
                                heldPlayer.ReleaseGrasp(0);
                            }
                        }
                        break;
                    }
                }
            }
            orig(self, eu);
            //grab counter stuff
            if (self.slugOnBack != null && !self.slugOnBack.increment && shouldIIncrement)
                self.slugOnBack.increment = true;
            if(self.spearOnBack != null && AmIASlugpupOnHead(self))
                self.spearOnBack.increment = false;

            //THAT NPC CHECK MUST NOT BE MOVED EVER OR YOU WILL FEEL TRUE PAIN
            // TODO: make item passing work for non npcs and clean up this check
            if (OptionsMenu.keepItemEnabledOption.GetValue() && OptionsMenu.itemPassingOption.GetValue() && !self.isNPC && self.onBack==null)
            {
                if (IsUpPressed(self))
                {
                    //Debug.Log("-----PLAYER NUMBER: " + self.playerState.playerNumber + "'s Pass up counter: " + self.getFieldtripPlayerVals().moveItemCounter);
                    //recursively move items upwards, starting at the top
                    //must only affect player and npcs, not other players
                    //only pass if next slug has a free hand
                    //check main hand and then backspear
                    //Debug.Log("Up Pressed!");
                    if(self.getFieldtripPlayerVals().moveItemCounter > 5)
                    {
                        self.getFieldtripPlayerVals().moveItemCounter = 0;
                        moveItemsUp(self);
                    }
                    self.getFieldtripPlayerVals().moveItemCounter++;
                }
                else if (IsDownPressed(self))
                {
                    //move items downwards, starting at the bottom
                    //must only affect player and npcs, not other players
                    //only pass if next slug has a free hand
                    //check main hand and then backspear
                    if (self.getFieldtripPlayerVals().moveItemCounter > 5)
                    {
                        self.getFieldtripPlayerVals().moveItemCounter = 0;
                        Player curr = GetPassCandidate(self);
                        Player next = self;
                        while (curr!=null)
                        {
                            if (next.grasps[0] == null && (!next.isNPC || !DoIHaveASpearOnMyBack(next)))
                            {
                                if (curr.grasps[0] != null)
                                {
                                    PhysicalObject obj = curr.grasps[0].grabbed;
                                    curr.ReleaseGrasp(0);
                                    if(next.CanIPickThisUp(obj))
                                        next.SlugcatGrab(obj, 0);
                                    else
                                        curr.SlugcatGrab(obj, 0);
                                }
                                else if (curr.isNPC && DoIHaveASpearOnMyBack(curr))
                                {
                                    PhysicalObject obj = curr.spearOnBack.spear;
                                    curr.spearOnBack.DropSpear();
                                    if (next.CanIPickThisUp(obj))
                                        next.SlugcatGrab(obj, 0);
                                    else
                                        curr.spearOnBack.SpearToBack(obj as Spear);
                                }
                            }
                            next = curr;
                            curr = GetPassCandidate(curr);
                        }
                    }
                    self.getFieldtripPlayerVals().moveItemCounter++;
                }
                else
                    self.getFieldtripPlayerVals().moveItemCounter = 0;

            }

        }
        void moveItemsUp(Player curr)
        {
            Player next = GetPassCandidate(curr);
            if (next == null)
                return;

            moveItemsUp(next);

            if (next.grasps[0] == null && (!next.isNPC || !DoIHaveASpearOnMyBack(next)))
            {
                if (curr.grasps[0] != null)
                {
                    PhysicalObject obj = curr.grasps[0].grabbed;
                    curr.ReleaseGrasp(0);
                    if (next.CanIPickThisUp(obj))
                        next.SlugcatGrab(obj, 0);
                    else
                        curr.SlugcatGrab(obj, 0);
                }
                else if (curr.isNPC && DoIHaveASpearOnMyBack(curr))
                {
                    PhysicalObject obj = curr.spearOnBack.spear;
                    curr.spearOnBack.DropSpear();
                    if (next.CanIPickThisUp(obj))
                        next.SlugcatGrab(obj, 0);
                    else
                        curr.SlugcatGrab(obj, 0);
                }
            }
            
        }

        private void slugToHandHook(On.Player.SlugOnBack.orig_SlugToHand orig, Player.SlugOnBack self, bool eu)
        {
            Player slugToHand = self.slugcat;
/*            if (slugToHand != null &&amIOnTheWatcher(slugToHand) && slugToHand.isCamo && slugToHand.SlugCatClass != SlugcatStats.Name.Night)
                return;*/
            orig(self, eu);
            if (slugToHand != null && !self.HasASlug && slugToHand.slugOnBack != null && slugToHand.slugOnBack.HasASlug)
            {
                self.SlugToBack(slugToHand.slugOnBack.slugcat);
                slugToHand.slugOnBack.DropSlug();
            }
            if (slugToHand.isCamo)
                slugToHand.ToggleCamo();
        }
        private void SlugNPCUpdateHook_On(On.MoreSlugcats.SlugNPCAI.orig_Update orig, SlugNPCAI self)
        {
            if (self.behaviorType != null && self.behaviorType == SlugNPCAI.BehaviorType.OnHead && self.cat != null)
            {
                if (self.cat.animation == Player.AnimationIndex.VineGrab && OptionsMenu.preventDraggingVinesOption.GetValue())
                    self.cat.animation = Player.AnimationIndex.None;
                if (DoIHaveSomethingInThisGrasp(self.cat, 0))
                {
                    if (self.cat.grasps[0].grabbed is Spear && OptionsMenu.allowBackspearOption.GetValue())
                    {
                        if (self.cat.spearOnBack == null)
                        {
                            self.cat.spearOnBack = new Player.SpearOnBack(self.cat);
                        }
                        self.cat.spearOnBack.SpearToBack(self.cat.grasps[0].grabbed as Spear);
                    }
                    else if (self.cat.grasps[0].grabbed is Creature && !(self.cat.Grabability(self.cat.grasps[0].grabbed) == Player.ObjectGrabability.OneHand || self.cat.grasps[0].grabbed is Barnacle))
                    {
                        self.cat.ReleaseGrasp(0);
                        Debug.Log("Pup releasing invalid creature");
                    }
                }
            }
            else if (self.behaviorType!=null && self.behaviorType != SlugNPCAI.BehaviorType.OnHead)
            {
                if (DoIHaveASpearOnMyBack(self.cat))
                    self.cat.spearOnBack.SpearToHand(true);
                if (DoIHaveASlugOnMyBack(self.cat))
                    SlugpupTumble(self.cat);
            }
            //Debug.Log("ANIMINDEX: "+self.cat.animation.ToString());

            orig(self);
            //slugNPCInputPrinter(self);
        }

        private void passingGrabHook(On.MoreSlugcats.SlugNPCAI.orig_PassingGrab orig, SlugNPCAI self)
        {
 
            if (OptionsMenu.allowGrabbingFoodOption.GetValue() && self.behaviorType == SlugNPCAI.BehaviorType.OnHead && (self.cat.grasps[0] == null || OptionsMenu.canDropForFoodOption.GetValue()))
            {
                //TODO make this not awful
                if (self.itemTracker.ItemCount > 0)
                {
                    for (int j = 0; j < self.itemTracker.ItemCount; j++)
                    {
                        PhysicalObject realizedObject = self.itemTracker.GetRep(j).representedItem.realizedObject;
                        if (self.CanGrabItem(realizedObject) && realizedObject.grabbedBy.Count == 0 && realizedObject is IPlayerEdible)
                        {
                            if (self.WantsToEatThis(realizedObject) && (self.cat.grasps[0] == null || !self.WantsToEatThis(self.cat.grasps[0].grabbed)) && (!(realizedObject is OracleSwarmer) || self.NeuronsLegal()) && (!(realizedObject is SSOracleSwarmer) || OptionsMenu.allowGrabbing5PNeuronsOption.GetValue()) && (!(realizedObject is Mushroom) || OptionsMenu.allowGrabbingShroomsOption.GetValue()) && (!(realizedObject is KarmaFlower) || OptionsMenu.allowGrabbingKarmaFlowersOption.GetValue()))
                            {
                                //Debug.Log("Slugpup_Safari: " + self.cat.ToString() + " grabbing " + realizedObject.ToString());
                                self.cat.NPCForceGrab(realizedObject);
                                ReceiveSnack(self.cat);
                                break;
                            }
                        }
                    }
                }
                if (self.tracker.CreaturesCount > 0)
                {
                    for (int k = 0; k < self.tracker.CreaturesCount; k++)
                    {
                        Creature realizedCreature = self.tracker.GetRep(k).representedCreature.realizedCreature;
                        if (self.CanGrabItem(realizedCreature) && realizedCreature.grabbedBy.Count == 0)
                        {
                            if (self.WantsToEatThis(realizedCreature) && (self.cat.grasps[0] == null || !self.WantsToEatThis(self.cat.grasps[0].grabbed)))
                            {
                                Creature mostAttractivePrey = self.preyTracker?.MostAttractivePrey?.representedCreature?.realizedCreature;
                                if ((realizedCreature == null || realizedCreature.dead || self.creature.personality.sympathy <= 0.8f) 
                                    && ((self.cat.Grabability(realizedCreature) == Player.ObjectGrabability.OneHand && 
                                    (OptionsMenu.allowGrabbingNoodlefliesOption.GetValue() || !(realizedCreature is SmallNeedleWorm)) && 
                                    (OptionsMenu.allowGrabbingCentipedesOption.GetValue() || !(mostAttractivePrey != null && (mostAttractivePrey is Centipede))) && 
                                    (OptionsMenu.allowGrabbingTardigradesOption.GetValue() || !(mostAttractivePrey != null && (mostAttractivePrey is Tardigrade)))) || 
                                    (realizedCreature is Barnacle && !(realizedCreature as Barnacle).hasShell)))
                                {
                                    self.cat.NPCForceGrab(realizedCreature);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            orig(self);
        }
        private void SlugNPCUpdateHook(ILContext il)
        {
            try
            {
                //put cursor after releasegrasp and get_cat is called
                ILCursor c = new ILCursor(il);
                c.GotoNext(i => i.MatchLdsfld<SlugNPCAI.BehaviorType>("OnHead"));
                c.GotoNext(i => i.MatchCall<SlugNPCAI>("get_cat"));

                //hope this doesn't break
                c.Emit(OpCodes.Pop);

                //put place holder after release grasp
                ILCursor placeholder = new ILCursor(c);
                placeholder.GotoNext(i => i.MatchCallvirt<Creature>("ReleaseGrasp"));
                placeholder.Index++;

                //make label after releasegrasp
                var label = il.DefineLabel();
                placeholder.MarkLabel(label);                
                c.EmitDelegate<Func<bool>>(() => OptionsMenu.keepItemEnabledOption.GetValue());
                c.Emit(OpCodes.Brtrue_S, label);
                c.Emit(OpCodes.Ldarg_0);
            }
            catch (Exception e)
            {
                base.Logger.LogError("SlugNPCUpdateHook encountered an error: "+e);
                throw;
            }
        }

        private void grabUpdateILHook(ILContext il)
        {
            //  todo: https://github.com/pkuyo/Custom-Slugcat-Utils/blob/master/CustomSlugcatUtils/Hooks/CustomEdibleHooks.cs
            //this prevents throwing pups
            try
            {
                ILCursor c = new ILCursor(il);
                c.GotoNext(i => i.MatchCallvirt<Player.SlugOnBack>("SlugToHand"));
                ILCursor placeholder = new ILCursor(c);
                c.GotoPrev(i => i.MatchLdfld<Player.SlugOnBack>("slugcat"));
                c.Index -= 2;
                placeholder.GotoNext(i => i.MatchLdfld<Player>("wantToPickUp"));
                placeholder.Index--;
                var label = il.DefineLabel();
                placeholder.MarkLabel(label);
                c.EmitDelegate<Func<bool>>(() => OptionsMenu.noThrowPupsOption.GetValue());
                c.Emit(OpCodes.Brtrue_S, label);
                var label2 = il.DefineLabel();
                Func<Instruction, bool>[] array = new Func<Instruction, bool>[3];
                array[0] = ((Instruction i) => i.MatchRet());
                array[1] = ((Instruction i) => i.MatchLdarg(0));
                array[2] = ((Instruction i) => i.MatchLdfld<Player>("pickUpCandidate"));
                c.GotoNext(MoveType.After, array);
                c.Index++;
                placeholder.Index = c.Index;
                placeholder.GotoNext(i => i.MatchRet());
                placeholder.MarkLabel(label2);
                c.Emit(OpCodes.Ldarg_0);
                //check this for player shenanigans
                c.EmitDelegate<Func<Player, bool>>((slugcat) =>
                {
                    if (slugcat.isNPC && !slugcat.safariControlled)
                    {
                        return true;
                    }
                    return false;
                });
                c.Emit(OpCodes.Brtrue_S, label2);


            }
            catch (Exception e)
            {
                base.Logger.LogError("grabUpdateILHook encountered an error: " + e);
                throw;
            }
        }
        
        private void slugNPCMoveHook(ILContext il)
        {
            
            try
            {
                ILCursor c = new ILCursor(il);
                c.GotoNext(i => i.MatchLdsfld<SlugNPCAI.BehaviorType>("OnHead"));
                c.GotoNext(i => i.MatchRet());
                c.Index--;
                //pop the Inputpackage so we can insert our own
                c.Emit(OpCodes.Pop);
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate<Func<SlugNPCAI, Player.InputPackage>>((ai) => 
                {
                    Player.InputPackage input = default(Player.InputPackage);
                    input.x = 0;
                    input.pckp = false;
                    if (ai.HasEdible() && !ai.IsFull)
                    {
                        input.pckp = true;
                    }
                    return input;
                });
            }
            catch (Exception e)
            {
                base.Logger.LogError("slugNPCMoveHook encountered an error: " + e);
                throw;
            }
        }
        
        private void slugOnBackUpdateILHook(ILContext il)
        {
            try
            {
                ILCursor c = new ILCursor(il);
                Func<Instruction, bool>[] array = new Func<Instruction, bool>[3];
                array[0] = ((Instruction i) => i.MatchLdarg(0));
                array[1] = ((Instruction i) => i.MatchLdfld<Player.SlugOnBack>("counter"));
                array[2] = ((Instruction i) => i.MatchLdcI4(20));
                c.GotoNext(MoveType.Before, array);
                c.Emit(OpCodes.Ldarg_0);
                ILCursor placeholder = new ILCursor(c);
                placeholder.GotoNext(i => i.MatchLdfld<Player.SlugOnBack>("slugcat"));
                placeholder.Index--;
                var label = il.DefineLabel();
                placeholder.MarkLabel(label);
                c.EmitDelegate<Func<Player.SlugOnBack, bool>>((slugcat) =>
                {
                    if (slugcat.owner.isNPC && slugcat.owner.AI != null && slugcat.owner.AI.behaviorType == SlugNPCAI.BehaviorType.OnHead)
                    {
                        return true;
                    }
                    return false;
                });
                c.Emit(OpCodes.Brtrue_S, label);
                /*c.GotoNext(MoveType.After,i => i.MatchIsinst("Player"));
                c.EmitDelegate<Func<object, object>>((val) =>
                {
                    if (OptionsMenu.maxStack.Value <= 0)
                        return null;
                    return val;
                });*/
            }
            catch (Exception e)
            {
                base.Logger.LogError("slugOnBackUpdateILHook encountered an error: " + e);
                throw;
            }
        }

        private void playerGraphicsMSCUpdateHook(ILContext il)
        {
            //prevents pups from retracting arm when holding item
            try
            {
                ILCursor c = new ILCursor(il);
                c.GotoNext(i => i.MatchRet());
                c.GotoPrev(i => i.MatchLdarg(0));
                c.Index++;
                ILCursor placeholder = new ILCursor(c);
                placeholder.GotoNext(i => i.MatchAdd());
                placeholder.Index-=2;
                var label = il.DefineLabel();
                placeholder.MarkLabel(label);
                c.Emit(OpCodes.Ldloc,10);
                //base.Logger.LogDebug(c);
                //base.Logger.LogDebug(placeholder);
                c.EmitDelegate<Func<PlayerGraphics, int, bool>>((slugcatGraphics, index) =>
                {
                    //slugcatGraphics.player.PyroDeath();
                    if (slugcatGraphics.player.grasps[index]!= null)
                    {
                        if (slugcatGraphics.player.isNPC)
                        {
                            slugcatGraphics.hands[index].mode = Limb.Mode.HuntRelativePosition;
                            slugcatGraphics.hands[index].relativeHuntPos = new Vector2(5f * ((index == 0) ? -1f : 1f), -10f);
                            return true;
                        }
                        else
                        {
                            slugcatGraphics.hands[index].mode = Limb.Mode.HuntRelativePosition;
                            slugcatGraphics.hands[index].relativeHuntPos = new Vector2(5f * ((index == 0) ? -5f : 5f), -10f);
                            return true;
                        }
                    }
                    return false;
                });
                c.Emit(OpCodes.Brtrue_S, label);
                c.Emit(OpCodes.Ldarg_0);
            }
            catch (Exception e)
            {
                base.Logger.LogError("playerGraphicsMSCUpdateHook encountered an error: " + e);
                throw;
            }
        }

        
    }
}
