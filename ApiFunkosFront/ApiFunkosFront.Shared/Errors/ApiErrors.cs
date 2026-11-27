namespace ApiFunkosFront.Errors;

public sealed record ApiErrors(string Message) : DomainErrors(Message);