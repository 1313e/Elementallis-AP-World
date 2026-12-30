using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using ElementallisAP.Archipelago;
using ElementallisAP.Patches;
using ElementallisAP.SceneEdits;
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
    public static Sprite APSprite
    {
        get
        {
            return Array.Find(Resources.FindObjectsOfTypeAll<Sprite>(), s => s.name == "manashard_animated_0");  // TODO: Replace with an actual AP icon later
        }
    }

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

    /// <summary>
    /// Trigger animation for the player holding the <see cref="APSprite"/> above their head and a textbox with the item
    /// they sent or received.
    /// </summary>
    /// <param name="apId">The ID corresponding to the location/item sent/received.</param>
    /// <param name="isLocation">Whether this is a location.</param>
    public static void TriggerImportantItemAnimation(long apId, bool isLocation)
    {
        // Stop time for the animation
        GameManager.instance.timeScale = 0f;
        Time.timeScale = 0f;
        var playerAnimations = SCNManagers.instance.player.playerAnimations;
        playerAnimations.anim.updateMode = AnimatorUpdateMode.UnscaledTime;

        // Play the important item sound effect
        SYSManagers.instance.sfxManager.PlayClip("ImportantItem");
        
        // Assign the APSprite to the player's item obtained animation sprite
        playerAnimations.itemObtainSprite.sprite = APSprite;
        playerAnimations.ImportantItemAnimation(true);
        
        // Register OnAPDialogEnded callback method for the dialog box closing
        var dialogBox = SCNManagers.instance.menu.GetComponentInChildren<StaticDialogBox>();
        dialogBox.onDialogEnded -= OnAPDialogEnded;
        dialogBox.onDialogEnded += OnAPDialogEnded;

        // Trigger the dialog box
        SCNManagers.instance.StartCoroutine(dialogBox.TriggerDialog(
            isLocation ? DialogManagerPatch.APLocationTag : DialogManagerPatch.APItemTag,
            apId.ToString(),
            0.5f
        ));
    }

    /// <summary>
    /// Callback method for when the dialog after sending/receiving an AP item ends.
    /// </summary>
    public static void OnAPDialogEnded(DialogBox dialogBox)
    {
        // Simply resume gameplay like normal when dialog box closes
        dialogBox.onDialogEnded -= OnAPDialogEnded;
        Time.timeScale = 1f;
        GameManager.instance.timeScale = 1f;
        SCNManagers.instance.player.playerAnimations.anim.updateMode = AnimatorUpdateMode.Normal;
        SCNManagers.instance.player.playerAnimations.itemObtainSprite.sprite = null;
        SCNManagers.instance.player.playerAnimations.ImportantItemAnimation(false);
    }
}
