namespace Finanzas.Domain.Exceptions;

/// <summary>Regla de negocio que no se cumple.</summary>
public sealed class DomainException(string message) : Exception(message);
