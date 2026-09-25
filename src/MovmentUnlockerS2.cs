using SwiftlyS2.Shared;
using SwiftlyS2.Shared.Plugins;
namespace MovmentUnlockerS2;

[PluginMetadata(Id = "MovmentUnlockerS2", Version = "1.0.1", Name = "MovmentUnlockerS2", Author = "Source2ZE, ported by Slime to SwiftlyS2")]
public sealed class MovmentUnlockerS2(ISwiftlyCore core) : BasePlugin(core)
{
    public override void Load(bool hotReload)
    {
        Core.GameData.ApplyPatch("MovementUnlocker");
    }

    public override void Unload()
    {
    }
}