namespace FitnessClub.Api.Exceptions;

public class ConflictException(string m) : AppException(m, 409);
