using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace FuncPipeline.Internal;

internal abstract class DelegateInvokerBase
{
    protected readonly ResolveFromAttribute[] _resolveFromAttributes;

    protected DelegateInvokerBase(MethodInfo methodInfo, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
    {
        _resolveFromAttributes =
            methodInfo.GetParameters()
                      .Select(x => parameterAttribute?.GetValueOrDefault(x.Position)
                        ?? x.GetCustomAttributes(typeof(ResolveFromAttribute), false).SingleOrDefault()
                        ?? ResolveFromAttribute.Default)
                    .Cast<ResolveFromAttribute>()
                    .ToArray();
    }
}

internal sealed class DelegateInvoker : IDelegateInvoker
{
    private readonly Func<Task> _func;

    internal DelegateInvoker(Func<Task> func)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func();
    }
}

internal sealed class DelegateInvoker<T1> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, Task> _func;

    internal DelegateInvoker(Func<T1, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, Task> _func;

    internal DelegateInvoker(Func<T1, T2, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T11>(_resolveFromAttributes[10], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T11>(_resolveFromAttributes[10], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T12>(_resolveFromAttributes[11], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T11>(_resolveFromAttributes[10], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T12>(_resolveFromAttributes[11], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T13>(_resolveFromAttributes[12], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T11>(_resolveFromAttributes[10], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T12>(_resolveFromAttributes[11], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T13>(_resolveFromAttributes[12], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T14>(_resolveFromAttributes[13], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T11>(_resolveFromAttributes[10], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T12>(_resolveFromAttributes[11], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T13>(_resolveFromAttributes[12], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T14>(_resolveFromAttributes[13], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T15>(_resolveFromAttributes[14], serviceScope, context, next, cancellationToken));
    }
}

internal sealed class DelegateInvoker<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> : DelegateInvokerBase, IDelegateInvoker
{
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, Task> _func;

    internal DelegateInvoker(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, Task> func, Dictionary<int, ResolveFromAttribute>? parameterAttribute = null)
        : base(func.Method, parameterAttribute)
    {
        _func = func;
    }

    public Task Invoke(IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        return _func(
            ArgumentResolver.GetValue<T1>(_resolveFromAttributes[0], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T2>(_resolveFromAttributes[1], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T3>(_resolveFromAttributes[2], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T4>(_resolveFromAttributes[3], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T5>(_resolveFromAttributes[4], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T6>(_resolveFromAttributes[5], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T7>(_resolveFromAttributes[6], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T8>(_resolveFromAttributes[7], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T9>(_resolveFromAttributes[8], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T10>(_resolveFromAttributes[9], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T11>(_resolveFromAttributes[10], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T12>(_resolveFromAttributes[11], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T13>(_resolveFromAttributes[12], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T14>(_resolveFromAttributes[13], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T15>(_resolveFromAttributes[14], serviceScope, context, next, cancellationToken),
            ArgumentResolver.GetValue<T16>(_resolveFromAttributes[15], serviceScope, context, next, cancellationToken));
    }
}
