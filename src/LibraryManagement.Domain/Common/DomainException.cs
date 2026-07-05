namespace LibraryManagement.Domain.Common;

public class DomainException(string message) : Exception(message)
{
}

public sealed class NotFoundException(string resource, object key)
    : DomainException($"{resource} '{key}' was not found.")
{
}

public sealed class ConflictException(string message) : DomainException(message)
{
}

public sealed class BusinessRuleException(string message) : DomainException(message)
{
}
