import 'package:flutter_test/flutter_test.dart';
import 'package:sonora/data/api/api_base_url.dart';
import 'package:sonora/data/api/sonora_dio.dart';

void main() {
  group('normalizeApiBaseUrl', () {
    test('leaves an origin unchanged', () {
      expect(normalizeApiBaseUrl('http://192.168.1.4:5080'), 'http://192.168.1.4:5080');
    });

    test('strips a trailing slash and trailing /v1', () {
      expect(
        normalizeApiBaseUrl('http://192.168.1.4:5080/v1/'),
        'http://192.168.1.4:5080',
      );
      expect(
        normalizeApiBaseUrl('http://192.168.1.4:5080/v1/v1'),
        'http://192.168.1.4:5080',
      );
    });
  });

  test('createSonoraDio uses the normalized origin', () {
    final dio = createSonoraDio(baseUrl: 'http://127.0.0.1:5000/');
    expect(dio.options.baseUrl, 'http://127.0.0.1:5000');
  });

  test('assertApiBaseUrlIsOrigin fails when a path is present', () {
    expect(
      () => assertApiBaseUrlIsOrigin('http://192.168.1.4:5080/v1'),
      throwsA(
        isA<AssertionError>().having(
          (e) => e.message,
          'message',
          contains('scheme://host:port'),
        ),
      ),
    );
  });
}
