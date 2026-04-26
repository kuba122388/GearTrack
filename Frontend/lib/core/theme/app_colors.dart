import 'package:flutter/material.dart';

/// Every raw color value used in GearTrack.
/// Consume via AppTheme, never directly in widgets.
abstract final class AppColors {

  // ── Backgrounds ──────────────────────────────
  static const bgPrimary   = Color(0xFF0F1624); // page bg
  static const bgSurface   = Color(0xFF1A2335); // cards
  static const bgElevated  = Color(0xFF1F2D42); // modals, sheets

  // ── Brand ────────────────────────────────────
  static const accent      = Color(0xFF2D7EFF); // primary blue
  static const accentLight = Color(0xFF5B9EFF);
  static const accentDark  = Color(0xFF1A5FCC);

  // ── Status ───────────────────────────────────
  static const available   = Color(0xFF22C55E); // green
  static const loaned      = Color(0xFF2D7EFF); // blue (= accent)
  static const maintenance = Color(0xFFF59E0B); // amber
  static const damaged     = Color(0xFFEF4444); // red
  static const lost        = Color(0xFF6B7280); // gray
  static const overdue     = Color(0xFFEF4444); // red
  static const closed      = Color(0xFF6B7280); // gray

  // ── Text ─────────────────────────────────────
  static const textPrimary   = Color(0xFFF0F4FF);
  static const textSecondary = Color(0xFF8B9CC0);
  static const textDisabled  = Color(0xFF4A5568);

  // ── Borders ──────────────────────────────────
  static const border       = Color(0xFF2A3A55);
  static const borderFocus  = Color(0xFF2D7EFF);

  // ── Semantic ─────────────────────────────────
  static const success = Color(0xFF22C55E);
  static const warning = Color(0xFFF59E0B);
  static const danger  = Color(0xFFEF4444);
  static const info    = Color(0xFF2D7EFF);
}