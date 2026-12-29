using Microsoft.Extensions.DependencyInjection;

namespace FuncPipeline.Internal;

internal static class ArgumentResolver
{
    internal static T GetValue<T>(ResolveFromAttribute resolveFromAttribute, IServiceScope? serviceScope, PipelineRunContext context, INext next, CancellationToken cancellationToken)
    {
        if(typeof(T) == typeof(INext))
        {
            return (T)next;
        }

        if(typeof(T) == typeof(CancellationToken))
        {
            return (T)(object)cancellationToken;
        }

        if(typeof(T) == typeof(PipelineRunContext))
        {
            return (T)(object)context;
        }

        object? value = Resolve<T>(resolveFromAttribute, serviceScope, context);

        if(value is null && default(T) is not null)
        {
            throw new ArgumentException(
                $"No value found for parameter of type {typeof(T)}. {resolveFromAttribute}");
        }

        return (T)value!;
    }

    private static object? Resolve<T>(ResolveFromAttribute resolveFromAttribute, IServiceScope? scope, PipelineRunContext context)
    {
        switch(resolveFromAttribute.PrimarySource)
        {
            case Source.Services:
                {
                    if(!resolveFromAttribute.Fallback)
                    {
                        return GetFromServices<T>(resolveFromAttribute, resolveFromAttribute.PrimaryNotFound, scope);
                    }

                    object? value = GetService<T>(resolveFromAttribute, scope);

                    if(value is not null)
                    {
                        return value;
                    }

                    if(context.TryGet(typeof(T), out value))
                    {
                        return value;
                    }

                    return GetDefaultOrThrow<T>(resolveFromAttribute, resolveFromAttribute.SecondaryNotFound);
                }

            case Source.Context:
                {
                    if(context.TryGet(typeof(T), out object? value))
                    {
                        return value;
                    }

                    if(!resolveFromAttribute.Fallback)
                    {
                        return GetDefaultOrThrow<T>(resolveFromAttribute, resolveFromAttribute.PrimaryNotFound);
                    }

                    return GetFromServices<T>(resolveFromAttribute, resolveFromAttribute.SecondaryNotFound, scope);
                }

            default:
                throw new ArgumentException($"{nameof(Source)} enum value {resolveFromAttribute.PrimarySource} is not supported. {resolveFromAttribute}.");
        }
    }

    private static object? GetDefaultOrThrow<T>(ResolveFromAttribute resolveFromAttribute, NotFoundBehavior notFoundBehavior)
        => notFoundBehavior switch
        {
            NotFoundBehavior.ReturnTypeDefault => default(T),
            NotFoundBehavior.ThrowException => throw new ArgumentException($"No {typeof(T).FullName} found in {nameof(PipelineRunContext)}. {resolveFromAttribute}"),
            _ => throw new ArgumentException($"{nameof(NotFoundBehavior)} enum value {notFoundBehavior} is not supported. {resolveFromAttribute}"),
        };

    private static object? GetFromServices<T>(ResolveFromAttribute resolveFromAttribute, NotFoundBehavior notFoundBehavior, IServiceScope? scope)
        => notFoundBehavior switch
        {
            NotFoundBehavior.ThrowException => GetRequiredService<T>(resolveFromAttribute, scope),
            NotFoundBehavior.ReturnTypeDefault => GetService<T>(resolveFromAttribute, scope),
            _ => throw new ArgumentException($"{nameof(NotFoundBehavior)} enum value {notFoundBehavior} is not supported. {resolveFromAttribute}"),
        };

    private static object? GetRequiredService<T>(ResolveFromAttribute resolveFromAttribute, IServiceScope? scope)
    {
        if(scope is null)
        {
            throw new ArgumentException($"IPipeline.ServiceProvider is null. Cannot resolve parameter of type {typeof(T).FullName}. {resolveFromAttribute}");
        }

        try
        {
            return resolveFromAttribute.Key is null
                ? scope.ServiceProvider.GetRequiredService(typeof(T))
                : scope.ServiceProvider.GetRequiredKeyedService(typeof(T), resolveFromAttribute.Key);
        }
        catch(InvalidOperationException ex)
        {
            var withKey = resolveFromAttribute.Key is null ? string.Empty : $" with key {resolveFromAttribute.Key}";
            throw new ArgumentException($"No service for type {typeof(T).FullName} has been registered{withKey}. {resolveFromAttribute}.", ex);
        }
    }

    private static object? GetService<T>(ResolveFromAttribute resolveFromAttribute, IServiceScope? scope)
    {
        return resolveFromAttribute.Key is null
            ? scope?.ServiceProvider.GetService(typeof(T))
            : (scope?.ServiceProvider as IKeyedServiceProvider)?.GetKeyedService(typeof(T), resolveFromAttribute.Key);
    }
}

