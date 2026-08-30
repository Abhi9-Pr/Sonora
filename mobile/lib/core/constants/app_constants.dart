class AppConstants {
  static const String appName = 'Sonora';
  static const String androidNotificationChannelId = 'com.sonora.app.audio';
  static const String androidNotificationChannelName = 'Playback';
  static const String noAdFreeSource = 'no_ad_free_source';

  static const String apiBaseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://127.0.0.1:5000',
  );
}
