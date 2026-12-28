using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace CodeQuest.Runner.Wasm;

/// <summary>Finds the learner's line from a stack frame, for when the runtime leaves it out of the trace.</summary>
internal static class Symbols
{
    public static int? FindLine(Exception exception, Assembly assembly, byte[] symbols)
    {
        using var provider = MetadataReaderProvider.FromPortablePdbImage(ImmutableArray.Create(symbols));
        var reader = provider.GetMetadataReader();
        foreach (var frame in new StackTrace(exception).GetFrames())
        {
            if (frame.GetMethod() is not { } method || method.Module.Assembly != assembly) { continue; }

            var offset = frame.GetILOffset();
            if (offset == StackFrame.OFFSET_UNKNOWN) { continue; }

            var handle = MetadataTokens.MethodDefinitionHandle(method.MetadataToken & 0xFFFFFF);
            int? line = null;
            foreach (var point in reader.GetMethodDebugInformation(handle).GetSequencePoints())
            {
                if (point.Offset > offset) { break; }
                if (!point.IsHidden) { line = point.StartLine; }
            }

            if (line is not null) { return line; }
        }

        return null;
    }
}
