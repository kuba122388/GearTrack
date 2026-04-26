import 'package:flutter/material.dart';
import 'app_colors.dart';

abstract final class AppTypography {

  // ── Display ──────────────────────────────────
  static const displayLg = TextStyle(
    fontSize: 32, fontWeight: FontWeight.w700,
    color: AppColors.textPrimary, letterSpacing: -0.5,
  );
  static const displaySm = TextStyle(
    fontSize: 24, fontWeight: FontWeight.w700,
    color: AppColors.textPrimary,
  );

  // ── Headings ─────────────────────────────────
  static const h1 = TextStyle(
    fontSize: 20, fontWeight: FontWeight.w600,
    color: AppColors.textPrimary,
  );
  static const h2 = TextStyle(
    fontSize: 17, fontWeight: FontWeight.w600,
    color: AppColors.textPrimary,
  );
  static const h3 = TextStyle(
    fontSize: 15, fontWeight: FontWeight.w600,
    color: AppColors.textPrimary,
  );

  // ── Body ─────────────────────────────────────
  static const bodyLg = TextStyle(
    fontSize: 16, fontWeight: FontWeight.w400,
    color: AppColors.textPrimary,
  );
  static const bodyMd = TextStyle(
    fontSize: 14, fontWeight: FontWeight.w400,
    color: AppColors.textPrimary,
  );
  static const bodySm = TextStyle(
    fontSize: 12, fontWeight: FontWeight.w400,
    color: AppColors.textSecondary,
  );

  // ── Label / UI chrome ────────────────────────
  static const labelMd = TextStyle(
    fontSize: 13, fontWeight: FontWeight.w500,
    color: AppColors.textSecondary, letterSpacing: 0.2,
  );
  static const labelSm = TextStyle(
    fontSize: 11, fontWeight: FontWeight.w500,
    color: AppColors.textSecondary, letterSpacing: 0.4,
  );
  static const badge = TextStyle(
    fontSize: 11, fontWeight: FontWeight.w600,
    letterSpacing: 0.3,
  );
  static const button = TextStyle(
    fontSize: 15, fontWeight: FontWeight.w600,
    letterSpacing: 0.2,
  );
  static const caption = TextStyle(
    fontSize: 11, fontWeight: FontWeight.w400,
    color: AppColors.textDisabled,
  );
}