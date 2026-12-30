using UnityEngine;

namespace ElementallisAP.Utils;

internal class SpriteOverride : MonoBehaviour
{
    /// <summary>
    /// The target <see cref="Sprite"/> that this override should use.
    /// </summary>
    public Sprite targetSprite;
    /// <summary>
    /// The <see cref="SpriteRenderer"/> this overrides is attached to.
    /// </summary>
    private SpriteRenderer _renderer;
    
    private void Awake()
    {
        // Retrieve the renderer this override is attached to and assign it
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        // Make sure that whenever the renderer tries to render a sprite, it is the configured target sprite
        if (_renderer && targetSprite && _renderer.sprite != targetSprite)
        {
            _renderer.sprite = targetSprite;
        }
    }
}
