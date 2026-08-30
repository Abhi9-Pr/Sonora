/// Normalizes Dio's base URL to an origin (`scheme://host:port`).
///
/// Trailing slashes and a trailing `/v1` (including repeats such as `/v1/v1`)
/// are stripped so a mis-set `API_BASE_URL` cannot produce `/v1/v1/...`.
String normalizeApiBaseUrl(String url) {
  var value = url.trim();
  while (true) {
    while (value.endsWith('/')) {
      value = value.substring(0, value.length - 1);
    }
    if (value.endsWith('/v1')) {
      value = value.substring(0, value.length - 3);
      continue;
    }
    break;
  }
  return value;
}

/// Debug-only: [url] must be origin-only. Retrofit paths already include `/v1`.
void assertApiBaseUrlIsOrigin(String url) {
  final uri = Uri.tryParse(url.trim());
  final hasPath = uri != null &&
      ((uri.path.isNotEmpty && uri.path != '/') ||
          uri.hasQuery ||
          uri.hasFragment);
  assert(
    !hasPath,
    'API_BASE_URL must be the origin only (scheme://host:port), with no path. '
    'Got "$url". Example: http://192.168.1.4:5080',
  );
}
