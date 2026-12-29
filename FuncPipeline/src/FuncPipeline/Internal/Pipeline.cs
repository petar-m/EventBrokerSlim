using System.Collections.Immutable;
using Microsoft.Extensions.DependencyInjection;

namespace FuncPipeline.Internal;

internal class Pipeline : IPipeline
{
    internal Pipeline(List<IDelegateInvoker> functions, PipelineRunOptions options)
    {
        ArgumentNullException.ThrowIfNull(functions, nameof(functions));
        Functions = functions.ToImmutableArray();
        Options = options;
    }

    public IServiceScopeFactory? ServiceScopeFactory { get; set; }

    public PipelineRunOptions Options { get; }

    public string? Name { get; internal set; }

    internal ImmutableArray<IDelegateInvoker> Functions { get; }

    public async Task<PipelineRunResult> RunAsync(PipelineRunContext? pipelineRunContext = null, CancellationToken cancellationToken = default)
    {
        IServiceScope? scope = null;
        if(!Options.ServiceScopePerFunction)
        {
            scope = ServiceScopeFactory?.CreateScope();
        }

        var pipelineRunner = new PipelineRunner(this, pipelineRunContext, ServiceScopeFactory, cancellationToken, scope);

        try
        {
            await pipelineRunner.RunFromAsync(0).ConfigureAwait(false);
        }
        catch(Exception ex)
        {
            return new PipelineRunResult(ex, pipelineRunner.Context);
        }
        finally
        {
            if(!Options.ServiceScopePerFunction)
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

        return new PipelineRunResult(pipelineRunner.Context);
    }
}
