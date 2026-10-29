using Framework.Host.PlaginBuilders;
using Framework.Host.Plugins;

namespace Framework.Host.PluginBuilders;

public class WorldPluginBuilder : PluginBuilderBase<WorldPlugin>
{
    public override string PluginName => "World";

    public override WorldPlugin Build()
    {

        return new WorldPlugin(configActions);
    }
}