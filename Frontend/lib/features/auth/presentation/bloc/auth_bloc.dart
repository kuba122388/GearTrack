import 'package:flutter_bloc/flutter_bloc.dart';
import '../../domain/entities/user_entity.dart';
import '../../domain/usecases/login_usecase.dart';
import '../../domain/usecases/register_usecase.dart';
import '../../domain/usecases/logout_usecase.dart';
import '../../domain/usecases/get_current_user_usecase.dart';

part 'auth_event.dart';
part 'auth_state.dart';

class AuthBloc extends Bloc<AuthEvent, AuthState> {
  AuthBloc({
    required LoginUseCase loginUseCase,
    required RegisterUseCase registerUseCase,
    required LogoutUseCase logoutUseCase,
    required GetCurrentUserUseCase getCurrentUserUseCase,
  })  : _login = loginUseCase,
        _register = registerUseCase,
        _logout = logoutUseCase,
        _getCurrentUser = getCurrentUserUseCase,
        super(const AuthInitial()) {
    // Register one handler per event type.
    on<AuthCheckRequested>(_onAuthCheckRequested);
    on<LoginRequested>(_onLoginRequested);
    on<RegisterRequested>(_onRegisterRequested);
    on<LogoutRequested>(_onLogoutRequested);
  }

  final LoginUseCase          _login;
  final RegisterUseCase       _register;
  final LogoutUseCase         _logout;
  final GetCurrentUserUseCase _getCurrentUser;

  // ─────────────────────────────────────────────
  // Check session on app start
  // ─────────────────────────────────────────────
  Future<void> _onAuthCheckRequested(
      AuthCheckRequested event,
      Emitter<AuthState> emit,
      ) async {
    emit(const AuthLoading());

    final result = await _getCurrentUser();

    result.fold(
          (failure) => emit(const AuthUnauthenticated()),
          (user)    => emit(AuthAuthenticated(user)),
    );
  }

  // ─────────────────────────────────────────────
  // Login
  // ─────────────────────────────────────────────
  Future<void> _onLoginRequested(
      LoginRequested event,
      Emitter<AuthState> emit,
      ) async {
    emit(const AuthLoading());

    final result = await _login(
      LoginParams(email: event.email, password: event.password),
    );

    result.fold(
          (failure) => emit(AuthFailure(failure.message)),
          (user)    => emit(AuthAuthenticated(user)),
    );
  }

  // ─────────────────────────────────────────────
  // Register
  // ─────────────────────────────────────────────
  Future<void> _onRegisterRequested(
      RegisterRequested event,
      Emitter<AuthState> emit,
      ) async {
    emit(const AuthLoading());

    final result = await _register(
      RegisterParams(
        firstName: event.firstName,
        lastName:  event.lastName,
        email:     event.email,
        password:  event.password,
      ),
    );

    result.fold(
          (failure) => emit(AuthFailure(failure.message)),
      // After register → go straight to authenticated
          (user)    => emit(AuthAuthenticated(user)),
    );
  }

  // ─────────────────────────────────────────────
  // Logout
  // ─────────────────────────────────────────────
  Future<void> _onLogoutRequested(
      LogoutRequested event,
      Emitter<AuthState> emit,
      ) async {
    emit(const AuthLoading());
    await _logout();
    emit(const AuthUnauthenticated());
  }
}