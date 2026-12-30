namespace api.Domain.Exceptions;

// O registro pedido não existe (vira 404).
public class NaoEncontradoException(string message) : DomainException(message);
