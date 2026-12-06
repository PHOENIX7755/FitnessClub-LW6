namespace FitnessClub.Api.Exceptions;

public class UnauthorizedAppException(string m) : AppException(m, 401);
