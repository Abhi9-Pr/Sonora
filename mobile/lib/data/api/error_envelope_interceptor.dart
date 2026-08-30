import 'package:dio/dio.dart';
import 'package:sonora/data/api/sonora_api_exception.dart';

class ErrorEnvelopeInterceptor extends Interceptor {
  @override
  void onError(DioException err, ErrorInterceptorHandler handler) {
    final envelope = _asMap(err.response?.data);
    if (envelope != null && envelope['error'] is String) {
      handler.reject(
        DioException(
          requestOptions: err.requestOptions,
          response: err.response,
          type: err.type,
          error: SonoraApiException.fromEnvelope(
            envelope,
            statusCode: err.response?.statusCode,
          ),
        ),
      );
      return;
    }
    handler.next(err);
  }

  Map<String, dynamic>? _asMap(dynamic data) {
    if (data is Map<String, dynamic>) {
      return data;
    }
    if (data is Map) {
      return Map<String, dynamic>.from(data);
    }
    return null;
  }
}
