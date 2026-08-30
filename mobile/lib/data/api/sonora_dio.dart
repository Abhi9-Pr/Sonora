import 'package:dio/dio.dart';
import 'package:flutter/foundation.dart';
import 'package:sonora/core/constants/app_constants.dart';
import 'package:sonora/data/api/api_base_url.dart';
import 'package:sonora/data/api/auth_interceptor.dart';
import 'package:sonora/data/api/error_envelope_interceptor.dart';
import 'package:sonora/data/auth/token_store.dart';

Dio createSonoraDio({
  String? baseUrl,
  TokenStore? tokenStore,
  Future<bool> Function()? refresh,
  void Function()? onSessionExpired,
}) {
  final configured = baseUrl ?? AppConstants.apiBaseUrl;
  assertApiBaseUrlIsOrigin(configured);
  final dio = Dio(
    BaseOptions(
      baseUrl: normalizeApiBaseUrl(configured),
      connectTimeout: const Duration(seconds: 10),
      sendTimeout: const Duration(seconds: 10),
      receiveTimeout: const Duration(seconds: 10),
      headers: const {'Accept': 'application/json'},
    ),
  );
  if (tokenStore != null && refresh != null && onSessionExpired != null) {
    dio.interceptors.add(
      AuthInterceptor(
        tokenStore: tokenStore,
        refresh: refresh,
        onSessionExpired: onSessionExpired,
        dio: dio,
      ),
    );
  }
  dio.interceptors.add(ErrorEnvelopeInterceptor());
  if (kDebugMode) {
    dio.interceptors.add(LogInterceptor(requestBody: true, responseBody: true));
  }
  return dio;
}
