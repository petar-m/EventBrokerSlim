using Microsoft.Extensions.DependencyInjection;

namespace FuncPipeline.Internal;

internal interface IDelegateInvoker
{
    Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken);
}
