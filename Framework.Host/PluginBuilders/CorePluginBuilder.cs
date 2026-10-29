using Framework.Host.PlaginBuilders;
using Framework.Host.Plugins;

namespace Framework.Host.PluginBuilders;

public class CorePluginBuilder : PluginBuilderBase<CorePlugin>
{
    public override string PluginName => "Core";

    public override CorePlugin Build()
    {
        return new CorePlugin(configActions);
    }
}