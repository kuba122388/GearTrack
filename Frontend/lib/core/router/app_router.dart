import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';
import '../../features/auth/presentation/bloc/auth_bloc.dart';
import '../../features/auth/presentation/pages/login_page.dart';
import 'app_routes.dart';

class AppRouter {
  AppRouter({required this.authBloc});
  final AuthBloc authBloc;

  late final router = GoRouter(
    initialLocation: AppRoutes.login,
    debugLogDiagnostics: true,

    // GoRouter refreshes when the stream emits — i.e. on every AuthState change
    refreshListenable: GoRouterRefreshStream(authBloc.stream),

    redirect: (context, state) {
      final authState = authBloc.state;
      final isOnAuthPage = state.matchedLocation == AppRoutes.login ||
          state.matchedLocation == AppRoutes.register ||
          state.matchedLocation == AppRoutes.forgotPassword;

      // Still loading — don't redirect yet
      if (authState is AuthInitial || authState is AuthLoading) return null;

      // Not logged in → send to login
      if (authState is AuthUnauthenticated || authState is AuthFailure) {
        return isOnAuthPage ? null : AppRoutes.login;
      }

      // Logged in → don't allow going back to auth pages
      if (authState is AuthAuthenticated) {
        return isOnAuthPage ? AppRoutes.dashboard : null;
      }

      return null;
    },

    routes: [
      // ── Auth ────────────────────────────────
      GoRoute(
        path: AppRoutes.login,
        builder: (_, __) => const LoginPage(),
      ),
      // GoRoute(
      //   path: AppRoutes.register,
      //   builder: (_, __) => const RegisterPage(),
      // ),
      // GoRoute(
      //   path: AppRoutes.forgotPassword,
      //   builder: (_, __) => const ForgotPasswordPage(),
      // ),
      //
      // // ── Main shell with bottom nav ───────────
      // ShellRoute(
      //   builder: (context, state, child) => ScaffoldWithBottomNav(child: child),
      //   routes: [
      //     GoRoute(
      //       path: AppRoutes.dashboard,
      //       builder: (_, __) => const DashboardPage(),
      //     ),
      //     // Add equipment, loans, staff, settings routes here
      //   ],
      // ),
    ],
  );
}

// Bridges Dart Stream with GoRouter's Listenable interface
class GoRouterRefreshStream extends ChangeNotifier {
  GoRouterRefreshStream(Stream<dynamic> stream) {
    notifyListeners();
    _sub = stream.listen((_) => notifyListeners());
  }

  late final _sub;

  @override
  void dispose() {
    _sub.cancel();
    super.dispose();
  }
}

// Shell scaffold — wraps every main screen with the bottom nav bar
class ScaffoldWithBottomNav extends StatelessWidget {
  const ScaffoldWithBottomNav({super.key, required this.child});
  final Widget child;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: child,
      bottomNavigationBar: BottomNavigationBar(
        currentIndex: _currentIndex(context),
        onTap: (i) => _onTap(context, i),
        items: const [
          BottomNavigationBarItem(icon: Icon(Icons.home_outlined), activeIcon: Icon(Icons.home), label: 'Home'),
          BottomNavigationBarItem(icon: Icon(Icons.construction_outlined), activeIcon: Icon(Icons.construction), label: 'Equipment'),
          BottomNavigationBarItem(icon: Icon(Icons.swap_horiz_outlined), activeIcon: Icon(Icons.swap_horiz), label: 'Loans'),
          BottomNavigationBarItem(icon: Icon(Icons.people_outline), activeIcon: Icon(Icons.people), label: 'Staff'),
          BottomNavigationBarItem(icon: Icon(Icons.settings_outlined), activeIcon: Icon(Icons.settings), label: 'Settings'),
        ],
      ),
    );
  }

  int _currentIndex(BuildContext context) {
    // You can use GoRouter state here to detect active route
    return 0;
  }

  void _onTap(BuildContext context, int index) {
    switch (index) {
      case 0: context.go(AppRoutes.dashboard);
    // case 1: context.go(AppRoutes.equipment);
    // case 2: context.go(AppRoutes.loans);
    // case 3: context.go(AppRoutes.staff);
    // case 4: context.go(AppRoutes.settings);
    }
  }
}