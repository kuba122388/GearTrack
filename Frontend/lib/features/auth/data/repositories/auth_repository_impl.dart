import 'package:dartz/dartz.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:jwt_decoder/jwt_decoder.dart';
import '../../../../core/error/failures.dart';
import '../../domain/entities/user_entity.dart';
import '../../domain/repositories/auth_repository.dart';
import '../datasources/auth_remote_datasource.dart';

class AuthRepositoryImpl implements AuthRepository {
  const AuthRepositoryImpl({
    required AuthRemoteDataSource remoteDataSource,
    required FlutterSecureStorage secureStorage,
  })  : _remote = remoteDataSource,
        _storage = secureStorage;

  final AuthRemoteDataSource _remote;
  final FlutterSecureStorage _storage;

  static const _tokenKey = 'auth_token';
  static const _userIdKey = 'user_id';

  // ── login ─────────────────────────────────────
  @override
  Future<Either<Failure, UserEntity>> login({
    required String email,
    required String password,
  }) async {
    try {
      final token = await _remote.login(email, password);

      // Decode userId from JWT (your C# backend puts it in the token)
      final claims = JwtDecoder.decode(token);
      final userId = claims['sub'] as String;

      await Future.wait([
        _storage.write(key: _tokenKey, value: token),
        _storage.write(key: _userIdKey, value: userId),
      ]);

      final user = await _remote.getUserProfile(userId);
      return Right(user.toEntity());
    } on Failure catch (f) {
      return Left(f);
    } catch (_) {
      return const Left(ServerFailure());
    }
  }

  // ── register ──────────────────────────────────
  @override
  Future<Either<Failure, UserEntity>> register({
    required String email,
    required String password,
    required String firstName,
    required String lastName,
    String? city,
  }) async {
    try {
      final userId = await _remote.register(
          email, password, firstName, lastName, city);

      // Auto-login after register
      return login(email: email, password: password);
    } on Failure catch (f) {
      return Left(f);
    } catch (_) {
      return const Left(ServerFailure());
    }
  }

  // ── logout ────────────────────────────────────
  @override
  Future<void> logout() => Future.wait([
    _storage.delete(key: _tokenKey),
    _storage.delete(key: _userIdKey),
  ]);

  // ── getCurrentUser ────────────────────────────
  @override
  Future<Either<Failure, UserEntity>> getCurrentUser() async {
    try {
      final userId = await _storage.read(key: _userIdKey);
      if (userId == null) return const Left(UnauthenticatedFailure());

      final user = await _remote.getUserProfile(userId);
      return Right(user.toEntity());
    } on Failure catch (f) {
      return Left(f);
    } catch (_) {
      return const Left(ServerFailure());
    }
  }
}