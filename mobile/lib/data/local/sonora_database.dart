import 'dart:io';

import 'package:drift/drift.dart';
import 'package:drift/native.dart';
import 'package:path/path.dart' as p;
import 'package:path_provider/path_provider.dart';

part 'sonora_database.g.dart';

class LikedTracks extends Table {
  TextColumn get trackId => text()();
  TextColumn get title => text()();
  TextColumn get artistsJson => text()();
  IntColumn get durationMs => integer().nullable()();
  TextColumn get artworkUrl => text().nullable()();
  TextColumn get sourcesJson => text()();
  TextColumn get bestSource => text()();
  DateTimeColumn get addedAt => dateTime()();

  @override
  Set<Column<Object>> get primaryKey => {trackId};
}

class CachedPlaylists extends Table {
  TextColumn get id => text()();
  TextColumn get name => text()();
  TextColumn get description => text().nullable()();
  IntColumn get itemCount => integer()();
  DateTimeColumn get createdAt => dateTime()();
  DateTimeColumn get updatedAt => dateTime()();

  @override
  Set<Column<Object>> get primaryKey => {id};
}

class CachedPlaylistItems extends Table {
  TextColumn get playlistId => text()();
  TextColumn get trackId => text()();
  IntColumn get position => integer()();
  DateTimeColumn get addedAt => dateTime()();
  TextColumn get title => text()();
  TextColumn get artistsJson => text()();
  IntColumn get durationMs => integer().nullable()();
  TextColumn get artworkUrl => text().nullable()();
  TextColumn get sourcesJson => text()();
  TextColumn get bestSource => text()();

  @override
  Set<Column<Object>> get primaryKey => {playlistId, trackId};
}

@DriftDatabase(tables: [LikedTracks, CachedPlaylists, CachedPlaylistItems])
class SonoraDatabase extends _$SonoraDatabase {
  SonoraDatabase(super.executor);

  @override
  int get schemaVersion => 1;

  static QueryExecutor openConnection() {
    return LazyDatabase(() async {
      final dir = await getApplicationDocumentsDirectory();
      final file = File(p.join(dir.path, 'sonora.sqlite'));
      return NativeDatabase.createInBackground(file);
    });
  }

  static SonoraDatabase memory() => SonoraDatabase(NativeDatabase.memory());
}
