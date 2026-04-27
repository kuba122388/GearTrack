part of 'auth_bloc.dart';

/// Base class — all auth states extend this.
sealed class AuthState {
  const AuthState();
}

// ─────────────────────────────────────────────
// Initial — before any check runs
// ─────────────────────────────────────────────
final class AuthInitial extends AuthState {
  const AuthInitial();
}

// ─────────────────────────────────────────────
// Loading — spinner shown on button
// ─────────────────────────────────────────────
final class AuthLoading extends AuthState {
  const AuthLoading();
}

// ─────────────────────────────────────────────
// Authenticated — carries the logged-in user
// ─────────────────────────────────────────────
final class AuthAuthenticated extends AuthState {
  const AuthAuthenticated(this.user);

  final UserEntity user;
}

// ─────────────────────────────────────────────
// Unauthenticated — redirect to login
// ─────────────────────────────────────────────
final class AuthUnauthenticated extends AuthState {
  const AuthUnauthenticated();
}

// ─────────────────────────────────────────────
// Failure — show error message to user
// ─────────────────────────────────────────────
final class AuthFailure extends AuthState {
  const AuthFailure(this.message);

  final String message;
}