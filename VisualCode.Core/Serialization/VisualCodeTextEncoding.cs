using System.Text;

namespace VisualCode.Core.Serialization;

public static class VisualCodeTextEncoding
{
    public static Encoding Utf8 { get; } = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
}
