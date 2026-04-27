import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'core/di/injection.dart';
import 'core/router/app_router.dart';
import 'core/theme/app_theme.dart';
import 'features/auth/presentation/bloc/auth_bloc.dart';

class GearTrackApp extends StatefulWidget {
  const GearTrackApp({super.key});

  @override
  State<GearTrackApp> createState() => _GearTrackAppState();
}

class _GearTrackAppState extends State<GearTrackApp> {
  // Router lives here so it can listen to AuthBloc for redirects
  late final _router = AppRouter(authBloc: sl<AuthBloc>()).router;

  @override
  Widget build(BuildContext context) {
    return BlocProvider<AuthBloc>(
      // sl() pulls the registered AuthBloc from GetIt
      create: (_) => sl<AuthBloc>()..add(const AuthCheckRequested()),
      child: MaterialApp.router(
        title: 'GearTrack',
        debugShowCheckedModeBanner: false,
        theme: AppTheme.dark,
        routerConfig: _router,
      ),
    );
  }
}