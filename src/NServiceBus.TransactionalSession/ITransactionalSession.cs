namespace NServiceBus.TransactionalSession;

using Persistence;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Particular.Obsoletes;

/// <summary>
/// A transactional session that provides basic message operations.
/// </summary>
public interface ITransactionalSession : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Opens the transaction session.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    Task Open(OpenSessionOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends the provided message.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="sendOptions">The options for the send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Send<T>(T, SendOptions, CancellationToken) or Send(object, Type, SendOptions, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic or explicit Type overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]

    Task Send(object message, SendOptions sendOptions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends the provided typed message.
    /// </summary>
    /// <typeparam name="T">The type used to send the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
    /// <param name="message">The message to send.</param>
    /// <param name="sendOptions">The options for the send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [OverloadResolutionPriority(-1)]
    Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(T message, SendOptions sendOptions, CancellationToken cancellationToken = default)
        => Send(message!, typeof(T), sendOptions, cancellationToken);

    /// <summary>
    /// Sends the provided message with the specified message type. The declared type controls how the message is routed and the message type header recorded on the message.
    /// </summary>
    /// <param name="message">The message to send. Must be assignable to <paramref name="messageType" />.</param>
    /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
    /// <param name="sendOptions">The options for the send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message" /> or <paramref name="messageType" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="message" /> is not assignable to <paramref name="messageType" />.</exception>
    /// <remarks>
    /// Third-party implementations that inherit this default implementation fall back to the object overload and route by the runtime type of <paramref name="message" />. Override this method to preserve a declared <paramref name="messageType" /> that differs from the runtime type.
    /// </remarks>

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = TrimMessages.DefaultInterfaceTrimmingSuppressionJustification)]
    Task Send(object message, [DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] Type messageType, SendOptions sendOptions, CancellationToken cancellationToken = default)
    {
        MessageTypeValidator.Validate(message, messageType);
        return Send(message, sendOptions, cancellationToken);
    }

    /// <summary>
    /// Instantiates a message of type T and sends it.
    /// </summary>
    /// <typeparam name="T">The type of message, usually an interface.</typeparam>
    /// <param name="messageConstructor">An action which initializes properties of the message.</param>
    /// <param name="sendOptions">The options for the send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(Action<T> messageConstructor, SendOptions sendOptions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish the message to subscribers.
    /// </summary>
    /// <param name="message">The message to publish.</param>
    /// <param name="publishOptions">The options for the publish.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Publish<T>(T, PublishOptions, CancellationToken) or Publish(object, Type, PublishOptions, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic or explicit Type overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    Task Publish(object message, PublishOptions publishOptions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Publishes the provided typed message.
    /// </summary>
    /// <typeparam name="T">The type used to publish the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
    /// <param name="message">The message to publish.</param>
    /// <param name="publishOptions">The options for the publish.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [OverloadResolutionPriority(-1)]
    Task Publish<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(T message, PublishOptions publishOptions, CancellationToken cancellationToken = default)
    {
        return Publish(message!, typeof(T), publishOptions, cancellationToken);
    }

    /// <summary>
    /// Publishes the provided message with the specified message type. The declared type controls how the message is routed and the message type header recorded on the message.
    /// </summary>
    /// <param name="message">The message to publish. Must be assignable to <paramref name="messageType" />.</param>
    /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
    /// <param name="publishOptions">The options for the publish.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message" /> or <paramref name="messageType" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="message" /> is not assignable to <paramref name="messageType" />.</exception>
    /// <remarks>
    /// Third-party implementations that inherit this default implementation fall back to the object overload and route by the runtime type of <paramref name="message" />. Override this method to preserve a declared <paramref name="messageType" /> that differs from the runtime type.
    /// </remarks>
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = TrimMessages.DefaultInterfaceTrimmingSuppressionJustification)]
    Task Publish(object message, [DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] Type messageType, PublishOptions publishOptions, CancellationToken cancellationToken = default)
    {
        MessageTypeValidator.Validate(message, messageType);
        return Publish(message, publishOptions, cancellationToken);
    }

    /// <summary>
    /// Instantiates a message of type T and publishes it.
    /// </summary>
    /// <typeparam name="T">The type of message, usually an interface.</typeparam>
    /// <param name="messageConstructor">An action which initializes properties of the message.</param>
    /// <param name="publishOptions">Specific options for this event.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    Task Publish<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(Action<T> messageConstructor, PublishOptions publishOptions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the synchronized storage session for processing the current message. NServiceBus makes sure the changes made
    /// via this session will be persisted before the message receive is acknowledged.
    /// </summary>
    ISynchronizedStorageSession SynchronizedStorageSession { get; }

    /// <summary>
    /// Transactional session globally unique identifier
    /// </summary>
    string SessionId { get; }

    /// <summary>
    /// Commits the session by applying all messaging and synchronized storage operations in an atomic manner.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task Commit(CancellationToken cancellationToken = default);
}