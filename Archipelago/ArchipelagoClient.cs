using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using FlipwitchAP.Utils;
using FlipwitchAP.Data;
using static FlipwitchAP.Data.FlipwitchLocations;
using System.Collections.ObjectModel;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace FlipwitchAP.Archipelago;

public class ArchipelagoClient
{
    public const string APVersion = "0.6.7";
    public const string Game = "Flipwitch Forbidden Sex Hex";

    public static bool Authenticated;
    private bool _attemptingConnection;
    public bool AllowOutsideItems;
    private bool _allowCoroutines;

    public static ArchipelagoClient AP;
    public static readonly ArchipelagoData ServerData = new();
    private DeathLinkHandler _deathLinkHandler;
    private ArchipelagoSession _session;
    private static readonly Queue<ReceivedItem> ItemsToProcess = new();
    private readonly SortedDictionary<long, ArchipelagoItem> _locationTable = new() { };
    public readonly List<string> CutsceneIDsForTraps = new();
    public static bool IsInGame = false;
    public static bool PlayerWasDeathlinked = false;
    public bool FirstTimeWarp = false;
    public static bool PlayerDiedRestarting = false;
    
    
    /// <summary>
    /// call to connect to an Archipelago session. Connection info should already be set up on ServerData
    /// </summary>
    /// <returns></returns>
    public void Connect()
    {
        if (Authenticated || _attemptingConnection) return;
        _attemptingConnection = true;

        try
        {
            _session = ArchipelagoSessionFactory.CreateSession(ServerData.Uri);
            SetupSession();
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
        }
        TryConnect();
    }

    /// <summary>
    /// add handlers for Archipelago events
    /// </summary>
    private void SetupSession()
    {
        _session.MessageLog.OnMessageReceived += message => ArchipelagoConsole.LogMessage(message);
        _session.Items.ItemReceived += OnItemReceived;
        _session.Socket.ErrorReceived += OnSessionErrorReceived;
        _session.Socket.SocketClosed += OnSessionSocketClosed;
        _session.Locations.CheckedLocationsUpdated += OnCheckedLocationsUpdated;
    }


    /// <summary>
    /// attempt to connect to the server with our connection info
    /// </summary>
    private void TryConnect()
    {
        try
        {
            // it's safe to thread this function call but unity notoriously hates threading so do not use excessively
            ThreadPool.QueueUserWorkItem(
                _ => HandleConnectResult(
                    _session.TryConnectAndLogin(
                        Game,
                        ServerData.SlotName,
                        ItemsHandlingFlags.AllItems, // TODO make sure to change this line
                        new Version(APVersion),
                        password: ServerData.Password,
                        requestSlotData: true // ServerData.NeedSlotData
                    )));
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            HandleConnectResult(new LoginFailure(e.ToString()));
            _attemptingConnection = false;
        }
    }

