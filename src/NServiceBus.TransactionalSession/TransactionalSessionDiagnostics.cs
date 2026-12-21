namespace NServiceBus.TransactionalSession;

using System.Text.Json.Serialization;
using Transport;

sealed class TransactionalSessionDiagnostics
{
    public required bool UsingOutbox { get; init; }
    public required QueueAddress? ProcessorEndpointAddress { get; init; }
}

[JsonSerializable(typeof(TransactionalSessionDiagnostics))]
partial class TransactionalSessionDiagnosticsJsonContext : JsonSerializerContext;
