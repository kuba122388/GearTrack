import 'package:dartz/dartz.dart';
import '../../../../core/error/failures.dart';
import '../entities/user_entity.dart';

/// Contract only — no implementation here.
/// The data layer fulfills this interface.
abstract class AuthRepository {

  /// Send GraphQL login mutation → returns JWT token
  /// stored in secure storage + the user profile.
  Future<Either<Failure, UserEntity>> login({
    required String email,
    required String password,
  });

  /// Send GraphQL registerUser mutation.
  Future<Either<Failure, UserEntity>> register({
    required String email,
    required String password,
    required String firstName,
    required String lastName,
    String? city,
  });

  /// Clear JWT from secure storage.
  Future<void> logout();

  /// Read token from secure storage → fetch profile.
  /// Returns UnauthenticatedFailure if no token found.
  Future<Either<Failure, UserEntity>> getCurrentUser();
}