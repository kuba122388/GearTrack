abstract class Failure {
  const Failure(this.message);
  final String message;
}

// Network / GraphQL transport error
class ServerFailure extends Failure {
  const ServerFailure([String message = 'Server error']) : super(message);
}

// Wrong email / password — maps C# AUTH_INVALID_CREDENTIALS
class AuthFailure extends Failure {
  const AuthFailure([String message = 'Invalid credentials']) : super(message);
}

// Token missing from secure storage
class UnauthenticatedFailure extends Failure {
  const UnauthenticatedFailure() : super('Not authenticated');
}

// Validation — e.g. Identity password rules
class ValidationFailure extends Failure {
  const ValidationFailure(String message) : super(message);
}