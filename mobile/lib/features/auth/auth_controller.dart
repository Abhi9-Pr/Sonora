import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/data/api/dtos/auth_dtos.dart';
import 'package:sonora/data/api/sonora_api.dart';
import 'package:sonora/data/api/sonora_api_exception.dart';
import 'package:sonora/data/auth/token_store.dart';
import 'package:sonora/features/auth/auth_state.dart';

class AuthController extends StateNotifier<AuthState> {
  AuthController(this._tokens, this._api, {AuthState? initial})
      : super(
          initial ??
              AuthState(
                ready: true,
                signedIn: _tokens.refreshToken != null,
              ),
        );

  final TokenStore _tokens;
  final SonoraApi _api;

  Future<bool> login(String email, String password) =>
      _authenticate(() => _api.login(LoginRequest(email: email, password: password)));

  Future<bool> register(String email, String password, String displayName) =>
      _authenticate(
        () => _api.register(
          RegisterRequest(email: email, password: password, displayName: displayName),
        ),
      );

  Future<bool> refreshSession() async {
    final refreshToken = _tokens.refreshToken;
    if (refreshToken == null) {
      return false;
    }
    try {
      final result = await _api.refresh(RefreshRequest(refreshToken: refreshToken));
      await _persist(result);
      return true;
    } catch (_) {
      await forceSignOut();
      return false;
    }
  }

  Future<void> logout() async {
    final refreshToken = _tokens.refreshToken;
    if (refreshToken != null) {
      try {
        await _api.logout(RefreshRequest(refreshToken: refreshToken));
      } catch (_) {}
    }
    await forceSignOut();
  }

  Future<void> forceSignOut() async {
    await _tokens.clear();
    state = const AuthState(ready: true, signedIn: false);
  }

  Future<bool> _authenticate(Future<AuthResultDto> Function() call) async {
    state = state.copyWith(busy: true, clearError: true);
    try {
      final result = await call();
      await _persist(result);
      return true;
    } catch (error) {
      state = state.copyWith(busy: false, error: _message(error), signedIn: false);
      return false;
    }
  }

  Future<void> _persist(AuthResultDto result) async {
    await _tokens.write(accessToken: result.accessToken, refreshToken: result.refreshToken);
    state = AuthState(
      ready: true,
      signedIn: true,
      user: AuthUser(
        id: result.user.id,
        email: result.user.email,
        displayName: result.user.displayName,
      ),
    );
  }

  String _message(Object error) {
    if (error is DioException && error.error is SonoraApiException) {
      return (error.error! as SonoraApiException).message;
    }
    if (error is SonoraApiException) {
      return error.message;
    }
    return error.toString();
  }
}
