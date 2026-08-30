import 'package:audio_service/audio_service.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:sonora/core/app.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/data/auth/secure_token_store.dart';
import 'package:sonora/data/local/sonora_database.dart';
import 'package:sonora/features/auth/auth_controller.dart';
import 'package:sonora/features/auth/auth_state.dart';

void main() {
  testWidgets('Unsigned users land on sign in', (tester) async {
    final store = MemoryTokenStore();
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          audioHandlerProvider.overrideWithValue(_FakeAudioHandler()),
          tokenStoreProvider.overrideWithValue(store),
          sonoraDatabaseProvider.overrideWithValue(SonoraDatabase.memory()),
          authControllerProvider.overrideWith(
            (ref) => AuthController(
              store,
              ref.watch(authApiProvider),
              initial: const AuthState(ready: true, signedIn: false),
            ),
          ),
        ],
        child: const SonoraApp(),
      ),
    );
    await tester.pumpAndSettle();

    expect(find.text('Sign in'), findsWidgets);
  });
}

class _FakeAudioHandler extends BaseAudioHandler {
  @override
  Future<void> play() async {}

  @override
  Future<void> pause() async {}
}
