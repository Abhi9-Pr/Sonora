import 'package:flutter/material.dart';

class AppTheme {
  static const Color _amoledSurface = Color(0xFF000000);
  static const Color _nearBlack = Color(0xFF0A0A0A);

  static ThemeData dark() {
    final base = ColorScheme.fromSeed(
      seedColor: Colors.deepPurple,
      brightness: Brightness.dark,
    );

    return ThemeData(
      useMaterial3: true,
      brightness: Brightness.dark,
      colorScheme: base.copyWith(
        surface: _amoledSurface,
        surfaceContainerLowest: _amoledSurface,
        surfaceContainerLow: _nearBlack,
        surfaceContainer: const Color(0xFF121212),
        surfaceContainerHigh: const Color(0xFF1A1A1A),
        surfaceContainerHighest: const Color(0xFF222222),
      ),
      scaffoldBackgroundColor: _amoledSurface,
      appBarTheme: const AppBarTheme(
        backgroundColor: _amoledSurface,
        foregroundColor: Colors.white,
        elevation: 0,
        surfaceTintColor: Colors.transparent,
      ),
    );
  }
}
