using Robust.Shared.Prototypes;

namespace Content.Client.Scene.Data;

[Prototype]
public sealed partial class ScenePrototype : SceneData, IPrototype
{
    [IdDataField] public string ID { get; private set; } = default!;
}

[Virtual, DataDefinition]
public partial class SceneData
{
    [DataField] public List<Dialog.Data.Dialog> Dialogs = new();
}