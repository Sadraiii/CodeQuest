using System.Text.Json;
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

        Assert.All(await runner.GetRuntimesAsync(Ct), status => Assert.False(status.Available));
        js.Available = true;
        Assert.All(await runner.GetRuntimesAsync(Ct), status => Assert.True(status.Available));
        await runner.GetRuntimesAsync(Ct);

        Assert.Equal(4, js.Calls);
    }

    private sealed class FakeRunners : IJSRuntime
    {
        public bool Available { get; set; }

        public int Calls { get; private set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => InvokeAsync<TValue>(identifier, default, args);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Calls++;
            object reply = JsonSerializer.SerializeToElement(new { available = Available, description = "runtime" });
            return ValueTask.FromResult((TValue)reply);
        }
    }
}
