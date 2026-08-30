import 'package:flutter/services.dart';

class Haptics {
  static Future<void> tap() => HapticFeedback.lightImpact();

  static Future<void> selection() => HapticFeedback.selectionClick();
}
