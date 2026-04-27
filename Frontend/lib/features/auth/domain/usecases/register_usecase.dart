import 'package:dartz/dartz.dart';
import '../../../../core/error/failures.dart';
import '../entities/user_entity.dart';
import '../repositories/auth_repository.dart';

class RegisterParams {
  const RegisterParams({
    required this.email,
    required this.password,
    required this.firstName,
    required this.lastName,
    this.city,
  });
  final String email;
  final String password;
  final String firstName;
  final String lastName;
  final String? city;
}

class RegisterUseCase {
  const RegisterUseCase(this._repository);
  final AuthRepository _repository;

  Future<Either<Failure, UserEntity>> call(RegisterParams params) =>
      _repository.register(
        email:     params.email,
        password:  params.password,
        firstName: params.firstName,
        lastName:  params.lastName,
        city:      params.city,
      );
}