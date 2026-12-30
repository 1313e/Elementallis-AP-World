using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using ElementallisAP.Archipelago;
using ElementallisAP.SceneEdits;
using ElementallisAP.Utils;
using HarmonyLib;
using UnityEngine;

namespace ElementallisAP;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
public class Plugin : BaseUnityPlugin
{
    public const string PluginGUID = "1313e.ElementallisAP";
    public const string PluginName = "ElementallisAP";
    public const string PluginVersion = "0.1.0";

    public const string ModDisplayInfo = $"{PluginName} v{PluginVersion}";
    private const string APDisplayInfo = $"Archipelago v{ArchipelagoClient.APVersion}";
    public static ManualLogSource BepinLogger;
    public static ArchipelagoClient ArchipelagoClient;

    /// <summary>
    /// List of all scenes in Elementallis that indicate the title screen.
    /// </summary>
    public static readonly string[] TitleScreenScenes = ["", "TitleScreen"];

    /// <summary>
    /// The sprite to use whenever an AP item is picked up.
    /// </summary>
    public static readonly Sprite APSprite = Array.Find(Resources.FindObjectsOfTypeAll<Sprite>(), s => s.name == "heartpiece_animated_0");  // TODO: Replace with an actual AP icon later

    /// <summary>
    /// Whether the effects and changes of the APMod should be applied.
    /// </summary>
    public static bool ApplyMod()
    {
        return ArchipelagoClient.Authenticated;
    }

    private void Awake()
    {
        // Plugin startup logic
        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
        SceneEditManager.Initialize();
        BepinLogger = Logger;
        ArchipelagoClient = new ArchipelagoClient();
        ArchipelagoConsole.Awake();

        ArchipelagoConsole.LogMessage($"{ModDisplayInfo} loaded!");
    }

    private void OnGUI()
    {
        if (!ArchipelagoClient.Authenticated && !TitleScreenScenes.Contains(GameManager.instance.activeScene)) return;
        
        // show the mod is currently loaded in the corner
        GUI.Label(new Rect(16, 16, 300, 20), ModDisplayInfo);
        ArchipelagoConsole.OnGUI();

        string statusMessage;
        // show the Archipelago Version and whether we're connected or not
        if (ArchipelagoClient.Authenticated)
        {
            // Make sure the cursor is visible while connected at all times
            UnityEngine.Cursor.visible = true;
            UnityEngine.Cursor.lockState = CursorLockMode.Confined;

            statusMessage = " Status: Connected";
            GUI.Label(new Rect(16, 50, 300, 20), APDisplayInfo + statusMessage);
        }
        else if (TitleScreenScenes.Contains(GameManager.instance.activeScene))
        {
            // Make sure the cursor is visible on the title screen
            UnityEngine.Cursor.visible = true;
            UnityEngine.Cursor.lockState = CursorLockMode.Confined;

            statusMessage = " Status: Disconnected";
            GUI.Label(new Rect(16, 50, 300, 20), APDisplayInfo + statusMessage);
            GUI.Label(new Rect(16, 70, 150, 20), "Host: ");
            GUI.Label(new Rect(16, 90, 150, 20), "Player Name: ");
            GUI.Label(new Rect(16, 110, 150, 20), "Password: ");

            ArchipelagoClient.ServerData.Uri = GUI.TextField(new Rect(150, 70, 150, 20),
                ArchipelagoClient.ServerData.Uri);
            ArchipelagoClient.ServerData.SlotName = GUI.TextField(new Rect(150, 90, 150, 20),
                ArchipelagoClient.ServerData.SlotName);
            ArchipelagoClient.ServerData.Password = GUI.TextField(new Rect(150, 110, 150, 20),
                ArchipelagoClient.ServerData.Password);

            // requires that the player at least puts *something* in the slot name
            if (GUI.Button(new Rect(16, 130, 100, 20), "Connect") &&
                !ArchipelagoClient.ServerData.SlotName.IsNullOrWhiteSpace())
            {
                ArchipelagoClient.Connect();
            }
        }
        else
        {
            // Hide the cursor (Elementallis default) if no longer on the title screen and also not connected
            UnityEngine.Cursor.visible = false;
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        }
        // this is a good place to create and add a bunch of debug buttons
    }

    private void Update()
    {
        // Process received items for the player
        ArchipelagoItemHandler.ProcessReceivedItems();
    }

    private void OnApplicationQuit()
    {
        // Forcefully kill the process to prevent Unity from hanging on the Archipelago client disconnect
        Process.GetCurrentProcess().Kill();
    }

    private void OnDestroy()
    {
        OnApplicationQuit();
    }
}
