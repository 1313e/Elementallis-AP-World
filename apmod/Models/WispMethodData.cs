namespace ElementallisAP.Models;

/// <summary>
/// Model holding the names of the methods of a wisp class.
/// </summary>
/// <param name="UpdateMethodName">Name of the method that performs the update of a wisp.</param>
/// <param name="LightTorchesMethodName">Name of the method that initiates the process of lighting all torches.</param>
/// <param name="LightTorchesImmediatelyMethodName">Name of the method that initiates the process of lighting all torches immediately.</param>
/// <param name="TorchesFieldName">Name of the field that holds the references to all ground <see cref="Torch"/>es.</param>
public readonly record struct WispMethodData(
    string UpdateMethodName,
    string LightTorchesMethodName,
    string LightTorchesImmediatelyMethodName,
    string TorchesFieldName
    );
