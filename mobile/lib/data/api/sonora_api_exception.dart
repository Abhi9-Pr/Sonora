class SonoraApiException implements Exception {
  const SonoraApiException({
    required this.error,
    required this.message,
    this.statusCode,
    this.retryAfterSeconds,
    this.traceId,
    this.availableWithAds,
  });

  final String error;
  final String message;
  final int? statusCode;
  final int? retryAfterSeconds;
  final String? traceId;
  final List<String>? availableWithAds;

  bool get isNoAdFreeSource => error == 'no_ad_free_source';

  factory SonoraApiException.fromEnvelope(
    Map<String, dynamic> json, {
    int? statusCode,
  }) {
    final ads = json['availableWithAds'];
    return SonoraApiException(
      error: json['error'] as String? ?? 'unknown_error',
      message: json['message'] as String? ??
          (json['error'] == 'no_ad_free_source'
              ? 'No ad-free source is available for this track.'
              : 'Request failed.'),
      statusCode: statusCode,
      retryAfterSeconds: json['retryAfterSeconds'] as int?,
      traceId: json['traceId'] as String?,
      availableWithAds: ads is List ? ads.map((item) => '$item').toList() : null,
    );
  }

  @override
  String toString() => 'SonoraApiException($error: $message)';
}
