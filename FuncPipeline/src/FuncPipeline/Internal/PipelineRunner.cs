using Microsoft.Extensions.DependencyInjection;

namespace FuncPipeline.Internal;

internal class PipelineRunner
{
    private readonly IServiceScopeFactory? _serviceScopeFactory;
    private readonly Pipeline _pipeline;
    private readonly CancellationToken _cancellationToken;
    private readonly IServiceScope? _scope;

    internal PipelineRunner(Pipeline pipeline, PipelineRunContext? context, IServiceScopeFactory? serviceScopeFactory, CancellationToken cancellationToken = default, IServiceScope? scope = null)
    {
        _pipeline = pipeline;
        Context = context ?? new PipelineRunContext();
        _serviceScopeFactory = serviceScopeFactory;
        _cancellationToken = cancellationToken;
        _scope = scope;
    }

    internal PipelineRunContext Context { get; }

    public async Task RunFromAsync(int index)
    {
        if(index >= _pipeline.Functions.Length)
        {
            return;
        }

        IDelegateInvoker function = _pipeline.Functions[index];
        IServiceScope? scope = _pipeline.Options.ServiceScopePerFunction
            ? _serviceScopeFactory?.CreateScope()
            : _scope;
        try
        {
            var next = new Next(this, index + 1);
            await function.Invoke(scope, Context, next, _cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            if(_pipeline.Options.ServiceScopePerFunction)
            {
                if(scope is IAsyncDisposable asyncScope)
                {
                    await asyncScope.DisposeAsync().ConfigureAwait(false);
                }
                else
                {
                    scope?.Dispose();
                }
            }
        }
    }

    private sealed class Next(PipelineRunner runner, int index) : INext
    {
        public Task RunAsync() => runner.RunFromAsync(index);
    }
}
