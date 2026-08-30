class AuthUser {
  const AuthUser({
    required this.id,
    required this.email,
    required this.displayName,
  });

  final String id;
  final String email;
  final String displayName;
}

class AuthState {
  const AuthState({
    required this.ready,
    required this.signedIn,
    this.user,
    this.busy = false,
    this.error,
  });

  final bool ready;
  final bool signedIn;
  final AuthUser? user;
  final bool busy;
  final String? error;

  AuthState copyWith({
    bool? ready,
    bool? signedIn,
    AuthUser? user,
    bool? busy,
    String? error,
    bool clearUser = false,
    bool clearError = false,
  }) {
    return AuthState(
      ready: ready ?? this.ready,
      signedIn: signedIn ?? this.signedIn,
      user: clearUser ? null : user ?? this.user,
      busy: busy ?? this.busy,
      error: clearError ? null : error ?? this.error,
    );
  }
}
