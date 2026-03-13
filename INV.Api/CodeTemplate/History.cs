namespace INV.Api.CodeTemplate;

public sealed class History : IHistory
{
    public long Id { get; init; }
    public string Reference { get; init; }
    public string ReferenceType { get; init; }
    public string Operation { get; init; }
    public DateTime Date { get; init; }
    public Guid? OperatedBy { get; init; }

    public History(
        long id,
        string reference,
        string referenceType,
        string operation,
        DateTime date,
        Guid? operatedBy)
    {
        Id = id;
        Reference = reference;
        ReferenceType = referenceType;
        Operation = operation;
        Date = date;
        OperatedBy = operatedBy;
    }

    public static History Create(IHistory history) => new(
        id: 0,
        history.Reference,
        history.ReferenceType,
        history.Operation,
        date: DateTime.Now,
        history.OperatedBy);
}