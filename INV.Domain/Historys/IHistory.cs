namespace INV.Domain.Historys;

public interface IHistory
{
    string Reference { get; }
    string ReferenceType { get; }
    string Operation { get; }
    Guid? OperatedBy { get; }
}