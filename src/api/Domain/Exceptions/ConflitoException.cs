namespace api.Domain.Exceptions;

// O pedido é válido, mas bate com algo que já existe (vira 409).
public class ConflitoException(string message) : DomainException(message);
