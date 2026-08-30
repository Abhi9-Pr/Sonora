import 'dart:async';

import 'package:dio/dio.dart';
import 'package:sonora/data/auth/token_store.dart';

class AuthInterceptor extends Interceptor {
  AuthInterceptor({
    required TokenStore tokenStore,
    required Future<bool> Function() refresh,
    required void Function() onSessionExpired,
    required Dio dio,
  })  : _tokens = tokenStore,
        _refresh = refresh,
        _onSessionExpired = onSessionExpired,
        _dio = dio;

  final TokenStore _tokens;
  final Future<bool> Function() _refresh;
  final void Function() _onSessionExpired;
  final Dio _dio;
  Completer<bool>? _refreshLock;

  @override
  void onRequest(RequestOptions options, RequestInterceptorHandler handler) {
    if (!_isAuthPath(options.path) && _tokens.accessToken != null) {
      options.headers['Authorization'] = 'Bearer ${_tokens.accessToken}';
    }
    handler.next(options);
  }

  @override
  Future<void> onError(DioException err, ErrorInterceptorHandler handler) async {
    if (err.response?.statusCode != 401 ||
        _isAuthPath(err.requestOptions.path) ||
        err.requestOptions.extra['authRetry'] == true) {
      handler.next(err);
      return;
    }

    final refreshed = await _refreshOnce();
    if (!refreshed || _tokens.accessToken == null) {
      _onSessionExpired();
      handler.next(err);
      return;
    }

    final request = err.requestOptions;
    request.headers['Authorization'] = 'Bearer ${_tokens.accessToken}';
    request.extra['authRetry'] = true;
    try {
      final response = await _dio.fetch<dynamic>(request);
      handler.resolve(response);
    } on DioException catch (retryError) {
      if (retryError.response?.statusCode == 401) {
        _onSessionExpired();
      }
      handler.next(retryError);
    }
  }

  Future<bool> _refreshOnce() async {
    final inFlight = _refreshLock;
    if (inFlight != null) {
      return inFlight.future;
    }

    final lock = Completer<bool>();
    _refreshLock = lock;
    try {
      final ok = await _refresh();
      lock.complete(ok);
      return ok;
    } catch (_) {
      lock.complete(false);
      return false;
    } finally {
      _refreshLock = null;
    }
  }

  bool _isAuthPath(String path) => path.contains('/v1/auth/');
}