    /// <summary>
    /// handle the connection result and do things
    /// </summary>
    /// <param name="result"></param>
    private void HandleConnectResult(LoginResult result)
    {
        string outText;
        if (result.Successful)
        {
            Plugin.Logger.LogInfo("Initial connection.  If you don't see \"HUMAN RIGHTS\" this part failed.");
            var success = (LoginSuccessful)result;
            if (!APVersionIsAcceptable(success.SlotData, out var apworldVersion))
            {
                var outMes = $"Version mismatch.  APWorld: {apworldVersion}, Client: {Plugin.PluginVersion}";
                ArchipelagoConsole.LogMessage(outMes);
                Authenticated = false;
                Disconnect();
                _attemptingConnection = false;
                return;
            }
            var seedBeforeSetup = ServerData.Seed;
            ServerData.SetupSession(success.SlotData);
            ServerData.SlotId = _session.ConnectionInfo.Slot;
            ServerData.TeamId = _session.ConnectionInfo.Team;
            if (ServerData.Seed != seedBeforeSetup) BuildLocationTable();
            BuildLocations(seedBeforeSetup);
            _deathLinkHandler = new(_session.CreateDeathLinkService(), ServerData.SlotName, ServerData.DeathLink);
            _session.Locations.CompleteLocationChecksAsync(ServerData.CheckedLocations.ToArray());
            outText = $"Successfully connected to {ServerData.Uri} as {ServerData.SlotName}!";
            SaveHelper.SaveCurrentConnectionData(ServerData.Uri, ServerData.SlotName, ServerData.Password);
            DialogueHelper.UpdateDialogueToHaveHints(SwitchDatabase.instance.dialogueManager);
            //GrabAllTrapOrientedCutscenes();
            Plugin.Logger.LogInfo("Starting Coroutines.");
            _allowCoroutines = true;
            SwitchDatabase.instance.StartCoroutine(HandleQueuedItems());
            SwitchDatabase.instance.StartCoroutine(ReceiveViolation());
            AP = this;
            Plugin.Logger.LogInfo("HUMAN RIGHTS!");
            Authenticated = true;
        }
        else
        {
            var failure = (LoginFailure)result;
            outText = $"Failed to connect to {ServerData.Uri} as {ServerData.SlotName}.";
            outText = failure.Errors.Aggregate(outText, (current, error) => current + $"\n    {error}");

            Plugin.Logger.LogError(outText);

            Authenticated = false;
            Disconnect();
        }
        ArchipelagoConsole.LogMessage(outText);
        _attemptingConnection = false;
    }

    private bool APVersionIsAcceptable(Dictionary<string, object> slotData, out string version)
    {
        var apworldVersion = (string)slotData["client_version"];
        var apworldVersionArray = apworldVersion.Split('.');
        var clientVersionArray = Plugin.PluginVersion.Split('.');
        if (apworldVersionArray[1] != clientVersionArray[1] || apworldVersionArray[0] != clientVersionArray[0])
        {
            version = apworldVersion;
            return false;
        }
        version = "";
        return true;
    }

    private void BuildLocations(int seed)
    {
        if (ServerData.Seed != seed)
        {
            // Scout unchecked locations
            var uncheckedLocationIDs = from locationID in _locationTable.Keys select locationID;
            var locations = _session.Locations.AllLocations;
            var locationIDs = uncheckedLocationIDs as long[] ?? uncheckedLocationIDs.ToArray();
            foreach (var location in locationIDs)
            {
                if (locations.Contains(location))
                {
                    continue;
                }
                Plugin.Logger.LogWarning($"There's a location you're trying to scout that isn't there!  Location: {location}");
            }
            Task<Dictionary<long, ScoutedItemInfo>> scoutedInfoTask = Task.Run(async () => await _session.Locations.ScoutLocationsAsync(false, locationIDs.ToArray()));
            //Task<LocationInfoPacket> locationInfoTask = Task.Run(async () => await Session.Locations.ScoutLocationsAsync(false, uncheckedLocationIDs.ToArray()));
            if (scoutedInfoTask.IsFaulted)
            {
                if (scoutedInfoTask.Exception != null)
                    Plugin.Logger.LogError(scoutedInfoTask.Exception.GetBaseException().Message);
                return;
            }
            var scoutedInfo = scoutedInfoTask.Result;

            foreach (var item in scoutedInfo.Values)
            {
                int locationID = (int)item.LocationId;
                _locationTable[locationID] = new ArchipelagoItem(item, false);
            }
            ServerData.ScoutedLocations = _locationTable;
        }
        Plugin.Logger.LogInfo("Done.");
    }

