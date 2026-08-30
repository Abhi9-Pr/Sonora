import 'dart:async';

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/data/api/sonora_api_exception.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/domain/repositories/music_repository.dart';

enum SearchStatus { idle, loading, empty, data, error }

class SearchUiState {
  const SearchUiState({
    required this.query,
    required this.status,
    required this.results,
    this.errorMessage,
  });

  final String query;
  final SearchStatus status;
  final List<Track> results;
  final String? errorMessage;

  SearchUiState copyWith({
    String? query,
    SearchStatus? status,
    List<Track>? results,
    String? errorMessage,
  }) {
    return SearchUiState(
      query: query ?? this.query,
      status: status ?? this.status,
      results: results ?? this.results,
      errorMessage: errorMessage,
    );
  }
}

class SearchController extends StateNotifier<SearchUiState> {
  SearchController(this._repository)
      : super(
          const SearchUiState(
            query: '',
            status: SearchStatus.idle,
            results: [],
          ),
        );

  final MusicRepository _repository;
  Timer? _debounce;
  int _generation = 0;

  void onQueryChanged(String raw) {
    final query = raw.trim();
    _debounce?.cancel();
    if (query.isEmpty) {
      _generation++;
      state = const SearchUiState(
        query: '',
        status: SearchStatus.idle,
        results: [],
      );
      return;
    }
    _debounce = Timer(const Duration(milliseconds: 400), () {
      unawaited(_search(query));
    });
  }

  Future<void> retry() async {
    if (state.query.isEmpty) {
      return;
    }
    await _search(state.query);
  }

  Future<void> _search(String query) async {
    final generation = ++_generation;
    state = state.copyWith(query: query, status: SearchStatus.loading, errorMessage: null);
    try {
      final page = await _repository.search(q: query);
      if (generation != _generation) {
        return;
      }
      state = state.copyWith(
        status: page.results.isEmpty ? SearchStatus.empty : SearchStatus.data,
        results: page.results,
      );
    } catch (error) {
      if (generation != _generation) {
        return;
      }
      state = state.copyWith(
        status: SearchStatus.error,
        results: const [],
        errorMessage: _message(error),
      );
    }
  }

  String _message(Object error) {
    if (error is SonoraApiException) {
      return error.message;
    }
    return error.toString();
  }

  @override
  void dispose() {
    _debounce?.cancel();
    super.dispose();
  }
}
