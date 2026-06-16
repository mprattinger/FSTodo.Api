namespace FSTodo.Api.Common.Exceptions;

public class ConcurrencyException(string message, Exception inner) : Exception(message, inner)
{
}