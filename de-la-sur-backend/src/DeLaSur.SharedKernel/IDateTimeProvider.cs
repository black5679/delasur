namespace DeLaSur.SharedKernel;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
