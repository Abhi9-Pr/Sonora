import 'package:sonora/domain/models/track.dart';

class SearchPage {
  const SearchPage({
    required this.results,
    required this.degradedSources,
  });

  final List<Track> results;
  final List<String> degradedSources;
}
