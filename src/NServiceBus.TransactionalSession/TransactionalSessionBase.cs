namespace NServiceBus.TransactionalSession;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Extensibility;
using Logging;
using Microsoft.Extensions.Logging;
using Particular.Obsoletes;
using Persistence;
using Transport;

abstract class TransactionalSessionBase(ICompletableSynchronizedStorageSession synchronizedStorageSession,
    IMessageSession messageSession,
    IMessageDispatcher dispatcher,
    IEnumerable<IOpenSessionOptionsCustomization> customizations,
    EndpointLoggingScope endpointLoggingScope,
    ILogger logger)
    : ITransactionalSession
{
    public ISynchronizedStorageSession SynchronizedStorageSession
    {
        get
        {
            if (!IsOpen)
            {
                throw new InvalidOperationException("The session has to be opened before accessing the SynchronizedStorageSession.");
            }

            return synchronizedStorageSession;
        }
    }

    public string SessionId
    {
        get
        {
            if (!IsOpen)
            {
                throw new InvalidOperationException("The session has to be opened before accessing the SessionId.");
            }

            return openSessionOptions.SessionId;
        }
    }

    protected ContextBag Context
    {
        get
        {
            if (!IsOpen)
            {
                throw new InvalidOperationException("The session has to be opened before accessing the Context.");
            }

            return openSessionOptions.Extensions;
        }
    }

    protected OpenSessionOptions Options
    {
        get
        {
            if (!IsOpen)
            {
                throw new InvalidOperationException("The session has to be opened before accessing the Options.");
            }

            return openSessionOptions;
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Options));

            openSessionOptions = value;
        }
    }

    [MemberNotNullWhen(true, nameof(openSessionOptions))]
    bool IsOpen => openSessionOptions is not null;

    public async Task Commit(CancellationToken cancellationToken = default)
    {
        ThrowIfInvalidState();

        await CommitInternal(cancellationToken).ConfigureAwait(false);

        committed = true;
    }

    [MemberNotNull(nameof(Options))]
    public Task Open(OpenSessionOptions options, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ThrowIfCommitted();

        if (IsOpen)
        {
            throw new InvalidOperationException($"This session is already open. {nameof(ITransactionalSession)}.{nameof(ITransactionalSession.Open)} should only be called once.");
        }

        Options = options;

        loggingScope = logger.BeginEndpointScope(endpointLoggingScope);

        foreach (var customization in customizations)
        {
            customization.Apply(Options);
        }

        var openTask = OpenInternal(cancellationToken);

        if (openTask.IsCompletedSuccessfully)
        {
            return openTask;
        }

        return CleanupScopeOnFault(openTask, cancellationToken);
    }

    async Task CleanupScopeOnFault(Task openTask, CancellationToken cancellationToken)
    {
        try
        {
            await openTask.ConfigureAwait(false);
        }
        catch (Exception e) when (e is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            loggingScope?.Dispose();
            loggingScope = null;
            throw;
        }
    }

    protected abstract Task OpenInternal(CancellationToken cancellationToken = default);

    protected abstract Task CommitInternal(CancellationToken cancellationToken = default);

    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Send<T>(T, SendOptions, CancellationToken) or Send(object, Type, SendOptions, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic or explicit Type overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    public async Task Send(object message, SendOptions sendOptions, CancellationToken cancellationToken = default)
    {
        ThrowIfInvalidState();

        sendOptions.GetExtensions().Set(pendingOperations);
        await messageSession.Send(message, sendOptions, cancellationToken).ConfigureAwait(false);
    }

    public async Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(Action<T> messageConstructor, SendOptions sendOptions, CancellationToken cancellationToken = default)
    {
        ThrowIfInvalidState();

        sendOptions.GetExtensions().Set(pendingOperations);
        await messageSession.Send(messageConstructor, sendOptions, cancellationToken).ConfigureAwait(false);
    }

    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Publish<T>(T, PublishOptions, CancellationToken) or Publish(object, Type, PublishOptions, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic or explicit Type overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    public async Task Publish(object message, PublishOptions publishOptions, CancellationToken cancellationToken = default)
    {
        ThrowIfInvalidState();

        publishOptions.GetExtensions().Set(pendingOperations);
        await messageSession.Publish(message, publishOptions, cancellationToken).ConfigureAwait(false);
    }

    public async Task Publish<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(Action<T> messageConstructor, PublishOptions publishOptions, CancellationToken cancellationToken = default)
    {
        ThrowIfInvalidState();

        publishOptions.GetExtensions().Set(pendingOperations);
        await messageSession.Publish(messageConstructor, publishOptions, cancellationToken).ConfigureAwait(false);
    }

    void ThrowIfDisposed()
    {
        if (disposed)
        {
            throw new ObjectDisposedException(nameof(Dispose));
        }
    }

    void ThrowIfCommitted()
    {
        if (committed)
        {
            throw new InvalidOperationException("This session has already been committed. Complete all session operations before calling `Commit` or use a new session.");
        }
    }

    void ThrowIfNotOpened()
    {
        if (!IsOpen)
        {
            throw new InvalidOperationException("This session has not been opened yet.");
        }
    }

    void ThrowIfInvalidState()
    {
        ThrowIfDisposed();
        ThrowIfCommitted();
        ThrowIfNotOpened();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore().ConfigureAwait(false);
        Dispose(false);
        GC.SuppressFinalize(this);
    }

#pragma warning disable PS0018
    protected virtual ValueTask DisposeAsyncCore() => ValueTask.CompletedTask;

    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
        {
            return;
        }

        loggingScope?.Dispose();
        loggingScope = null;

        disposed = true;
    }

    protected readonly IMessageDispatcher dispatcher = dispatcher;
    protected readonly PendingTransportOperations pendingOperations = new();
    protected bool disposed;
    IDisposable? loggingScope;
    OpenSessionOptions? openSessionOptions;
    bool committed;
}