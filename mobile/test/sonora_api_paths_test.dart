import 'dart:io';

import 'package:flutter_test/flutter_test.dart';

final _httpPathAnnotation = RegExp(
  r"@(GET|POST|PUT|PATCH|DELETE)\('([^']*)'\)",
);

final _generatedComposePath = RegExp(
  r"\.compose\(\s*_dio\.options,\s*'([^']*)'",
  multiLine: true,
);

void main() {
  test('every SonoraApi path annotation starts with /v1/', () {
    final source = File('lib/data/api/sonora_api.dart').readAsStringSync();
    final annotated = _httpPathAnnotation
        .allMatches(source)
        .map((m) => m.group(2)!)
        .toList();
    expect(
      annotated,
      isNotEmpty,
      reason: 'Expected HTTP path annotations on SonoraApi.',
    );

    final generated = File('lib/data/api/sonora_api.g.dart').readAsStringSync();
    final composed = _generatedComposePath
        .allMatches(generated)
        .map((m) => m.group(1)!)
        .toList();
    expect(composed, isNotEmpty);
    expect(
      composed.length,
      annotated.length,
      reason: 'Generated Retrofit client must have one path per SonoraApi method.',
    );

    for (final path in [...annotated, ...composed]) {
      expect(
        path.startsWith('/'),
        isTrue,
        reason: 'Path "$path" must start with a leading slash.',
      );
      expect(
        path.startsWith('/v1/'),
        isTrue,
        reason:
            'Path "$path" must keep /v1 on the Retrofit method, not the base URL.',
      );
    }
  });
}
