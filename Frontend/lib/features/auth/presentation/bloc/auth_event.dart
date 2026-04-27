part of 'auth_bloc.dart';

/// Base class — all auth events extend this.
sealed class AuthEvent {
  const AuthEvent();
}

// ─────────────────────────────────────────────
// Login
// ─────────────────────────────────────────────
final class LoginRequested extends AuthEvent {
  const LoginRequested({
    required this.email,
    required this.password,
  });

  final String email;
  final String password;
}

// ─────────────────────────────────────────────
// Register
// ─────────────────────────────────────────────
final class RegisterRequested extends AuthEvent {
  const RegisterRequested({
    required this.firstName,
    required this.lastName,
    required this.email,
    required this.password,
  });

  final String firstName;
  final String lastName;
  final String email;
  final String password;
}

// ─────────────────────────────────────────────
// Logout
// ─────────────────────────────────────────────
final class LogoutRequested extends AuthEvent {
  const LogoutRequested();
}

// ─────────────────────────────────────────────
// Check existing session on app start
// ─────────────────────────────────────────────
final class AuthCheckRequested extends AuthEvent {
  const AuthCheckRequested();
}