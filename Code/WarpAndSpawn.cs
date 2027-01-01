using Mono.Cecil.Cil;
using MonoMod.Cil;
using MoreSlugcats;
using RWCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Watcher;
using static FieldTrip.OptionCriterion;


namespace FieldTrip
{
    public partial class FieldTripMain
    {
        public void BindWarpingOnHooks()
        {
            On.MoreSlugcats.MSCRoomSpecificScript.LC_FINAL.Update += ArtiEnding_onHook;
            On.MoreSlugcats.MSCRoomSpecificScript.SL_AI_Behavior.Update += RivEnding_onHook;
            On.MoreSlugcats.MSCRoomSpecificScript.SpearmasterEnding.Update += SpearEnding_onHook;
            On.MoreSlugcats.MSCRoomSpecificScript.MS_bitterstart.Update += Bitterstart_onHook;
            On.MoreSlugcats.MSCRoomSpecificScript.MS_CORESTARTUPHEART.Update += CoreStart_onHook;
            On.MoreSlugcats.MSCRoomSpecificScript.MS_HEARTWARP.Update += HeartWarp_onHook;
            On.MoreSlugcats.MSCRoomSpecificScript.OE_CAVE03_warp.Update += OE_CAVE03_WarpUpdate_onHook;
            On.RainWorldGame.ExitToVoidSeaSlideShow += VoidEnd_onHook;
            On.SaveState.GrabSavedCreatures += GrabSavedCreatures_onHook;
            On.SaveState.GrabSavedObjects += GrabSavedObjects_onHook;
            On.Watcher.WarpPoint.NewWorldLoaded_Room += NewWorldLoaded_onHook;
            On.Watcher.WarpPoint.SpawnPendingObject += WatcherSpawnPendingObject_onHook;

            On.MoreSlugcats.MSCRoomSpecificScript.RoomWarp += TEMP_HOOK_RoomWarp;
        }

        private void TEMP_HOOK_RoomWarp(On.MoreSlugcats.MSCRoomSpecificScript.orig_RoomWarp orig, Player player, string newRoomName, WorldCoordinate specificCoord, bool releaseGrasps, bool finalize)
        {
            orig(player, newRoomName, specificCoord, releaseGrasps, finalize);
            Debug.Log("SLUGPUP SAFARI: Room Updates for " + player.ToString());

            if (player?.room.updateList is not null)
                foreach(UpdatableAndDeletable obj in player.room.updateList)
                {
                    if(obj is Creature crit)
                    Debug.Log(player.room.abstractRoom.name + ": " + crit.ToString());
                }
        }

        public void BindWarpingILHooks()
        {
            try
            {
                IL.MoreSlugcats.MSCRoomSpecificScript.MS_HEARTWARP.Update += HeartWarp_ilHook;
                IL.Watcher.WarpPoint.Update += WatcherWarpPointUpdate_ilHook;
            }
            catch (Exception ex)
            {
                Debug.Log(string.Format("Slugpup Safari: WarpAndSpawn IL ran into an init error", ex));
                base.Logger.LogError(ex);
            }

        }

