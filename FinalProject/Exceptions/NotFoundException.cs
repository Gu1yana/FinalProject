namespace FinalProject.Exceptions;

public class NotFoundException(string message="not found") : Exception(message) { }