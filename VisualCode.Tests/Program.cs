using VisualCode.Core.Model;
using VisualCode.Core.Runtime;
using VisualCode.Core.Serialization;
using VisualCode.Core.Validation;

RoundTripSerializer();
ValidatorFindsMissingArguments();
InterpreterExecutesRegisteredCapability().GetAwaiter().GetResult();

Console.WriteLine("VisualCode tests passed.");

static void RoundTripSerializer()
{
    var document = VisualCodeScriptDocument.CreateDefault();
    var serialized = VisualCodeLpsSerializer.Serialize(document);
    var loaded = VisualCodeLpsSerializer.Deserialize(serialized);
    AssertEqual(document.Name, loaded.Name, "round trip name");
    AssertEqual(document.Event.Type, loaded.Event.Type, "round trip event");
    AssertEqual(document.Blocks.Count, loaded.Blocks.Count, "round trip blocks");
}

static void ValidatorFindsMissingArguments()
{
    var registry = new VisualCodeCapabilityRegistry();
    registry.Register(new VisualCodeCapability
    {
        Id = "vpet.say",
        DisplayName = "Say",
        ExecuteAsync = (_, _) => Task.CompletedTask
    });

    var validator = new VisualCodeValidator(registry);
    var document = new VisualCodeScriptDocument
    {
        Name = "Invalid",
        Blocks = [new VisualCodeBlock { Kind = VisualCodeBlockKind.Say }]
    };

    var messages = validator.Validate(document);
    if (!messages.Any(x => x.Message.Contains("text", StringComparison.OrdinalIgnoreCase)))
        throw new InvalidOperationException("validator did not report missing text argument");
}

static async Task InterpreterExecutesRegisteredCapability()
{
    var called = false;
    var registry = new VisualCodeCapabilityRegistry();
    registry.Register(new VisualCodeCapability
    {
        Id = "vpet.log",
        DisplayName = "Log",
        ExecuteAsync = (_, args) =>
        {
            called = args.TryGetValue("message", out var message) && message == "hello";
            return Task.CompletedTask;
        }
    });

    var document = new VisualCodeScriptDocument
    {
        Name = "Interpreter",
        Blocks =
        [
            new VisualCodeBlock
            {
                Kind = VisualCodeBlockKind.Log,
                Arguments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["message"] = "hello"
                }
            }
        ]
    };

    var context = new VisualCodeExecutionContext
    {
        ScriptName = document.Name,
        ModName = "TestMod",
        Capabilities = registry,
        Log = new VisualCodeRuntimeLog()
    };
    await new VisualCodeInterpreter().ExecuteAsync(document, context);
    if (!called)
        throw new InvalidOperationException("interpreter did not call log capability");
}

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
}
