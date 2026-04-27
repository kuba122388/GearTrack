import 'package:get_it/get_it.dart';
import 'package:graphql_flutter/graphql_flutter.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../../features/auth/data/datasources/auth_remote_datasource.dart';
import '../../features/auth/data/repositories/auth_repository_impl.dart';
import '../../features/auth/domain/repositories/auth_repository.dart';
import '../../features/auth/domain/usecases/login_usecase.dart';
import '../../features/auth/domain/usecases/register_usecase.dart';
import '../../features/auth/domain/usecases/logout_usecase.dart';
import '../../features/auth/domain/usecases/get_current_user_usecase.dart';
import '../../features/auth/presentation/bloc/auth_bloc.dart';

final sl = GetIt.instance;

Future<void> configureDependencies() async {

  // ── GraphQL client ────────────────────────────
  final httpLink = HttpLink('https://your-api.com/graphql');

  final authLink = AuthLink(
    // Reads JWT from secure storage and attaches it to every request
    getToken: () async {
      const storage = FlutterSecureStorage();
      final token = await storage.read(key: 'auth_token');
      return token != null ? 'Bearer $token' : null;
    },
  );

  sl.registerLazySingleton<GraphQLClient>(() => GraphQLClient(
    link: authLink.concat(httpLink),
    cache: GraphQLCache(),
  ));

  // ── Secure storage ────────────────────────────
  sl.registerLazySingleton<FlutterSecureStorage>(
        () => const FlutterSecureStorage(),
  );

  // ── Data sources ──────────────────────────────
  sl.registerLazySingleton<AuthRemoteDataSource>(
        () => AuthRemoteDataSourceImpl(sl<GraphQLClient>()),
  );

  // ── Repositories ──────────────────────────────
  sl.registerLazySingleton<AuthRepository>(
        () => AuthRepositoryImpl(
      remoteDataSource: sl(),
      secureStorage:    sl(),
    ),
  );

  // ── Use cases ─────────────────────────────────
  sl.registerLazySingleton(() => LoginUseCase(sl()));
  sl.registerLazySingleton(() => RegisterUseCase(sl()));
  sl.registerLazySingleton(() => LogoutUseCase(sl()));
  sl.registerLazySingleton(() => GetCurrentUserUseCase(sl()));

  // ── BLoC (factory — new instance per page) ────
  sl.registerFactory(() => AuthBloc(
    loginUseCase:          sl(),
    registerUseCase:       sl(),
    logoutUseCase:         sl(),
    getCurrentUserUseCase: sl(),
  ));
}