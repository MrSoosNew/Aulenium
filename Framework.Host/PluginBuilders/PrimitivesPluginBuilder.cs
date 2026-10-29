using Framework.Host.Plugins;

namespace Framework.Host.PlaginBuilders;

public class PrimitivesPluginBuilder : PluginBuilderBase<PrimitivesPlugin>
{
    public override string PluginName => "Primitives";

    public override PrimitivesPlugin Build()
    {
        return new PrimitivesPlugin(configActions);
    }
}