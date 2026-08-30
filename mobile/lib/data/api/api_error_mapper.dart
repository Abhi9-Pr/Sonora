import 'package:dio/dio.dart';
import 'package:sonora/data/api/sonora_api_exception.dart';

class ApiErrorMapper {
  static const offline = SonoraApiException(
    error: 'offline',
    message: 'No network connection. Check your connection and try again.',
  );

  static const apiDown = SonoraApiException(
    error: 'api_down',
    message: 'Sonora is temporarily unavailable. Try again in a moment.',
  );

  static const sessionExpired = SonoraApiException(
    error: 'unauthorized',
    message: 'Your session expired. Sign in again.',
    statusCode: 401,
  );

  static SonoraApiException fromDio(DioException error) {
    final wrapped = error.error;
    if (wrapped is SonoraApiException) {
      return _rewrite(wrapped, error);
    }

    final status = error.response?.statusCode;
    if (status == 401) {
      return sessionExpired;
    }
    if (status != null && status >= 500) {
      return apiDown;
    }

    return switch (error.type) {
      DioExceptionType.connectionTimeout ||
      DioExceptionType.sendTimeout ||
      DioExceptionType.receiveTimeout ||
      DioExceptionType.connectionError =>
        offline,
      DioExceptionType.unknown when _looksOffline(error) => offline,
      _ => SonoraApiException(
          error: 'network_error',
          message: error.message ?? 'Something went wrong. Try again.',
          statusCode: status,
        ),
    };
  }

  static String message(Object error) {
    if (error is DioException) {
      return fromDio(error).message;
    }
    if (error is SonoraApiException) {
      return _rewrite(error, null).message;
    }
    return 'Something went wrong. Try again.';
  }

  static SonoraApiException _rewrite(SonoraApiException error, DioException? dio) {
    final status = error.statusCode ?? dio?.response?.statusCode;
    if (status == 401 || error.error == 'unauthorized') {
      return sessionExpired;
    }
    if (status != null && status >= 500) {
      return apiDown;
    }
    if (error.error == 'network_error' && dio != null) {
      return fromDio(
        DioException(
          requestOptions: dio.requestOptions,
          type: dio.type,
          message: dio.message,
          response: dio.response,
        ),
      );
    }
    return error;
  }

  static bool _looksOffline(DioException error) {
    final text = '${error.message} ${error.error}';
    return text.contains('SocketException') ||
        text.contains('Failed host lookup') ||
        text.contains('Network is unreachable') ||
        text.contains('Connection refused');
  }
}
