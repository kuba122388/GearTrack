import 'package:flutter/material.dart';

abstract final class AppRadius {
  static const double xs  = 4;
  static const double sm  = 8;
  static const double md  = 12;  // cards, inputs
  static const double lg  = 16;  // sheets, modals
  static const double xl  = 24;  // bottom sheets
  static const double pill= 100; // status badges

  // ── BorderRadius shortcuts ────────────────────
  static final card   = BorderRadius.circular(md);
  static final input  = BorderRadius.circular(sm);
  static final badge  = BorderRadius.circular(pill);
  static final sheet  = BorderRadius.vertical(
    top: Radius.circular(xl),
  );
  static final button = BorderRadius.circular(md);
}