        #region On Hooks
        private void ArtiEnding_onHook(On.MoreSlugcats.MSCRoomSpecificScript.LC_FINAL.orig_Update orig, MSCRoomSpecificScript.LC_FINAL self, bool eu)
        {
            orig(self, eu);
            //TODO: CLEAN THIS UP
            if (self.room.game.GetStorySession.saveState.deathPersistentSaveData.altEnding && !self.triggeredBoss && !self.endingTriggered && self.counter == 1)
                SpawnMyFriends(self.room, new Vector2(2700f, 500f));

        }
        private void RivEnding_onHook(On.MoreSlugcats.MSCRoomSpecificScript.SL_AI_Behavior.orig_Update orig, MSCRoomSpecificScript.SL_AI_Behavior self, bool eu)
        {
            //TODO: CLEAN THIS UP
            AbstractCreature firstAlivePlayer = self.room.game.FirstAlivePlayer;
            Player player = (self.room.game.Players.Count > 0 && firstAlivePlayer != null) ? (firstAlivePlayer.realizedCreature as Player) : null;

            if (self.counter < 40 && self.fadeIn == null)
                PlaceMyFriends(self.room, new Vector2(1530f, 155f));

            orig(self, eu);
        }
        private void SpearEnding_onHook(On.MoreSlugcats.MSCRoomSpecificScript.SpearmasterEnding.orig_Update orig, MSCRoomSpecificScript.SpearmasterEnding self, bool eu)
        {
            //TODO: CLEAN THIS UP
            string oldroom = SaveState.forcedEndRoomToAllowwSave;
            SaveState.forcedEndRoomToAllowwSave = self.room.abstractRoom.name;
            orig(self, eu);
            SpawnMyFriends(self.room, new Vector2(540f, 147f));
            SaveState.forcedEndRoomToAllowwSave = oldroom;
        }
        private void Bitterstart_onHook(On.MoreSlugcats.MSCRoomSpecificScript.MS_bitterstart.orig_Update orig, MSCRoomSpecificScript.MS_bitterstart self, bool eu)
        {
            //TODO: CLEAN THIS UP
            Vector2 coords = new Vector2(35, 15);
            Vector2 coordsCreature = new Vector2(700, 300);

            IntVector2 intCoords = new IntVector2(35, 15);
            AbstractCreature firstAlivePlayer = self.room.game.FirstAlivePlayer;
            Player player = (self.room.game.Players.Count > 0 && firstAlivePlayer != null) ? (firstAlivePlayer.realizedCreature as Player) : null;
            if (player != null && self.waitCounter > 0 && !player.inShortcut && player.firstChunk.pos.x <= 700f && self.room.game.cameras[0].currentCameraPosition == 0 && self.fadeIn == null)
            {
                self.room.game.SpawnCritters(self.room.game.GetStorySession.saveState.GrabSavedCreatures(firstAlivePlayer, self.room.ToWorldCoordinate(intCoords)), firstAlivePlayer);
                self.room.game.SpawnObjs(self.room.game.GetStorySession.saveState.GrabSavedObjects(firstAlivePlayer, self.room.ToWorldCoordinate(intCoords)));
                PlaceMyFriends(self.room, coordsCreature);
            }
            orig(self, eu);
        }
        private void CoreStart_onHook(On.MoreSlugcats.MSCRoomSpecificScript.MS_CORESTARTUPHEART.orig_Update orig, MSCRoomSpecificScript.MS_CORESTARTUPHEART self, bool eu)
        {
            //TODO: CLEAN THIS UP
            SaveState save = self.room.game.GetStorySession.saveState;
            Room room = self.room;
            if (self.primed && self.foundCell != null && self.foundCell.room == room && self.foundCell.usingTime > 0f && !save.miscWorldSaveData.moonHeartRestored)
            {
                orig(self, eu);
                save.BringUpToDate(room.game);
                AddItemsToPending(room.abstractRoom, save, false);
                AddCrittersToPending(room.abstractRoom, save, false);
                AddItemsToPending(room.world.GetAbstractRoom("MS_HEART"), save, false);
                AddCrittersToPending(room.world.GetAbstractRoom("MS_HEART"), save, false);
                save.denPosition = "MS_bitterstart";
                save.progression.SaveWorldStateAndProgression(false);
                save.pendingFriendCreatures.Clear();
                save.pendingObjects.Clear();
            }
            else
                orig(self, eu);
        }
        private void HeartWarp_onHook(On.MoreSlugcats.MSCRoomSpecificScript.MS_HEARTWARP.orig_Update orig, MSCRoomSpecificScript.MS_HEARTWARP self, bool eu)
        {
            //TODO: CLEAN THIS UP
            if (self.fadeOut != null && self.fadeOut.IsDoneFading() && !self.triggered && self.afterFadeTime > 119f)
                MoveToBitterStart(self.room);
            orig(self, eu);
        }
        private void OE_CAVE03_WarpUpdate_onHook(On.MoreSlugcats.MSCRoomSpecificScript.OE_CAVE03_warp.orig_Update orig, MSCRoomSpecificScript.OE_CAVE03_warp self, bool eu)
        {
            //TODO: CLEAN THIS UP
            // Remove pups before warp, otherwise suffer catastrophic consequences (game no worky)
            if (self.fadeOut != null && self.fadeOut.IsDoneFading() && !self.triggered) // only do it once or game explode (lag)
            {
                for (int l = 0; l < self.room.game.Players.Count; l++)
                {
                    Creature creature = self.room.game.Players[l].realizedCreature;
                    if (creature != null) SlugpupTumble(creature as Player);                        
                }
            }
            orig(self, eu);
        }
        private void VoidEnd_onHook(On.RainWorldGame.orig_ExitToVoidSeaSlideShow orig, RainWorldGame self)
        {
            // TODO: double check this
            if (self.manager.upcomingProcess == null && self.IsStorySession)
            {
                SaveState saveState = self.GetStorySession.saveState;
                if (saveState.getFieldtripSaveVals().pendingObjectsBak != null)
                    saveState.pendingObjects = saveState.getFieldtripSaveVals().pendingObjectsBak;
                if (saveState.getFieldtripSaveVals().pendingFriendsBak != null)
                    saveState.pendingFriendCreatures = saveState.getFieldtripSaveVals().pendingFriendsBak;
            }
            orig(self);
        }
        private List<string> GrabSavedCreatures_onHook(On.SaveState.orig_GrabSavedCreatures orig, SaveState self, AbstractCreature player, WorldCoordinate atPos)
        {
            // populate CWT
            self.getFieldtripSaveVals().pendingFriendsBak = new List<string>(self.pendingFriendCreatures);
            return orig(self, player, atPos);
        }
        private List<AbstractPhysicalObject> GrabSavedObjects_onHook(On.SaveState.orig_GrabSavedObjects orig, SaveState self, AbstractCreature player, WorldCoordinate atPos)
        {
            // populate CWT
            self.getFieldtripSaveVals().pendingObjectsBak = new List<string>(self.pendingObjects);
            return orig(self, player, atPos);
        }
        private void NewWorldLoaded_onHook(On.Watcher.WarpPoint.orig_NewWorldLoaded_Room orig, WarpPoint self, Room newRoom)
        {
            StoryGameSession session = self?.room?.game?.GetStorySession;
            if (session != null)
            {
                if (session.getFieldtripstoryGameSessionVals().pupStack != null)
                {
                    Debug.Log("SLUGPUP SAFARI: clear saved stack ");
                    session.getFieldtripstoryGameSessionVals().pupStack.Clear();
                }
                for (int i = 0; i < session.Players.Count; i++)
                {
                    Debug.Log("SLUGPUP SAFARI: saving stack of Player " + (i + 1) + "/" + session.Players.Count);
                    GrabStackForWarp(self.room.game.Players[i].realizedCreature as Player);
                    SlugpupTumble(self.room.game.Players[i].realizedCreature as Player);
                }
            }
            orig(self, newRoom);
        }
        private bool WatcherSpawnPendingObject_onHook(On.Watcher.WarpPoint.orig_SpawnPendingObject orig, WarpPoint self, AbstractPhysicalObject nextObject, bool immediateSpawn)
        {
            Player player = nextObject.realizedObject as Player;
            bool output = orig(self, nextObject, immediateSpawn);
            if (player != null && output)
            {
                ConsumeStackForWarp(player); // yummers
            }
            return output;
        }
        #endregion
        #region IL Hooks
        private void HeartWarp_ilHook(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            c.Index = c.Instrs.Count - 1;
            c.GotoPrev(MoveType.Before, i => i.MatchLdloc(7)); // ldloc 7 refers to flag3

            // we want to kill and maim the line below the call to set flag3 to true, since it gets called
            // on every player later

            // PS: oh yeah the line we want to murder to death is the initial RoomWarp call

            ILCursor placeholder = new ILCursor(c); // get to the good part already
            placeholder.GotoNext(MoveType.After, i => i.MatchCall(typeof(MSCRoomSpecificScript).GetMethod("RoomWarp")));
            var label = il.DefineLabel();
            placeholder.MarkLabel(label);

            c.Emit(OpCodes.Br, label);
        }
        private void WatcherWarpPointUpdate_ilHook(ILContext il)
        {
            // TODO: figure out why i put this here specifically
            try
            {
                ILCursor c = new ILCursor(il);
                c.GotoNext(MoveType.Before, i => i.MatchLdarg(0),
                    i => i.MatchLdfld<UpdatableAndDeletable>("room"),
                    i => i.MatchLdfld<Room>("game"),
                    i => i.Match(OpCodes.Callvirt));
                c.Index++;
                c.EmitDelegate((WarpPoint self) =>
                {
                    List<AbstractPhysicalObject> pending = self.room.game.GetStorySession.pendingWarpPointTransferObjects;
                    if (pending.Count == 0 || self.MyIdentifyingString() != self.room.game.GetStorySession.pendingWarpPointTransferId || !self.startedPendingSpawn)
                        return;

                    bool noScugs;
                    do
                    {
                        noScugs = true;
                        for (int i = 0; i < pending.Count; i++)
                        {
                            AbstractCreature creature = pending[i] as AbstractCreature;
                            if (creature != null && creature.creatureTemplate.type == MoreSlugcatsEnums.CreatureTemplateType.SlugNPC)
                            {
                                if (self.SpawnPendingObject(creature, false))
                                {
                                    base.Logger.LogMessage("Spawning " + creature.ToString() + " early");
                                    noScugs = false;
                                    pending.RemoveAt(i);
                                    break;
                                }

                            }
                        }
                    }
                    while (!noScugs);
                });
                c.Emit(OpCodes.Ldarg_0);


            }
            catch (Exception e)
            {
                base.Logger.LogError("WatcherWarpPointUpdate_ilHook encountered an error: " + e);
                throw;
            }
        }
        #endregion
        #region Misc
        void AddCrittersToPending(AbstractRoom room, SaveState save, bool eCell)
        {
            for (int n = 0; n < room.entities.Count; n++)
            {
                if (room.entities[n] is AbstractCreature obj && obj.creatureTemplate.type != CreatureTemplate.Type.Slugcat)
                {
                    save.pendingFriendCreatures.Add(SaveState.AbstractCreatureToStringStoryWorld(obj));
                    Debug.Log("SLUGPUP SAFARI: Saved critter manually - " + obj.ToString());
                }
            }
        }
        void AddItemsToPending(AbstractRoom room, SaveState save, bool eCell)
        {
            for (int n = 0; n < room.entities.Count; n++)
            {
                if (room.entities[n] is AbstractPhysicalObject obj && obj.type != AbstractPhysicalObject.AbstractObjectType.Creature && (eCell || obj.type != MoreSlugcatsEnums.AbstractObjectType.EnergyCell))
                {
                    save.pendingObjects.Add(obj.ToString());
                    Debug.Log("SLUGPUP SAFARI: Saved item manually - " + obj.ToString());
                }
            }
        }
        private void ConsumeStackForWarp(Player basePup)
        {
            StoryGameSession session = basePup.room.world.game.GetStorySession;
            if (basePup != null && session != null)
            {
                Debug.Log("SLUGPUP SAFARI: trying to stack -> " + basePup.ToString());
                List<Player> pupStack = session.getFieldtripstoryGameSessionVals().pupStack;
                if (DoIHaveASlugOnMyBack(basePup))
                    ConsumeStackForWarp(basePup.slugOnBack.slugcat);
                if (pupStack is null)
                    pupStack = new List<Player>();
                Debug.Log("\tpupStack queue length -> " + pupStack.Count());
                int index = pupStack.IndexOf(basePup);
                if (index <= 0)
                    Debug.Log("\tcannot stack -> " + basePup.ToString() + ", no base slug found (index:" + index + ")");
                if (index > 0 && pupStack[index - 1] != null && pupStack[index - 1].slugOnBack != null)
                {
                    Debug.Log("\tstacking -> " + basePup.ToString() + " onto " + pupStack[index - 1].ToString());
                    pupStack[index - 1].slugOnBack.SlugToBack(basePup);
                    pupStack.RemoveAt(index - 1);
                }
            }
        }
        private void GrabStackForWarp(Player basePup)
        {
            StoryGameSession session = basePup?.room?.world?.game?.GetStorySession;

            if (basePup != null && session != null)
            {
                if (DoIHaveASpearOnMyBack(basePup))
                    basePup.spearOnBack.DropSpear();

                Player nextPup = basePup.slugOnBack?.slugcat;
                if (nextPup != null || basePup.onBack != null)
                {
                    if (session.getFieldtripstoryGameSessionVals().pupStack is null)
                        session.getFieldtripstoryGameSessionVals().pupStack = new List<Player>();

                    Debug.Log("SLUGPUP SAFARI: queueing for stack -> " + basePup.ToString());
                    session.getFieldtripstoryGameSessionVals().pupStack.Add(basePup);
                    GrabStackForWarp(nextPup);
                }
            }
        }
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
        int MoveFromHeart(Room room, int offset) //TODO: finish rewriting this
        {
            MoveEntitiesToBitterHeart(room.abstractRoom.entities, room, ref offset);
            MoveEntitiesToBitterHeart(room.abstractRoom.entitiesInDens, room, ref offset);
            return offset;
        }
        void MoveToBitterStart(Room room)
        {
            //offset ensures coords are different
            int offset = 0;
            offset = MoveFromHeart(room.world.GetAbstractRoom("MS_HEART").realizedRoom, offset);
            MoveFromHeart(room.world.GetAbstractRoom("MS_CORE").realizedRoom, offset);
        }
        void PlaceFriend(Creature friend, Vector2 pos)
        {
            for (int i = 0; i < friend.bodyChunks.Count(); i++)
            {
                friend.bodyChunks[i].HardSetPosition(pos + Custom.RNV());
            }
        }
        void PlaceMyFriends(Room room, Vector2 pos)
        {
            int offset = 0;
            for (int m = 0; m < room.physicalObjects.Length; m++)
            {
                for (int n = 0; n < room.physicalObjects[m].Count; n++)
                {
                    PhysicalObject obj = room.physicalObjects[m][n].abstractPhysicalObject.realizedObject;
                    if (obj == null || (obj is Player player && !player.isNPC)) continue;

                    if (obj is Player realizedSlug && realizedSlug.isNPC)
                    {
                        SetSlugWithFullTummy(realizedSlug, pos);
                    }
                    else
                    {
                        offset++;
                        obj.abstractPhysicalObject.Move(new WorldCoordinate(room.abstractRoom.index, Mathf.RoundToInt(pos.x) + offset, Mathf.RoundToInt(pos.y), -1));
                    }
                }
            }
        }
        void SpawnMyFriends(Room room, Vector2 coord)
        {
            //Debug.Log("SLUGPUP SAFARI: Spawn my friends coords: " + coord.ToString());
            bool debug = RainWorld.ShowLogs;
            AbstractCreature firstAlivePlayer = room.game.FirstAlivePlayer;
            if (room.game.Players.Count > 0 && firstAlivePlayer != null && firstAlivePlayer.realizedCreature != null && firstAlivePlayer.realizedCreature.room == room)
            {
                Player player = firstAlivePlayer.realizedCreature as Player;
                if (room.game.GetStorySession.saveState.denPosition == room.abstractRoom.name && room.world.rainCycle.timer < 400)
                {
                    if (debug)
                        Debug.Log("Slugpup Safari: Handling Saved Creatures");

                    for (int i = 0; i < room.abstractRoom.creatures.Count; i++)
                    {
                        AbstractCreature abstractCrit = room.abstractRoom.creatures[i];
                        //skip player
                        if (abstractCrit.creatureTemplate.type == CreatureTemplate.Type.Slugcat)
                            continue;

                        Vector2 temp = coord + Custom.RNV();
                        IntVector2 intCoord = new IntVector2(Mathf.RoundToInt(temp.x), Mathf.RoundToInt(temp.y));

                        //set location
                        if (debug)
                            Debug.Log("Slugpup Safari: >>>>> Moving " + abstractCrit.ToString() + " to " + room.ToWorldCoordinate(intCoord).ToString());
                        abstractCrit.pos = room.ToWorldCoordinate(intCoord);
                        coord[1] += 1f;
                        //realize if not realized
                        if (abstractCrit.realizedCreature == null)
                        {
                            if (debug)
                                Debug.Log("Slugpup Safari: >>>>> SPAWNING " + abstractCrit.ToString());
                            abstractCrit.Realize();
                        }
                        if (abstractCrit.realizedCreature is Player realizedSlug && realizedSlug.isNPC)
                        {
                            SetSlugWithFullTummy(realizedSlug, coord);
                        }
                        else
                            PlaceFriend(room.abstractRoom.creatures[i].realizedCreature, coord + Custom.RNV());
                    }
                    if (debug)
                        Debug.Log("Slugpup Safari: Handled All Creatures");
                }
            }
        }
        #endregion
    }
}
