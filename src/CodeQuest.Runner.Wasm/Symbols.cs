using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace CodeQuest.Runner.Wasm;

/// <summary>Finds the learner's line from a stack frame, for when the runtime leaves it out of the trace.</summary>
internal static class Symbols
{
    public static (string File, int Line)? FindLine(Exception exception, Assembly assembly, byte[] symbols)
    {
        using var provider = MetadataReaderProvider.FromPortablePdbImage(ImmutableArray.Create(symbols));
        var reader = provider.GetMetadataReader();
        foreach (var frame in new StackTrace(exception).GetFrames())
        {
            if (frame.GetMethod() is not { } method || method.Module.Assembly != assembly) { continue; }

            var offset = frame.GetILOffset();
            if (offset == StackFrame.OFFSET_UNKNOWN) { continue; }

            var handle = MetadataTokens.MethodDefinitionHandle(method.MetadataToken & 0xFFFFFF);
            (string, int)? place = null;
            foreach (var point in reader.GetMethodDebugInformation(handle).GetSequencePoints())
            {
                if (point.Offset > offset) { break; }
                if (!point.IsHidden) { place = (reader.GetString(reader.GetDocument(point.Document).Name), point.StartLine); }
            }

            if (place is not null) { return place; }
        }

        return null;
    }
}
