using VisualCode.Core.Localization;

namespace VisualCode.Core.Runtime;

public sealed class VisualCodeCapabilityRegistry
{
    private readonly Dictionary<string, VisualCodeCapability> _capabilities = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<VisualCodeCapability> Capabilities => _capabilities.Values;

    public void Register(VisualCodeCapability capability)
    {
        _capabilities[capability.Id] = capability;
    }

    public bool Contains(string capabilityId)
    {
        return _capabilities.ContainsKey(capabilityId);
    }

    public Task ExecuteAsync(string capabilityId, VisualCodeExecutionContext context, IReadOnlyDictionary<string, string> arguments)
    {
        if (!_capabilities.TryGetValue(capabilityId, out var capability))
            throw new InvalidOperationException(VisualCodeLocalizer.T("Runtime.UnknownCapability", capabilityId));

        return capability.ExecuteAsync(context, arguments);
    }
}
