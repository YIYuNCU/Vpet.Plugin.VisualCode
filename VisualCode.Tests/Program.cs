using VisualCode.Core.Model;
using VisualCode.Core.Localization;
using VisualCode.Core.Runtime;
using VisualCode.Core.Serialization;
using VisualCode.Core.Validation;

RoundTripSerializer();
ValidatorFindsMissingArguments();
InterpreterExecutesRegisteredCapability().GetAwaiter().GetResult();
LocalizerDefaultsToChinese();

Console.WriteLine("VisualCode 测试通过。");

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
        DisplayName = "说话",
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
        throw new InvalidOperationException("校验器没有报告缺失的 text 参数");
}

static async Task InterpreterExecutesRegisteredCapability()
{
    var called = false;
    var registry = new VisualCodeCapabilityRegistry();
    registry.Register(new VisualCodeCapability
    {
        Id = "vpet.log",
        DisplayName = "日志",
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
        throw new InvalidOperationException("解释器没有调用日志能力");
}

static void LocalizerDefaultsToChinese()
{
    AssertEqual(VisualCodeLanguage.ZhHans, VisualCodeLocalizer.Language, "默认语言");
    AssertEqual("错误", new VisualCodeValidationMessage { Level = "Error", Message = "测试" }.ToString().Split(':')[0], "错误等级翻译");
    AssertEqual("点击说话", VisualCodeScriptDocument.CreateDefault().Name, "默认脚本名称");
}

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"{name}: 期望 {expected}，实际 {actual}");
}
