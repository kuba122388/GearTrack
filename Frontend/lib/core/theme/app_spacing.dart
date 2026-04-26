import 'package:flutter/cupertino.dart';

/// Spacing scale — multiples of 4px base unit.
/// Use AppSpacing.md instead of magic numbers.
abstract final class AppSpacing {
  static const double xs  = 4;
  static const double sm  = 8;
  static const double md  = 12;
  static const double lg  = 16;
  static const double xl  = 24;
  static const double xxl = 32;
  static const double xxxl= 48;

  // ── Screen edges ─────────────────────────────
  static const double screenH = 20; // horizontal page padding
  static const double screenV = 24; // vertical page padding

  // ── Common EdgeInsets shortcuts ───────────────
  static const pagePadding = EdgeInsets.symmetric(
    horizontal: screenH, vertical: screenV,
  );
  static const cardPadding = EdgeInsets.all(lg);
  static const listItemPadding = EdgeInsets.symmetric(
    horizontal: lg, vertical: md,
  );
}