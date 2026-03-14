namespace INV.Api.CodeTemplate;

public sealed record HistoryEntry(
    string Reference,
    string ReferenceType,
    string Operation,
    Guid? OperatedBy = null) : IHistory;