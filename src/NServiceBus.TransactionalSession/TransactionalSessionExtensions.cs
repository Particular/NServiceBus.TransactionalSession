namespace NServiceBus.TransactionalSession;

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Particular.Obsoletes;

/// <summary>
/// Extensions for the <see cref="NonOutboxTransactionalSession"/>
/// </summary>
public static class TransactionalSessionExtensions
{
    /// <summary>
    /// Sends the provided message.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Send<T>(this IMessageSession, T, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    public static Task Send(this ITransactionalSession session, object message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);

        return session.Send(message, new SendOptions(), cancellationToken);
    }

    /// <summary>
    /// Sends the provided typed message.
    /// </summary>
    /// <typeparam name="T">The type used to send the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [OverloadResolutionPriority(-1)]
    public static Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, T message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);

        return session.Send<T>(message, new SendOptions(), cancellationToken);
    }

    /// <summary>
    /// Sends the provided message with the specified message type. The declared type controls how the message is routed and the message type header recorded on the message.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="message">The message to send. Must be assignable to <paramref name="messageType" />.</param>
    /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message" /> or <paramref name="messageType" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="message" /> is not assignable to <paramref name="messageType" />.</exception>
    public static Task Send(this ITransactionalSession session, object message, [DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] Type messageType, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(messageType);

        return session.Send(message, messageType, new SendOptions(), cancellationToken);
    }

    /// <summary>
    /// Instantiates a message of <typeparamref name="T" /> and sends it.
    /// </summary>
    /// <typeparam name="T">The type of message, usually an interface.</typeparam>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="messageConstructor">An action which initializes properties of the message.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <remarks>
    /// The message will be sent to the destination configured for <typeparamref name="T" />.
    /// </remarks>
    public static Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, Action<T> messageConstructor, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(messageConstructor);

        return session.Send(messageConstructor, new SendOptions(), cancellationToken);
    }

    /// <summary>
    /// Sends the message.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="destination">The address of the destination to which the message will be sent.</param>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Send<T>(this IMessageSession, string, T, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    public static Task Send(this ITransactionalSession session, string destination, object message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(message);

        var options = new SendOptions();

        options.SetDestination(destination);

        return session.Send(message, options, cancellationToken);
    }

    /// <summary>
    /// Sends the typed message to the given destination.
    /// </summary>
    /// <typeparam name="T">The type used to send the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="destination">The destination to which the message will be sent.</param>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [OverloadResolutionPriority(-1)]
    public static Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, string destination, T message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(message);

        var options = new SendOptions();

        options.SetDestination(destination);

        return session.Send<T>(message, options, cancellationToken);
    }

    /// <summary>
    /// Sends the message with the specified message type to the given destination. The declared type controls how the message is routed and the message type header recorded on the message.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="destination">The destination to which the message will be sent.</param>
    /// <param name="message">The message to send. Must be assignable to <paramref name="messageType" />.</param>
    /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message" /> or <paramref name="messageType" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="message" /> is not assignable to <paramref name="messageType" />.</exception>
    public static Task Send(this ITransactionalSession session, string destination, object message, [DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] Type messageType, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(messageType);

        var options = new SendOptions();

        options.SetDestination(destination);

        return session.Send(message, messageType, options, cancellationToken);
    }

    /// <summary>
    /// Instantiates a message of type T and sends it to the given destination.
    /// </summary>
    /// <typeparam name="T">The type of message, usually an interface.</typeparam>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="destination">The destination to which the message will be sent.</param>
    /// <param name="messageConstructor">An action which initializes properties of the message.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    public static Task Send<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, string destination, Action<T> messageConstructor, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(messageConstructor);

        var options = new SendOptions();

        options.SetDestination(destination);

        return session.Send(messageConstructor, options, cancellationToken);
    }

    /// <summary>
    /// Sends the message back to the current endpoint. Shortcut for <see cref="RoutingOptionExtensions.RouteToThisEndpoint(SendOptions)">sendOptions.RouteToThisEndpoint()</see>.
    /// </summary>
    /// <param name="session">Object being extended.</param>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "SendLocal<T>(this IMessageSession, T, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    public static Task SendLocal(this ITransactionalSession session, object message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);

        var options = new SendOptions();

        options.RouteToThisEndpoint();

        return session.Send(message, options, cancellationToken);
    }

    /// <summary>
    /// Sends the typed message back to the current endpoint. Shortcut for <see cref="RoutingOptionExtensions.RouteToThisEndpoint(SendOptions)">sendOptions.RouteToThisEndpoint()</see>.
    /// </summary>
    /// <typeparam name="T">The type used to send the message locally. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
    /// <param name="session">Object being extended.</param>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [OverloadResolutionPriority(-1)]
    public static Task SendLocal<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, T message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);

        var options = new SendOptions();

        options.RouteToThisEndpoint();

        return session.Send<T>(message, options, cancellationToken);
    }

    /// <summary>
    /// Sends the message with the specified message type back to the current endpoint. The declared type controls how the message is routed and the message type header recorded on the message.
    /// </summary>
    /// <param name="session">Object being extended.</param>
    /// <param name="message">The message to send. Must be assignable to <paramref name="messageType" />.</param>
    /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message" /> or <paramref name="messageType" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="message" /> is not assignable to <paramref name="messageType" />.</exception>
    public static Task SendLocal(this IMessageSession session, object message, [DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] Type messageType, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(messageType);

        var options = new SendOptions();

        options.RouteToThisEndpoint();

        return session.Send(message, messageType, options, cancellationToken);
    }

    /// <summary>
    /// Instantiates a message of type T and sends it back to the current endpoint. Shortcut for <see cref="RoutingOptionExtensions.RouteToThisEndpoint(SendOptions)">sendOptions.RouteToThisEndpoint()</see>.
    /// </summary>
    /// <typeparam name="T">The type of message, usually an interface.</typeparam>
    /// <param name="session">Object being extended.</param>
    /// <param name="messageConstructor">An action which initializes properties of the message.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    public static Task SendLocal<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, Action<T> messageConstructor, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(messageConstructor);

        var options = new SendOptions();

        options.RouteToThisEndpoint();

        return session.Send(messageConstructor, options, cancellationToken);
    }

    /// <summary>
    /// Publishes the message to subscribers.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="message">The message to publish.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Publish<T>(this IMessageSession, T, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic overload instead.")]
    [RequiresUnreferencedCode(TrimMessages.RuntimeTypeRoutingTrimmingMessage)]
    public static Task Publish(this ITransactionalSession session, object message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);

        return session.Publish(message, new PublishOptions(), cancellationToken);
    }

    /// <summary>
    /// Publishes the provided typed message.
    /// </summary>
    /// <typeparam name="T">The type used to publish the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="message">The message to publish.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    [OverloadResolutionPriority(-1)]
    public static Task Publish<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, T message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);

        return session.Publish<T>(message, new PublishOptions(), cancellationToken);
    }

    /// <summary>
    /// Publishes the provided message with the specified message type. The declared type controls how the message is routed and the message type header recorded on the message.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="message">The message to publish. Must be assignable to <paramref name="messageType" />.</param>
    /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message" /> or <paramref name="messageType" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="message" /> is not assignable to <paramref name="messageType" />.</exception>
    public static Task Publish(this ITransactionalSession session, object message, [DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] Type messageType, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(messageType);

        return session.Publish(message, messageType, new PublishOptions(), cancellationToken);
    }

    /// <summary>
    /// Publishes the message to subscribers.
    /// </summary>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    /// <typeparam name="T">The message type.</typeparam>
    public static Task Publish<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);

        return session.Publish<T>(_ => { }, new PublishOptions(), cancellationToken);
    }

    /// <summary>
    /// Instantiates a message of type T and publishes it.
    /// </summary>
    /// <typeparam name="T">The type of message, usually an interface.</typeparam>
    /// <param name="session">The instance of <see cref="ITransactionalSession" /> to use for the action.</param>
    /// <param name="messageConstructor">An action which initializes properties of the message.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
    public static Task Publish<[DynamicallyAccessedMembers(MessageTypeValidator.MessageTypeAccess)] T>(this ITransactionalSession session, Action<T> messageConstructor, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(messageConstructor);

        return session.Publish(messageConstructor, new PublishOptions(), cancellationToken);
    }
}