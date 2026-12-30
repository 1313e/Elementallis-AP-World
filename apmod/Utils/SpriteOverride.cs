using System;
using UnityEngine;

namespace ElementallisAP.Utils;

internal class SpriteOverride : MonoBehaviour
{
    /// <summary>
    /// The <see cref="SpriteRenderer"/> this override is attached to.
    /// </summary>
    private SpriteRenderer _renderer;
    /// <summary>
    /// The target <see cref="Sprite"/> that this override should use.
    /// </summary>
    private Sprite _targetSprite;

    public void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Initializes this override with a target sprite.
    /// </summary>
    /// <param name="targetSprite">The target <see cref="Sprite"/> that this override should use.</param>
    public void Initialize(Sprite targetSprite)
    {
        _targetSprite = targetSprite;
        _renderer.sprite = _targetSprite;
    }

    private void LateUpdate()
    {
        // Make sure that whenever the renderer tries to render a sprite, it is the configured target sprite
        if (_targetSprite && _renderer.sprite != _targetSprite)
        {
            _renderer.sprite = _targetSprite;
        }
    }
}