    private void BuildLocationTable()
    {
        List<long> locations = new();
        foreach (var location in APLocationData)
        {
            if (location.IgnoreLocationHandler)
            {
                continue;
            }
            if (location.PrimaryCallName.Contains("ChaosKey") && !ServerData.ShuffleChaosPieces)
            {
                continue;
            }

            if (FlipwitchItems.QuestItems.Contains(location.PrimaryCallName) && (ServerData.QuestForSex == ArchipelagoData.Quest.Off || ServerData.QuestForSex == ArchipelagoData.Quest.Sensei))
            {
                continue;
            }

            if (location.Type == QUEST && (ServerData.QuestForSex == ArchipelagoData.Quest.Off || ServerData.QuestForSex == ArchipelagoData.Quest.Sensei))
            {
                continue;
            }

            if (location.Type == SEX && ServerData.QuestForSex == ArchipelagoData.Quest.Off)
            {
                continue;
            }

            if (location.Type == GACHA && ServerData.Gachapon == ArchipelagoData.Gacha.Off)
            {
                continue;
            }

            if (location.Type == GACHAMACHINE && ServerData.Gachapon != ArchipelagoData.Gacha.All)
            {
                continue;
            }

            if (location.Type == SHOP && !ServerData.Shopsanity)
            {
                continue;
            }

            if (location.Type == STAT && !ServerData.Statshuffle)
            {
                continue;
            }

            if (location.Type == POT && !ServerData.Potsanity)
            {
                continue;
            }

            if (location.Type == WARP && ServerData.CrystalTeleport == ArchipelagoData.TeleportType.Off)
            {
                continue;
            }
            locations.Add((int)location.APLocationID);
        }

        foreach (var id in locations)
        {
            _locationTable[id] = null;
        }
    }

    /// <summary>
    /// something went wrong or we need to properly disconnect from the server. cleanup and re null our session
    /// </summary>
    private void Disconnect()
    {
        Plugin.Logger.LogDebug("disconnecting from server...");
        _session?.Socket.DisconnectAsync();
        _session = null;
        _allowCoroutines = false;
        Authenticated = false;
    }

    public void Cleanup()
    {
        if (Authenticated)
        {
            Disconnect();
        }
        
    }

    public void SendMessage(string message)
    {
        _session.Socket.SendPacketAsync(new SayPacket { Text = message });
    }

    /// <summary>
    /// we received an item so reward it here
    /// </summary>
    /// <param name="helper">item helper which we can grab our item from</param>
    private void OnItemReceived(ReceivedItemsHelper helper)
    {
        // Since we connect before picking a save, Index is always 0.  So this will always pull every item.
        // Once we get to a state where picking the save moves to connecting, we can move to less calls.
        var item = helper.DequeueItem();
        var receivedItem = new ReceivedItem(item, helper.Index);
        ItemsToProcess.Enqueue(receivedItem);
        ServerData.AddItemToItemCache(helper.Index, receivedItem);
        Plugin.Logger.LogInfo($"There are {ServerData.GetReceivedItemCount()} items stored to refer to later.");
    }

