using UnityEngine;

namespace ElementallisAP.Utils;

internal class APLocationTouchTrigger : MonoBehaviour
{
    /// <summary>
    /// The AP location ID this trigger should send as a location when triggered.
    /// </summary>
    private long _apLocationId;

    /// <summary>
    /// The index belonging to this trigger.
    /// </summary>
    private int _index;

    /// <summary>
    /// Initializes this trigger with an AP location ID.
    /// </summary>
    /// <param name="apLocationId">The AP location ID this trigger should send as a location when triggered.</param>
    /// <param name="index">The index belonging to this trigger.</param>
    public void Initialize(long apLocationId, int index)
    {
        _apLocationId = apLocationId;
        _index = index;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If something else than the player is touching the trigger, return immediately
        if (!collision.GetComponent<PlayerController>()) return;
        
        // Send the location check to the Archipelago server
        Plugin.BepinLogger.LogInfo($"[APLocation] Picked up randomized item '{gameObject.scene.name}:{_index}' -> Sending location ID {_apLocationId}");
        Plugin.ArchipelagoClient.SendLocation(_apLocationId);
        
        // Trigger item sent animation
        Plugin.TriggerImportantItemAnimation(_apLocationId, true);
        
        // Make sure to save that this item was collected
        SYSManagers.instance.saveSystem.SaveState();
        
        // Destroy the parent of this object
        Destroy(gameObject);
    }
}
