import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'app_colors.dart';
import 'app_typography.dart';
import 'app_radius.dart';
import 'app_spacing.dart';

abstract final class AppTheme {

  static ThemeData get dark => _build();

  static ThemeData _build() => ThemeData(
    useMaterial3: true,
    brightness: Brightness.dark,

    // ── Color scheme ─────────────────────────────
    colorScheme: const ColorScheme.dark(
      primary:        AppColors.accent,
      onPrimary:      AppColors.textPrimary,
      secondary:      AppColors.accentLight,
      surface:        AppColors.bgSurface,
      onSurface:      AppColors.textPrimary,
      error:          AppColors.danger,
      onError:        AppColors.textPrimary,
      outline:        AppColors.border,
    ),
    scaffoldBackgroundColor: AppColors.bgPrimary,

    // ── App bar ──────────────────────────────────
    appBarTheme: const AppBarTheme(
      backgroundColor:    AppColors.bgPrimary,
      foregroundColor:    AppColors.textPrimary,
      elevation:          0,
      centerTitle:        false,
      titleTextStyle:     AppTypography.h1,
      systemOverlayStyle: SystemUiOverlayStyle.light,
    ),

    // ── Bottom nav ───────────────────────────────
    bottomNavigationBarTheme: const BottomNavigationBarThemeData(
      backgroundColor:      AppColors.bgSurface,
      selectedItemColor:    AppColors.accent,
      unselectedItemColor:  AppColors.textSecondary,
      showSelectedLabels:   true,
      showUnselectedLabels: true,
      type: BottomNavigationBarType.fixed,
      selectedLabelStyle:   AppTypography.labelSm,
      unselectedLabelStyle: AppTypography.labelSm,
    ),

    // ── Card ─────────────────────────────────────
    cardTheme: CardThemeData(
      color:        AppColors.bgSurface,
      elevation:    0,
      shape:        RoundedRectangleBorder(
        borderRadius: AppRadius.card,
        side: const BorderSide(color: AppColors.border),
      ),
      margin: EdgeInsets.zero,
    ),

    // ── Input / text field ────────────────────────
    inputDecorationTheme: InputDecorationTheme(
      filled:      true,
      fillColor:   AppColors.bgElevated,
      hintStyle:   AppTypography.bodyMd.copyWith(
        color: AppColors.textDisabled,
      ),
      labelStyle:  AppTypography.labelMd,
      border:          OutlineInputBorder(
        borderRadius: AppRadius.input,
        borderSide:   const BorderSide(color: AppColors.border),
      ),
      enabledBorder:   OutlineInputBorder(
        borderRadius: AppRadius.input,
        borderSide:   const BorderSide(color: AppColors.border),
      ),
      focusedBorder:   OutlineInputBorder(
        borderRadius: AppRadius.input,
        borderSide:   const BorderSide(
          color: AppColors.borderFocus, width: 1.5,
        ),
      ),
      errorBorder:     OutlineInputBorder(
        borderRadius: AppRadius.input,
        borderSide:   const BorderSide(color: AppColors.danger),
      ),
      contentPadding: const EdgeInsets.symmetric(
        horizontal: AppSpacing.lg, vertical: AppSpacing.md,
      ),
    ),

    // ── Elevated button (primary CTA) ─────────────
    elevatedButtonTheme: ElevatedButtonThemeData(
      style: ElevatedButton.styleFrom(
        backgroundColor: AppColors.accent,
        foregroundColor: AppColors.textPrimary,
        textStyle:       AppTypography.button,
        minimumSize:     const Size.fromHeight(52),
        shape: RoundedRectangleBorder(
          borderRadius: AppRadius.button,
        ),
        elevation: 0,
      ),
    ),

    // ── Text button (ghost/link) ──────────────────
    textButtonTheme: TextButtonThemeData(
      style: TextButton.styleFrom(
        foregroundColor: AppColors.accent,
        textStyle:       AppTypography.button,
      ),
    ),

    // ── Chip (filter pills) ───────────────────────
    chipTheme: ChipThemeData(
      backgroundColor:   AppColors.bgElevated,
      selectedColor:     AppColors.accent.withAlpha(50),
      labelStyle:        AppTypography.labelMd,
      side:              const BorderSide(color: AppColors.border),
      shape: RoundedRectangleBorder(
        borderRadius: AppRadius.badge,
      ),
    ),

    // ── Divider ───────────────────────────────────
    dividerTheme: const DividerThemeData(
      color:     AppColors.border,
      thickness: 1,
      space:     1,
    ),

    // ── Icon ─────────────────────────────────────
    iconTheme: const IconThemeData(
      color: AppColors.textSecondary,
      size:  22,
    ),

    // ── Text theme ────────────────────────────────
    textTheme: const TextTheme(
      displayLarge:  AppTypography.displayLg,
      displaySmall:  AppTypography.displaySm,
      headlineLarge: AppTypography.h1,
      headlineMedium:AppTypography.h2,
      headlineSmall: AppTypography.h3,
      bodyLarge:     AppTypography.bodyLg,
      bodyMedium:    AppTypography.bodyMd,
      bodySmall:     AppTypography.bodySm,
      labelLarge:    AppTypography.labelMd,
      labelSmall:    AppTypography.labelSm,
    ),
  );
}