    private IEnumerator HandleQueuedItems()
    {
        while (_allowCoroutines)
        {
            while (PlayerDiedRestarting)
            {
                yield return null;
            }
            while (!ItemsToProcess.Any())
            {
                if (!_allowCoroutines)
                {
                    ItemsToProcess.Clear();
                    yield break;
                }

                yield return null;
            }
            if (SwitchDatabase.instance.getPlayerHealth() == 0)
            {
                yield return null;
            }
            while (SwitchDatabase.instance.gamePaused ||
                   SwitchDatabase.instance.dialogueManager.dialogueOrCutsceneOrIngameCutsceneInProgress() ||
                   SwitchDatabase.instance.isItemPopupActive() || !IsInGame)
            {
                yield return null;
            }

            var item = ItemsToProcess.Dequeue();
            Plugin.Logger.LogInfo($"Checking item {item.ItemName} with index {item.Index} and boolean AP_ItemReceived_{item.Index}");
            if (SwitchDatabase.instance.getBool($"AP_ItemReceived_{item.Index}"))
            {
                Plugin.Logger.LogInfo("Item already received.");
                continue;
            }

            Plugin.Logger.LogInfo("Giving item.");
            ItemHelper.GiveFlipwitchItem(item);
            GachaHelper.RefreshGachaTokenCount_WriteSpecialGachaInstead(SwitchDatabase.instance);
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void StartCoroutineToEnqueuePreviousItems()
    {
        SwitchDatabase.instance.StartCoroutine(ReAddAllPreviousChecksToEnqueueDueToDying());
    }

    public IEnumerator ReAddAllPreviousChecksToEnqueueDueToDying()
    {
        yield return new WaitForSeconds(2);
        var currentCache = ServerData.CurrentItemCache();
        foreach (var item in currentCache)
        {
            
            ItemsToProcess.Enqueue(item.Value);
        }

        yield return null;
    }
    

    /// <summary>
    /// something went wrong with our socket connection
    /// </summary>
    /// <param name="e">thrown exception from our socket</param>
    /// <param name="message">message received from the server</param>
    private void OnSessionErrorReceived(Exception e, string message)
    {
        Plugin.Logger.LogError(e);
        ArchipelagoConsole.LogMessage(message);
    }

    /// <summary>
    /// something went wrong closing our connection. disconnect and clean up
    /// </summary>
    /// <param name="reason"></param>
    private void OnSessionSocketClosed(string reason)
    {
        Plugin.Logger.LogError($"Connection to Archipelago lost: {reason}");
        Disconnect();
    }

    private void OnCheckedLocationsUpdated(ReadOnlyCollection<long> newCheckedLocations)
    {
        foreach (var location in newCheckedLocations)
        {
            if (ServerData.CheckedLocations.Contains(location))
            {
                continue;
            }
            ServerData.CheckedLocations.Add(location);
        }
    }

    public bool DetermineOwnerAndDirectlyGiveIfSelf(LocationData location, ArchipelagoItem item)
    {
        if (Authenticated) // If someone else's item an online, do the usual
        {
            _session.Locations.CompleteLocationChecks(location.APLocationID);
        }
        else if (!ServerData.CheckedLocations.Contains(location.APLocationID)) // Otherwise just save it for syncing later.
        {
            ServerData.CheckedLocations.Add(location.APLocationID);
        }
        return false;
    }

    public void GrabAllTrapOrientedCutscenes()
    {
        CutsceneIDsForTraps.Clear();
        foreach (var cutscene in SwitchDatabase.instance.cutsceneManager.cutscenes)
        {
            if (cutscene.cutsceneUnlockedID.Contains("Reward") && cutscene.animName.Contains("_0"))
            {
                CutsceneIDsForTraps.Add(cutscene.animName);
            }
        }
    }

    public List<ItemInfo> GetAllSentItems()
    {
        return _session.Items.AllItemsReceived.ToList();
    }


    public string GetPlayerNameFromSlot(int slot)
    {
        if (slot < 0) return "CheaterBozo";
        return _session.Players.GetPlayerName(slot);
    }

    public void SendLocation(long locationID)
    {
        _session.Locations.CompleteLocationChecks(locationID);
    }

    // Have a fallback.
    public bool IsLocationChecked(long locationID)
    {
        if (ServerData.CheckedLocations.Contains(locationID))
        {
            return true;
        }
        else if (_session.Locations.AllLocationsChecked.Contains(locationID))
        {
            return true;
        }
        return false;
    }

    public bool IsLocationChecked(string locationName)
    {
        var locationID = FlipwitchLocations.NameToLocation[locationName].APLocationID;
        return IsLocationChecked(locationID);
    }

    public List<long> AllLocationsCompletedNotedByServer()
    {
        return _session.Locations.AllLocationsChecked.ToList();
    }

    public void SendCurrentScene(string sceneName)
    {
        _session.DataStorage["FlipwitchZone_" + ServerData.TeamId.ToString() + "_" + ServerData.SlotId.ToString()] = sceneName;
    }

    public IEnumerator ReceiveViolation()
    {
        while (_allowCoroutines)
        {
            _deathLinkHandler.KillPlayer();
            yield return new WaitForSeconds(1f);
        }
        
    }

    public void KillEveryone()
    {
        _deathLinkHandler.SendDeathLink();
    }

    public void SendVictory()
    {
        _session.SetGoalAchieved();
    }
}