abstract class TokenStore {
  String? get accessToken;
  String? get refreshToken;

  Future<void> hydrate();

  Future<void> write({required String accessToken, required String refreshToken});

  Future<void> clear();
}
