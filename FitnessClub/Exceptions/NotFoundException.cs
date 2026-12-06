namespace FitnessClub.Api.Exceptions;

public class NotFoundException(string m) : AppException(m, 404);
