using System.Text.Json;
using CodeQuest.Core.Coding;
using CodeQuest.Mobile.Services;
using Microsoft.JSInterop;

namespace CodeQuest.Tests.Mobile;

public sealed class JsCodeRunnerTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_runtime_that_failed_to_start_is_asked_again_and_a_working_one_is_not()
    {
        var js = new FakeRunners();
        var runner = new JsCodeRunner(js);

        // The web languages need no runtime to start, so only the other two are asked.
        async Task<IEnumerable<RuntimeStatus>> StartedAsync() => (await runner.GetRuntimesAsync(Ct)).Where(r => !r.Language.IsWeb());

        Assert.All(await StartedAsync(), status => Assert.False(status.Available));
        js.Available = true;
        Assert.All(await StartedAsync(), status => Assert.True(status.Available));
        await runner.GetRuntimesAsync(Ct);

        Assert.Equal(4, js.Calls);
    }

    [Fact]
    public async Task Stopping_a_run_tells_the_script_to_end_the_program()
    {
        var js = new FakeRunners { HangsOnRun = true };
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        var run = new JsCodeRunner(js).RunAsync(CodeLanguage.Python, "while True: pass", [""], stop.Token);

        await stop.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
        Assert.Contains("codeQuestRunners.python.stop", js.Identifiers);
    }

    private sealed class FakeRunners : IJSRuntime
    {
        public bool Available { get; set; }

        public int Calls { get; private set; }

        public bool HangsOnRun { get; init; }

        public List<string> Identifiers { get; } = [];

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => InvokeAsync<TValue>(identifier, default, args);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Calls++;
            Identifiers.Add(identifier);
            if (HangsOnRun && identifier.EndsWith(".run", StringComparison.Ordinal))
            {
                var never = new TaskCompletionSource<TValue>();
                cancellationToken.Register(() => never.TrySetCanceled(cancellationToken));
                return new ValueTask<TValue>(never.Task);
            }

            if (identifier.EndsWith(".stop", StringComparison.Ordinal)) { return ValueTask.FromResult(default(TValue)!); }

            object reply = JsonSerializer.SerializeToElement(new { available = Available, description = "runtime" });
            return ValueTask.FromResult((TValue)reply);
        }
    }
}
