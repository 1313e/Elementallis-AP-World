using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding data regarding a single AP location that replaces a static <see cref="GameObject"/>.
/// </summary>
/// <param name="ObjectName">Name of <see cref="GameObject"/> being replaced.</param>
/// <param name="ObjectPosition">Position of <see cref="GameObject"/> being replaced.</param>
/// <param name="ColliderSize">Size to set for the <see cref="BoxCollider2D"/> on the replacement object.</param>
/// <param name="ColliderOffset">Offset to set for the <see cref="BoxCollider2D"/> on the replacement object.</param>
/// <param name="Index">Optionally the index of this location in the scene it appears in.</param>
/// <param name="ParentName">Optionally the name of the <see cref="GameObject"/> in the <see cref="Scene"/> to use as
/// the parent for the replacement object.</param>
public readonly record struct LocationReplacementData(
    string ObjectName,
    Vector2 ObjectPosition,
    Vector2 ColliderSize,
    Vector2 ColliderOffset,
    int Index = 0,
    string ParentName = ""
    );
