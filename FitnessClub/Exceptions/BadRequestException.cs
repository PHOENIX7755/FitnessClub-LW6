namespace FitnessClub.Api.Exceptions;

public class BadRequestException(string m) : AppException(m, 400);
