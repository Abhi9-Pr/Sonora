// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'sonora_database.dart';

// ignore_for_file: type=lint
class $LikedTracksTable extends LikedTracks
    with TableInfo<$LikedTracksTable, LikedTrack> {
  @override
  final GeneratedDatabase attachedDatabase;
  final String? _alias;
  $LikedTracksTable(this.attachedDatabase, [this._alias]);
  static const VerificationMeta _trackIdMeta = const VerificationMeta(
    'trackId',
  );
  @override
  late final GeneratedColumn<String> trackId = GeneratedColumn<String>(
    'track_id',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _titleMeta = const VerificationMeta('title');
  @override
  late final GeneratedColumn<String> title = GeneratedColumn<String>(
    'title',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _artistsJsonMeta = const VerificationMeta(
    'artistsJson',
  );
  @override
  late final GeneratedColumn<String> artistsJson = GeneratedColumn<String>(
    'artists_json',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _durationMsMeta = const VerificationMeta(
    'durationMs',
  );
  @override
  late final GeneratedColumn<int> durationMs = GeneratedColumn<int>(
    'duration_ms',
    aliasedName,
    true,
    type: DriftSqlType.int,
    requiredDuringInsert: false,
  );
  static const VerificationMeta _artworkUrlMeta = const VerificationMeta(
    'artworkUrl',
  );
  @override
  late final GeneratedColumn<String> artworkUrl = GeneratedColumn<String>(
    'artwork_url',
    aliasedName,
    true,
    type: DriftSqlType.string,
    requiredDuringInsert: false,
  );
  static const VerificationMeta _sourcesJsonMeta = const VerificationMeta(
    'sourcesJson',
  );
  @override
  late final GeneratedColumn<String> sourcesJson = GeneratedColumn<String>(
    'sources_json',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _bestSourceMeta = const VerificationMeta(
    'bestSource',
  );
  @override
  late final GeneratedColumn<String> bestSource = GeneratedColumn<String>(
    'best_source',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _addedAtMeta = const VerificationMeta(
    'addedAt',
  );
  @override
  late final GeneratedColumn<DateTime> addedAt = GeneratedColumn<DateTime>(
    'added_at',
    aliasedName,
    false,
    type: DriftSqlType.dateTime,
    requiredDuringInsert: true,
  );
  @override
  List<GeneratedColumn> get $columns => [
    trackId,
    title,
    artistsJson,
    durationMs,
    artworkUrl,
    sourcesJson,
    bestSource,
    addedAt,
  ];
  @override
  String get aliasedName => _alias ?? actualTableName;
  @override
  String get actualTableName => $name;
  static const String $name = 'liked_tracks';
  @override
  VerificationContext validateIntegrity(
    Insertable<LikedTrack> instance, {
    bool isInserting = false,
  }) {
    final context = VerificationContext();
    final data = instance.toColumns(true);
    if (data.containsKey('track_id')) {
      context.handle(
        _trackIdMeta,
        trackId.isAcceptableOrUnknown(data['track_id']!, _trackIdMeta),
      );
    } else if (isInserting) {
      context.missing(_trackIdMeta);
    }
    if (data.containsKey('title')) {
      context.handle(
        _titleMeta,
        title.isAcceptableOrUnknown(data['title']!, _titleMeta),
      );
    } else if (isInserting) {
      context.missing(_titleMeta);
    }
    if (data.containsKey('artists_json')) {
      context.handle(
        _artistsJsonMeta,
        artistsJson.isAcceptableOrUnknown(
          data['artists_json']!,
          _artistsJsonMeta,
        ),
      );
    } else if (isInserting) {
      context.missing(_artistsJsonMeta);
    }
    if (data.containsKey('duration_ms')) {
      context.handle(
        _durationMsMeta,
        durationMs.isAcceptableOrUnknown(data['duration_ms']!, _durationMsMeta),
      );
    }
    if (data.containsKey('artwork_url')) {
      context.handle(
        _artworkUrlMeta,
        artworkUrl.isAcceptableOrUnknown(data['artwork_url']!, _artworkUrlMeta),
      );
    }
    if (data.containsKey('sources_json')) {
      context.handle(
        _sourcesJsonMeta,
        sourcesJson.isAcceptableOrUnknown(
          data['sources_json']!,
          _sourcesJsonMeta,
        ),
      );
    } else if (isInserting) {
      context.missing(_sourcesJsonMeta);
    }
    if (data.containsKey('best_source')) {
      context.handle(
        _bestSourceMeta,
        bestSource.isAcceptableOrUnknown(data['best_source']!, _bestSourceMeta),
      );
    } else if (isInserting) {
      context.missing(_bestSourceMeta);
    }
    if (data.containsKey('added_at')) {
      context.handle(
        _addedAtMeta,
        addedAt.isAcceptableOrUnknown(data['added_at']!, _addedAtMeta),
      );
    } else if (isInserting) {
      context.missing(_addedAtMeta);
    }
    return context;
  }

  @override
  Set<GeneratedColumn> get $primaryKey => {trackId};
  @override
  LikedTrack map(Map<String, dynamic> data, {String? tablePrefix}) {
    final effectivePrefix = tablePrefix != null ? '$tablePrefix.' : '';
    return LikedTrack(
      trackId: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}track_id'],
      )!,
      title: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}title'],
      )!,
      artistsJson: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}artists_json'],
      )!,
      durationMs: attachedDatabase.typeMapping.read(
        DriftSqlType.int,
        data['${effectivePrefix}duration_ms'],
      ),
      artworkUrl: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}artwork_url'],
      ),
      sourcesJson: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}sources_json'],
      )!,
      bestSource: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}best_source'],
      )!,
      addedAt: attachedDatabase.typeMapping.read(
        DriftSqlType.dateTime,
        data['${effectivePrefix}added_at'],
      )!,
    );
  }

  @override
  $LikedTracksTable createAlias(String alias) {
    return $LikedTracksTable(attachedDatabase, alias);
  }
}

class LikedTrack extends DataClass implements Insertable<LikedTrack> {
  final String trackId;
  final String title;
  final String artistsJson;
  final int? durationMs;
  final String? artworkUrl;
  final String sourcesJson;
  final String bestSource;
  final DateTime addedAt;
  const LikedTrack({
    required this.trackId,
    required this.title,
    required this.artistsJson,
    this.durationMs,
    this.artworkUrl,
    required this.sourcesJson,
    required this.bestSource,
    required this.addedAt,
  });
  @override
  Map<String, Expression> toColumns(bool nullToAbsent) {
    final map = <String, Expression>{};
    map['track_id'] = Variable<String>(trackId);
    map['title'] = Variable<String>(title);
    map['artists_json'] = Variable<String>(artistsJson);
    if (!nullToAbsent || durationMs != null) {
      map['duration_ms'] = Variable<int>(durationMs);
    }
    if (!nullToAbsent || artworkUrl != null) {
      map['artwork_url'] = Variable<String>(artworkUrl);
    }
    map['sources_json'] = Variable<String>(sourcesJson);
    map['best_source'] = Variable<String>(bestSource);
    map['added_at'] = Variable<DateTime>(addedAt);
    return map;
  }

  LikedTracksCompanion toCompanion(bool nullToAbsent) {
    return LikedTracksCompanion(
      trackId: Value(trackId),
      title: Value(title),
      artistsJson: Value(artistsJson),
      durationMs: durationMs == null && nullToAbsent
          ? const Value.absent()
          : Value(durationMs),
      artworkUrl: artworkUrl == null && nullToAbsent
          ? const Value.absent()
          : Value(artworkUrl),
      sourcesJson: Value(sourcesJson),
      bestSource: Value(bestSource),
      addedAt: Value(addedAt),
    );
  }

  factory LikedTrack.fromJson(
    Map<String, dynamic> json, {
    ValueSerializer? serializer,
  }) {
    serializer ??= driftRuntimeOptions.defaultSerializer;
    return LikedTrack(
      trackId: serializer.fromJson<String>(json['trackId']),
      title: serializer.fromJson<String>(json['title']),
      artistsJson: serializer.fromJson<String>(json['artistsJson']),
      durationMs: serializer.fromJson<int?>(json['durationMs']),
      artworkUrl: serializer.fromJson<String?>(json['artworkUrl']),
      sourcesJson: serializer.fromJson<String>(json['sourcesJson']),
      bestSource: serializer.fromJson<String>(json['bestSource']),
      addedAt: serializer.fromJson<DateTime>(json['addedAt']),
    );
  }
  @override
  Map<String, dynamic> toJson({ValueSerializer? serializer}) {
    serializer ??= driftRuntimeOptions.defaultSerializer;
    return <String, dynamic>{
      'trackId': serializer.toJson<String>(trackId),
      'title': serializer.toJson<String>(title),
      'artistsJson': serializer.toJson<String>(artistsJson),
      'durationMs': serializer.toJson<int?>(durationMs),
      'artworkUrl': serializer.toJson<String?>(artworkUrl),
      'sourcesJson': serializer.toJson<String>(sourcesJson),
      'bestSource': serializer.toJson<String>(bestSource),
      'addedAt': serializer.toJson<DateTime>(addedAt),
    };
  }

  LikedTrack copyWith({
    String? trackId,
    String? title,
    String? artistsJson,
    Value<int?> durationMs = const Value.absent(),
    Value<String?> artworkUrl = const Value.absent(),
    String? sourcesJson,
    String? bestSource,
    DateTime? addedAt,
  }) => LikedTrack(
    trackId: trackId ?? this.trackId,
    title: title ?? this.title,
    artistsJson: artistsJson ?? this.artistsJson,
    durationMs: durationMs.present ? durationMs.value : this.durationMs,
    artworkUrl: artworkUrl.present ? artworkUrl.value : this.artworkUrl,
    sourcesJson: sourcesJson ?? this.sourcesJson,
    bestSource: bestSource ?? this.bestSource,
    addedAt: addedAt ?? this.addedAt,
  );
  LikedTrack copyWithCompanion(LikedTracksCompanion data) {
    return LikedTrack(
      trackId: data.trackId.present ? data.trackId.value : this.trackId,
      title: data.title.present ? data.title.value : this.title,
      artistsJson: data.artistsJson.present
          ? data.artistsJson.value
          : this.artistsJson,
      durationMs: data.durationMs.present
          ? data.durationMs.value
          : this.durationMs,
      artworkUrl: data.artworkUrl.present
          ? data.artworkUrl.value
          : this.artworkUrl,
      sourcesJson: data.sourcesJson.present
          ? data.sourcesJson.value
          : this.sourcesJson,
      bestSource: data.bestSource.present
          ? data.bestSource.value
          : this.bestSource,
      addedAt: data.addedAt.present ? data.addedAt.value : this.addedAt,
    );
  }

  @override
  String toString() {
    return (StringBuffer('LikedTrack(')
          ..write('trackId: $trackId, ')
          ..write('title: $title, ')
          ..write('artistsJson: $artistsJson, ')
          ..write('durationMs: $durationMs, ')
          ..write('artworkUrl: $artworkUrl, ')
          ..write('sourcesJson: $sourcesJson, ')
          ..write('bestSource: $bestSource, ')
          ..write('addedAt: $addedAt')
          ..write(')'))
        .toString();
  }

  @override
  int get hashCode => Object.hash(
    trackId,
    title,
    artistsJson,
    durationMs,
    artworkUrl,
    sourcesJson,
    bestSource,
    addedAt,
  );
  @override
  bool operator ==(Object other) =>
      identical(this, other) ||
      (other is LikedTrack &&
          other.trackId == this.trackId &&
          other.title == this.title &&
          other.artistsJson == this.artistsJson &&
          other.durationMs == this.durationMs &&
          other.artworkUrl == this.artworkUrl &&
          other.sourcesJson == this.sourcesJson &&
          other.bestSource == this.bestSource &&
          other.addedAt == this.addedAt);
}

class LikedTracksCompanion extends UpdateCompanion<LikedTrack> {
  final Value<String> trackId;
  final Value<String> title;
  final Value<String> artistsJson;
  final Value<int?> durationMs;
  final Value<String?> artworkUrl;
  final Value<String> sourcesJson;
  final Value<String> bestSource;
  final Value<DateTime> addedAt;
  final Value<int> rowid;
  const LikedTracksCompanion({
    this.trackId = const Value.absent(),
    this.title = const Value.absent(),
    this.artistsJson = const Value.absent(),
    this.durationMs = const Value.absent(),
    this.artworkUrl = const Value.absent(),
    this.sourcesJson = const Value.absent(),
    this.bestSource = const Value.absent(),
    this.addedAt = const Value.absent(),
    this.rowid = const Value.absent(),
  });
  LikedTracksCompanion.insert({
    required String trackId,
    required String title,
    required String artistsJson,
    this.durationMs = const Value.absent(),
    this.artworkUrl = const Value.absent(),
    required String sourcesJson,
    required String bestSource,
    required DateTime addedAt,
    this.rowid = const Value.absent(),
  }) : trackId = Value(trackId),
       title = Value(title),
       artistsJson = Value(artistsJson),
       sourcesJson = Value(sourcesJson),
       bestSource = Value(bestSource),
       addedAt = Value(addedAt);
  static Insertable<LikedTrack> custom({
    Expression<String>? trackId,
    Expression<String>? title,
    Expression<String>? artistsJson,
    Expression<int>? durationMs,
    Expression<String>? artworkUrl,
    Expression<String>? sourcesJson,
    Expression<String>? bestSource,
    Expression<DateTime>? addedAt,
    Expression<int>? rowid,
  }) {
    return RawValuesInsertable({
      if (trackId != null) 'track_id': trackId,
      if (title != null) 'title': title,
      if (artistsJson != null) 'artists_json': artistsJson,
      if (durationMs != null) 'duration_ms': durationMs,
      if (artworkUrl != null) 'artwork_url': artworkUrl,
      if (sourcesJson != null) 'sources_json': sourcesJson,
      if (bestSource != null) 'best_source': bestSource,
      if (addedAt != null) 'added_at': addedAt,
      if (rowid != null) 'rowid': rowid,
    });
  }

  LikedTracksCompanion copyWith({
    Value<String>? trackId,
    Value<String>? title,
    Value<String>? artistsJson,
    Value<int?>? durationMs,
    Value<String?>? artworkUrl,
    Value<String>? sourcesJson,
    Value<String>? bestSource,
    Value<DateTime>? addedAt,
    Value<int>? rowid,
  }) {
    return LikedTracksCompanion(
      trackId: trackId ?? this.trackId,
      title: title ?? this.title,
      artistsJson: artistsJson ?? this.artistsJson,
      durationMs: durationMs ?? this.durationMs,
      artworkUrl: artworkUrl ?? this.artworkUrl,
      sourcesJson: sourcesJson ?? this.sourcesJson,
      bestSource: bestSource ?? this.bestSource,
      addedAt: addedAt ?? this.addedAt,
      rowid: rowid ?? this.rowid,
    );
  }

  @override
  Map<String, Expression> toColumns(bool nullToAbsent) {
    final map = <String, Expression>{};
    if (trackId.present) {
      map['track_id'] = Variable<String>(trackId.value);
    }
    if (title.present) {
      map['title'] = Variable<String>(title.value);
    }
    if (artistsJson.present) {
      map['artists_json'] = Variable<String>(artistsJson.value);
    }
    if (durationMs.present) {
      map['duration_ms'] = Variable<int>(durationMs.value);
    }
    if (artworkUrl.present) {
      map['artwork_url'] = Variable<String>(artworkUrl.value);
    }
    if (sourcesJson.present) {
      map['sources_json'] = Variable<String>(sourcesJson.value);
    }
    if (bestSource.present) {
      map['best_source'] = Variable<String>(bestSource.value);
    }
    if (addedAt.present) {
      map['added_at'] = Variable<DateTime>(addedAt.value);
    }
    if (rowid.present) {
      map['rowid'] = Variable<int>(rowid.value);
    }
    return map;
  }

  @override
  String toString() {
    return (StringBuffer('LikedTracksCompanion(')
          ..write('trackId: $trackId, ')
          ..write('title: $title, ')
          ..write('artistsJson: $artistsJson, ')
          ..write('durationMs: $durationMs, ')
          ..write('artworkUrl: $artworkUrl, ')
          ..write('sourcesJson: $sourcesJson, ')
          ..write('bestSource: $bestSource, ')
          ..write('addedAt: $addedAt, ')
          ..write('rowid: $rowid')
          ..write(')'))
        .toString();
  }
}

class $CachedPlaylistsTable extends CachedPlaylists
    with TableInfo<$CachedPlaylistsTable, CachedPlaylist> {
  @override
  final GeneratedDatabase attachedDatabase;
  final String? _alias;
  $CachedPlaylistsTable(this.attachedDatabase, [this._alias]);
  static const VerificationMeta _idMeta = const VerificationMeta('id');
  @override
  late final GeneratedColumn<String> id = GeneratedColumn<String>(
    'id',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _nameMeta = const VerificationMeta('name');
  @override
  late final GeneratedColumn<String> name = GeneratedColumn<String>(
    'name',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _descriptionMeta = const VerificationMeta(
    'description',
  );
  @override
  late final GeneratedColumn<String> description = GeneratedColumn<String>(
    'description',
    aliasedName,
    true,
    type: DriftSqlType.string,
    requiredDuringInsert: false,
  );
  static const VerificationMeta _itemCountMeta = const VerificationMeta(
    'itemCount',
  );
  @override
  late final GeneratedColumn<int> itemCount = GeneratedColumn<int>(
    'item_count',
    aliasedName,
    false,
    type: DriftSqlType.int,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _createdAtMeta = const VerificationMeta(
    'createdAt',
  );
  @override
  late final GeneratedColumn<DateTime> createdAt = GeneratedColumn<DateTime>(
    'created_at',
    aliasedName,
    false,
    type: DriftSqlType.dateTime,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _updatedAtMeta = const VerificationMeta(
    'updatedAt',
  );
  @override
  late final GeneratedColumn<DateTime> updatedAt = GeneratedColumn<DateTime>(
    'updated_at',
    aliasedName,
    false,
    type: DriftSqlType.dateTime,
    requiredDuringInsert: true,
  );
  @override
  List<GeneratedColumn> get $columns => [
    id,
    name,
    description,
    itemCount,
    createdAt,
    updatedAt,
  ];
  @override
  String get aliasedName => _alias ?? actualTableName;
  @override
  String get actualTableName => $name;
  static const String $name = 'cached_playlists';
  @override
  VerificationContext validateIntegrity(
    Insertable<CachedPlaylist> instance, {
    bool isInserting = false,
  }) {
    final context = VerificationContext();
    final data = instance.toColumns(true);
    if (data.containsKey('id')) {
      context.handle(_idMeta, id.isAcceptableOrUnknown(data['id']!, _idMeta));
    } else if (isInserting) {
      context.missing(_idMeta);
    }
    if (data.containsKey('name')) {
      context.handle(
        _nameMeta,
        name.isAcceptableOrUnknown(data['name']!, _nameMeta),
      );
    } else if (isInserting) {
      context.missing(_nameMeta);
    }
    if (data.containsKey('description')) {
      context.handle(
        _descriptionMeta,
        description.isAcceptableOrUnknown(
          data['description']!,
          _descriptionMeta,
        ),
      );
    }
    if (data.containsKey('item_count')) {
      context.handle(
        _itemCountMeta,
        itemCount.isAcceptableOrUnknown(data['item_count']!, _itemCountMeta),
      );
    } else if (isInserting) {
      context.missing(_itemCountMeta);
    }
    if (data.containsKey('created_at')) {
      context.handle(
        _createdAtMeta,
        createdAt.isAcceptableOrUnknown(data['created_at']!, _createdAtMeta),
      );
    } else if (isInserting) {
      context.missing(_createdAtMeta);
    }
    if (data.containsKey('updated_at')) {
      context.handle(
        _updatedAtMeta,
        updatedAt.isAcceptableOrUnknown(data['updated_at']!, _updatedAtMeta),
      );
    } else if (isInserting) {
      context.missing(_updatedAtMeta);
    }
    return context;
  }

  @override
  Set<GeneratedColumn> get $primaryKey => {id};
  @override
  CachedPlaylist map(Map<String, dynamic> data, {String? tablePrefix}) {
    final effectivePrefix = tablePrefix != null ? '$tablePrefix.' : '';
    return CachedPlaylist(
      id: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}id'],
      )!,
      name: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}name'],
      )!,
      description: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}description'],
      ),
      itemCount: attachedDatabase.typeMapping.read(
        DriftSqlType.int,
        data['${effectivePrefix}item_count'],
      )!,
      createdAt: attachedDatabase.typeMapping.read(
        DriftSqlType.dateTime,
        data['${effectivePrefix}created_at'],
      )!,
      updatedAt: attachedDatabase.typeMapping.read(
        DriftSqlType.dateTime,
        data['${effectivePrefix}updated_at'],
      )!,
    );
  }

  @override
  $CachedPlaylistsTable createAlias(String alias) {
    return $CachedPlaylistsTable(attachedDatabase, alias);
  }
}

class CachedPlaylist extends DataClass implements Insertable<CachedPlaylist> {
  final String id;
  final String name;
  final String? description;
  final int itemCount;
  final DateTime createdAt;
  final DateTime updatedAt;
  const CachedPlaylist({
    required this.id,
    required this.name,
    this.description,
    required this.itemCount,
    required this.createdAt,
    required this.updatedAt,
  });
  @override
  Map<String, Expression> toColumns(bool nullToAbsent) {
    final map = <String, Expression>{};
    map['id'] = Variable<String>(id);
    map['name'] = Variable<String>(name);
    if (!nullToAbsent || description != null) {
      map['description'] = Variable<String>(description);
    }
    map['item_count'] = Variable<int>(itemCount);
    map['created_at'] = Variable<DateTime>(createdAt);
    map['updated_at'] = Variable<DateTime>(updatedAt);
    return map;
  }

  CachedPlaylistsCompanion toCompanion(bool nullToAbsent) {
    return CachedPlaylistsCompanion(
      id: Value(id),
      name: Value(name),
      description: description == null && nullToAbsent
          ? const Value.absent()
          : Value(description),
      itemCount: Value(itemCount),
      createdAt: Value(createdAt),
      updatedAt: Value(updatedAt),
    );
  }

  factory CachedPlaylist.fromJson(
    Map<String, dynamic> json, {
    ValueSerializer? serializer,
  }) {
    serializer ??= driftRuntimeOptions.defaultSerializer;
    return CachedPlaylist(
      id: serializer.fromJson<String>(json['id']),
      name: serializer.fromJson<String>(json['name']),
      description: serializer.fromJson<String?>(json['description']),
      itemCount: serializer.fromJson<int>(json['itemCount']),
      createdAt: serializer.fromJson<DateTime>(json['createdAt']),
      updatedAt: serializer.fromJson<DateTime>(json['updatedAt']),
    );
  }
  @override
  Map<String, dynamic> toJson({ValueSerializer? serializer}) {
    serializer ??= driftRuntimeOptions.defaultSerializer;
    return <String, dynamic>{
      'id': serializer.toJson<String>(id),
      'name': serializer.toJson<String>(name),
      'description': serializer.toJson<String?>(description),
      'itemCount': serializer.toJson<int>(itemCount),
      'createdAt': serializer.toJson<DateTime>(createdAt),
      'updatedAt': serializer.toJson<DateTime>(updatedAt),
    };
  }

  CachedPlaylist copyWith({
    String? id,
    String? name,
    Value<String?> description = const Value.absent(),
    int? itemCount,
    DateTime? createdAt,
    DateTime? updatedAt,
  }) => CachedPlaylist(
    id: id ?? this.id,
    name: name ?? this.name,
    description: description.present ? description.value : this.description,
    itemCount: itemCount ?? this.itemCount,
    createdAt: createdAt ?? this.createdAt,
    updatedAt: updatedAt ?? this.updatedAt,
  );
  CachedPlaylist copyWithCompanion(CachedPlaylistsCompanion data) {
    return CachedPlaylist(
      id: data.id.present ? data.id.value : this.id,
      name: data.name.present ? data.name.value : this.name,
      description: data.description.present
          ? data.description.value
          : this.description,
      itemCount: data.itemCount.present ? data.itemCount.value : this.itemCount,
      createdAt: data.createdAt.present ? data.createdAt.value : this.createdAt,
      updatedAt: data.updatedAt.present ? data.updatedAt.value : this.updatedAt,
    );
  }

  @override
  String toString() {
    return (StringBuffer('CachedPlaylist(')
          ..write('id: $id, ')
          ..write('name: $name, ')
          ..write('description: $description, ')
          ..write('itemCount: $itemCount, ')
          ..write('createdAt: $createdAt, ')
          ..write('updatedAt: $updatedAt')
          ..write(')'))
        .toString();
  }

  @override
  int get hashCode =>
      Object.hash(id, name, description, itemCount, createdAt, updatedAt);
  @override
  bool operator ==(Object other) =>
      identical(this, other) ||
      (other is CachedPlaylist &&
          other.id == this.id &&
          other.name == this.name &&
          other.description == this.description &&
          other.itemCount == this.itemCount &&
          other.createdAt == this.createdAt &&
          other.updatedAt == this.updatedAt);
}

class CachedPlaylistsCompanion extends UpdateCompanion<CachedPlaylist> {
  final Value<String> id;
  final Value<String> name;
  final Value<String?> description;
  final Value<int> itemCount;
  final Value<DateTime> createdAt;
  final Value<DateTime> updatedAt;
  final Value<int> rowid;
  const CachedPlaylistsCompanion({
    this.id = const Value.absent(),
    this.name = const Value.absent(),
    this.description = const Value.absent(),
    this.itemCount = const Value.absent(),
    this.createdAt = const Value.absent(),
    this.updatedAt = const Value.absent(),
    this.rowid = const Value.absent(),
  });
  CachedPlaylistsCompanion.insert({
    required String id,
    required String name,
    this.description = const Value.absent(),
    required int itemCount,
    required DateTime createdAt,
    required DateTime updatedAt,
    this.rowid = const Value.absent(),
  }) : id = Value(id),
       name = Value(name),
       itemCount = Value(itemCount),
       createdAt = Value(createdAt),
       updatedAt = Value(updatedAt);
  static Insertable<CachedPlaylist> custom({
    Expression<String>? id,
    Expression<String>? name,
    Expression<String>? description,
    Expression<int>? itemCount,
    Expression<DateTime>? createdAt,
    Expression<DateTime>? updatedAt,
    Expression<int>? rowid,
  }) {
    return RawValuesInsertable({
      if (id != null) 'id': id,
      if (name != null) 'name': name,
      if (description != null) 'description': description,
      if (itemCount != null) 'item_count': itemCount,
      if (createdAt != null) 'created_at': createdAt,
      if (updatedAt != null) 'updated_at': updatedAt,
      if (rowid != null) 'rowid': rowid,
    });
  }

  CachedPlaylistsCompanion copyWith({
    Value<String>? id,
    Value<String>? name,
    Value<String?>? description,
    Value<int>? itemCount,
    Value<DateTime>? createdAt,
    Value<DateTime>? updatedAt,
    Value<int>? rowid,
  }) {
    return CachedPlaylistsCompanion(
      id: id ?? this.id,
      name: name ?? this.name,
      description: description ?? this.description,
      itemCount: itemCount ?? this.itemCount,
      createdAt: createdAt ?? this.createdAt,
      updatedAt: updatedAt ?? this.updatedAt,
      rowid: rowid ?? this.rowid,
    );
  }

  @override
  Map<String, Expression> toColumns(bool nullToAbsent) {
    final map = <String, Expression>{};
    if (id.present) {
      map['id'] = Variable<String>(id.value);
    }
    if (name.present) {
      map['name'] = Variable<String>(name.value);
    }
    if (description.present) {
      map['description'] = Variable<String>(description.value);
    }
    if (itemCount.present) {
      map['item_count'] = Variable<int>(itemCount.value);
    }
    if (createdAt.present) {
      map['created_at'] = Variable<DateTime>(createdAt.value);
    }
    if (updatedAt.present) {
      map['updated_at'] = Variable<DateTime>(updatedAt.value);
    }
    if (rowid.present) {
      map['rowid'] = Variable<int>(rowid.value);
    }
    return map;
  }

  @override
  String toString() {
    return (StringBuffer('CachedPlaylistsCompanion(')
          ..write('id: $id, ')
          ..write('name: $name, ')
          ..write('description: $description, ')
          ..write('itemCount: $itemCount, ')
          ..write('createdAt: $createdAt, ')
          ..write('updatedAt: $updatedAt, ')
          ..write('rowid: $rowid')
          ..write(')'))
        .toString();
  }
}

class $CachedPlaylistItemsTable extends CachedPlaylistItems
    with TableInfo<$CachedPlaylistItemsTable, CachedPlaylistItem> {
  @override
  final GeneratedDatabase attachedDatabase;
  final String? _alias;
  $CachedPlaylistItemsTable(this.attachedDatabase, [this._alias]);
  static const VerificationMeta _playlistIdMeta = const VerificationMeta(
    'playlistId',
  );
  @override
  late final GeneratedColumn<String> playlistId = GeneratedColumn<String>(
    'playlist_id',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _trackIdMeta = const VerificationMeta(
    'trackId',
  );
  @override
  late final GeneratedColumn<String> trackId = GeneratedColumn<String>(
    'track_id',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _positionMeta = const VerificationMeta(
    'position',
  );
  @override
  late final GeneratedColumn<int> position = GeneratedColumn<int>(
    'position',
    aliasedName,
    false,
    type: DriftSqlType.int,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _addedAtMeta = const VerificationMeta(
    'addedAt',
  );
  @override
  late final GeneratedColumn<DateTime> addedAt = GeneratedColumn<DateTime>(
    'added_at',
    aliasedName,
    false,
    type: DriftSqlType.dateTime,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _titleMeta = const VerificationMeta('title');
  @override
  late final GeneratedColumn<String> title = GeneratedColumn<String>(
    'title',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _artistsJsonMeta = const VerificationMeta(
    'artistsJson',
  );
  @override
  late final GeneratedColumn<String> artistsJson = GeneratedColumn<String>(
    'artists_json',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _durationMsMeta = const VerificationMeta(
    'durationMs',
  );
  @override
  late final GeneratedColumn<int> durationMs = GeneratedColumn<int>(
    'duration_ms',
    aliasedName,
    true,
    type: DriftSqlType.int,
    requiredDuringInsert: false,
  );
  static const VerificationMeta _artworkUrlMeta = const VerificationMeta(
    'artworkUrl',
  );
  @override
  late final GeneratedColumn<String> artworkUrl = GeneratedColumn<String>(
    'artwork_url',
    aliasedName,
    true,
    type: DriftSqlType.string,
    requiredDuringInsert: false,
  );
  static const VerificationMeta _sourcesJsonMeta = const VerificationMeta(
    'sourcesJson',
  );
  @override
  late final GeneratedColumn<String> sourcesJson = GeneratedColumn<String>(
    'sources_json',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  static const VerificationMeta _bestSourceMeta = const VerificationMeta(
    'bestSource',
  );
  @override
  late final GeneratedColumn<String> bestSource = GeneratedColumn<String>(
    'best_source',
    aliasedName,
    false,
    type: DriftSqlType.string,
    requiredDuringInsert: true,
  );
  @override
  List<GeneratedColumn> get $columns => [
    playlistId,
    trackId,
    position,
    addedAt,
    title,
    artistsJson,
    durationMs,
    artworkUrl,
    sourcesJson,
    bestSource,
  ];
  @override
  String get aliasedName => _alias ?? actualTableName;
  @override
  String get actualTableName => $name;
  static const String $name = 'cached_playlist_items';
  @override
  VerificationContext validateIntegrity(
    Insertable<CachedPlaylistItem> instance, {
    bool isInserting = false,
  }) {
    final context = VerificationContext();
    final data = instance.toColumns(true);
    if (data.containsKey('playlist_id')) {
      context.handle(
        _playlistIdMeta,
        playlistId.isAcceptableOrUnknown(data['playlist_id']!, _playlistIdMeta),
      );
    } else if (isInserting) {
      context.missing(_playlistIdMeta);
    }
    if (data.containsKey('track_id')) {
      context.handle(
        _trackIdMeta,
        trackId.isAcceptableOrUnknown(data['track_id']!, _trackIdMeta),
      );
    } else if (isInserting) {
      context.missing(_trackIdMeta);
    }
    if (data.containsKey('position')) {
      context.handle(
        _positionMeta,
        position.isAcceptableOrUnknown(data['position']!, _positionMeta),
      );
    } else if (isInserting) {
      context.missing(_positionMeta);
    }
    if (data.containsKey('added_at')) {
      context.handle(
        _addedAtMeta,
        addedAt.isAcceptableOrUnknown(data['added_at']!, _addedAtMeta),
      );
    } else if (isInserting) {
      context.missing(_addedAtMeta);
    }
    if (data.containsKey('title')) {
      context.handle(
        _titleMeta,
        title.isAcceptableOrUnknown(data['title']!, _titleMeta),
      );
    } else if (isInserting) {
      context.missing(_titleMeta);
    }
    if (data.containsKey('artists_json')) {
      context.handle(
        _artistsJsonMeta,
        artistsJson.isAcceptableOrUnknown(
          data['artists_json']!,
          _artistsJsonMeta,
        ),
      );
    } else if (isInserting) {
      context.missing(_artistsJsonMeta);
    }
    if (data.containsKey('duration_ms')) {
      context.handle(
        _durationMsMeta,
        durationMs.isAcceptableOrUnknown(data['duration_ms']!, _durationMsMeta),
      );
    }
    if (data.containsKey('artwork_url')) {
      context.handle(
        _artworkUrlMeta,
        artworkUrl.isAcceptableOrUnknown(data['artwork_url']!, _artworkUrlMeta),
      );
    }
    if (data.containsKey('sources_json')) {
      context.handle(
        _sourcesJsonMeta,
        sourcesJson.isAcceptableOrUnknown(
          data['sources_json']!,
          _sourcesJsonMeta,
        ),
      );
    } else if (isInserting) {
      context.missing(_sourcesJsonMeta);
    }
    if (data.containsKey('best_source')) {
      context.handle(
        _bestSourceMeta,
        bestSource.isAcceptableOrUnknown(data['best_source']!, _bestSourceMeta),
      );
    } else if (isInserting) {
      context.missing(_bestSourceMeta);
    }
    return context;
  }

  @override
  Set<GeneratedColumn> get $primaryKey => {playlistId, trackId};
  @override
  CachedPlaylistItem map(Map<String, dynamic> data, {String? tablePrefix}) {
    final effectivePrefix = tablePrefix != null ? '$tablePrefix.' : '';
    return CachedPlaylistItem(
      playlistId: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}playlist_id'],
      )!,
      trackId: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}track_id'],
      )!,
      position: attachedDatabase.typeMapping.read(
        DriftSqlType.int,
        data['${effectivePrefix}position'],
      )!,
      addedAt: attachedDatabase.typeMapping.read(
        DriftSqlType.dateTime,
        data['${effectivePrefix}added_at'],
      )!,
      title: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}title'],
      )!,
      artistsJson: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}artists_json'],
      )!,
      durationMs: attachedDatabase.typeMapping.read(
        DriftSqlType.int,
        data['${effectivePrefix}duration_ms'],
      ),
      artworkUrl: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}artwork_url'],
      ),
      sourcesJson: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}sources_json'],
      )!,
      bestSource: attachedDatabase.typeMapping.read(
        DriftSqlType.string,
        data['${effectivePrefix}best_source'],
      )!,
    );
  }

  @override
  $CachedPlaylistItemsTable createAlias(String alias) {
    return $CachedPlaylistItemsTable(attachedDatabase, alias);
  }
}

class CachedPlaylistItem extends DataClass
    implements Insertable<CachedPlaylistItem> {
  final String playlistId;
  final String trackId;
  final int position;
  final DateTime addedAt;
  final String title;
  final String artistsJson;
  final int? durationMs;
  final String? artworkUrl;
  final String sourcesJson;
  final String bestSource;
  const CachedPlaylistItem({
    required this.playlistId,
    required this.trackId,
    required this.position,
    required this.addedAt,
    required this.title,
    required this.artistsJson,
    this.durationMs,
    this.artworkUrl,
    required this.sourcesJson,
    required this.bestSource,
  });
  @override
  Map<String, Expression> toColumns(bool nullToAbsent) {
    final map = <String, Expression>{};
    map['playlist_id'] = Variable<String>(playlistId);
    map['track_id'] = Variable<String>(trackId);
    map['position'] = Variable<int>(position);
    map['added_at'] = Variable<DateTime>(addedAt);
    map['title'] = Variable<String>(title);
    map['artists_json'] = Variable<String>(artistsJson);
    if (!nullToAbsent || durationMs != null) {
      map['duration_ms'] = Variable<int>(durationMs);
    }
    if (!nullToAbsent || artworkUrl != null) {
      map['artwork_url'] = Variable<String>(artworkUrl);
    }
    map['sources_json'] = Variable<String>(sourcesJson);
    map['best_source'] = Variable<String>(bestSource);
    return map;
  }

  CachedPlaylistItemsCompanion toCompanion(bool nullToAbsent) {
    return CachedPlaylistItemsCompanion(
      playlistId: Value(playlistId),
      trackId: Value(trackId),
      position: Value(position),
      addedAt: Value(addedAt),
      title: Value(title),
      artistsJson: Value(artistsJson),
      durationMs: durationMs == null && nullToAbsent
          ? const Value.absent()
          : Value(durationMs),
      artworkUrl: artworkUrl == null && nullToAbsent
          ? const Value.absent()
          : Value(artworkUrl),
      sourcesJson: Value(sourcesJson),
      bestSource: Value(bestSource),
    );
  }

  factory CachedPlaylistItem.fromJson(
    Map<String, dynamic> json, {
    ValueSerializer? serializer,
  }) {
    serializer ??= driftRuntimeOptions.defaultSerializer;
    return CachedPlaylistItem(
      playlistId: serializer.fromJson<String>(json['playlistId']),
      trackId: serializer.fromJson<String>(json['trackId']),
      position: serializer.fromJson<int>(json['position']),
      addedAt: serializer.fromJson<DateTime>(json['addedAt']),
      title: serializer.fromJson<String>(json['title']),
      artistsJson: serializer.fromJson<String>(json['artistsJson']),
      durationMs: serializer.fromJson<int?>(json['durationMs']),
      artworkUrl: serializer.fromJson<String?>(json['artworkUrl']),
      sourcesJson: serializer.fromJson<String>(json['sourcesJson']),
      bestSource: serializer.fromJson<String>(json['bestSource']),
    );
  }
  @override
  Map<String, dynamic> toJson({ValueSerializer? serializer}) {
    serializer ??= driftRuntimeOptions.defaultSerializer;
    return <String, dynamic>{
      'playlistId': serializer.toJson<String>(playlistId),
      'trackId': serializer.toJson<String>(trackId),
      'position': serializer.toJson<int>(position),
      'addedAt': serializer.toJson<DateTime>(addedAt),
      'title': serializer.toJson<String>(title),
      'artistsJson': serializer.toJson<String>(artistsJson),
      'durationMs': serializer.toJson<int?>(durationMs),
      'artworkUrl': serializer.toJson<String?>(artworkUrl),
      'sourcesJson': serializer.toJson<String>(sourcesJson),
      'bestSource': serializer.toJson<String>(bestSource),
    };
  }

  CachedPlaylistItem copyWith({
    String? playlistId,
    String? trackId,
    int? position,
    DateTime? addedAt,
    String? title,
    String? artistsJson,
    Value<int?> durationMs = const Value.absent(),
    Value<String?> artworkUrl = const Value.absent(),
    String? sourcesJson,
    String? bestSource,
  }) => CachedPlaylistItem(
    playlistId: playlistId ?? this.playlistId,
    trackId: trackId ?? this.trackId,
    position: position ?? this.position,
    addedAt: addedAt ?? this.addedAt,
    title: title ?? this.title,
    artistsJson: artistsJson ?? this.artistsJson,
    durationMs: durationMs.present ? durationMs.value : this.durationMs,
    artworkUrl: artworkUrl.present ? artworkUrl.value : this.artworkUrl,
    sourcesJson: sourcesJson ?? this.sourcesJson,
    bestSource: bestSource ?? this.bestSource,
  );
  CachedPlaylistItem copyWithCompanion(CachedPlaylistItemsCompanion data) {
    return CachedPlaylistItem(
      playlistId: data.playlistId.present
          ? data.playlistId.value
          : this.playlistId,
      trackId: data.trackId.present ? data.trackId.value : this.trackId,
      position: data.position.present ? data.position.value : this.position,
      addedAt: data.addedAt.present ? data.addedAt.value : this.addedAt,
      title: data.title.present ? data.title.value : this.title,
      artistsJson: data.artistsJson.present
          ? data.artistsJson.value
          : this.artistsJson,
      durationMs: data.durationMs.present
          ? data.durationMs.value
          : this.durationMs,
      artworkUrl: data.artworkUrl.present
          ? data.artworkUrl.value
          : this.artworkUrl,
      sourcesJson: data.sourcesJson.present
          ? data.sourcesJson.value
          : this.sourcesJson,
      bestSource: data.bestSource.present
          ? data.bestSource.value
          : this.bestSource,
    );
  }

  @override
  String toString() {
    return (StringBuffer('CachedPlaylistItem(')
          ..write('playlistId: $playlistId, ')
          ..write('trackId: $trackId, ')
          ..write('position: $position, ')
          ..write('addedAt: $addedAt, ')
          ..write('title: $title, ')
          ..write('artistsJson: $artistsJson, ')
          ..write('durationMs: $durationMs, ')
          ..write('artworkUrl: $artworkUrl, ')
          ..write('sourcesJson: $sourcesJson, ')
          ..write('bestSource: $bestSource')
          ..write(')'))
        .toString();
  }

  @override
  int get hashCode => Object.hash(
    playlistId,
    trackId,
    position,
    addedAt,
    title,
    artistsJson,
    durationMs,
    artworkUrl,
    sourcesJson,
    bestSource,
  );
  @override
  bool operator ==(Object other) =>
      identical(this, other) ||
      (other is CachedPlaylistItem &&
          other.playlistId == this.playlistId &&
          other.trackId == this.trackId &&
          other.position == this.position &&
          other.addedAt == this.addedAt &&
          other.title == this.title &&
          other.artistsJson == this.artistsJson &&
          other.durationMs == this.durationMs &&
          other.artworkUrl == this.artworkUrl &&
          other.sourcesJson == this.sourcesJson &&
          other.bestSource == this.bestSource);
}

class CachedPlaylistItemsCompanion extends UpdateCompanion<CachedPlaylistItem> {
  final Value<String> playlistId;
  final Value<String> trackId;
  final Value<int> position;
  final Value<DateTime> addedAt;
  final Value<String> title;
  final Value<String> artistsJson;
  final Value<int?> durationMs;
  final Value<String?> artworkUrl;
  final Value<String> sourcesJson;
  final Value<String> bestSource;
  final Value<int> rowid;
  const CachedPlaylistItemsCompanion({
    this.playlistId = const Value.absent(),
    this.trackId = const Value.absent(),
    this.position = const Value.absent(),
    this.addedAt = const Value.absent(),
    this.title = const Value.absent(),
    this.artistsJson = const Value.absent(),
    this.durationMs = const Value.absent(),
    this.artworkUrl = const Value.absent(),
    this.sourcesJson = const Value.absent(),
    this.bestSource = const Value.absent(),
    this.rowid = const Value.absent(),
  });
  CachedPlaylistItemsCompanion.insert({
    required String playlistId,
    required String trackId,
    required int position,
    required DateTime addedAt,
    required String title,
    required String artistsJson,
    this.durationMs = const Value.absent(),
    this.artworkUrl = const Value.absent(),
    required String sourcesJson,
    required String bestSource,
    this.rowid = const Value.absent(),
  }) : playlistId = Value(playlistId),
       trackId = Value(trackId),
       position = Value(position),
       addedAt = Value(addedAt),
       title = Value(title),
       artistsJson = Value(artistsJson),
       sourcesJson = Value(sourcesJson),
       bestSource = Value(bestSource);
  static Insertable<CachedPlaylistItem> custom({
    Expression<String>? playlistId,
    Expression<String>? trackId,
    Expression<int>? position,
    Expression<DateTime>? addedAt,
    Expression<String>? title,
    Expression<String>? artistsJson,
    Expression<int>? durationMs,
    Expression<String>? artworkUrl,
    Expression<String>? sourcesJson,
    Expression<String>? bestSource,
    Expression<int>? rowid,
  }) {
    return RawValuesInsertable({
      if (playlistId != null) 'playlist_id': playlistId,
      if (trackId != null) 'track_id': trackId,
      if (position != null) 'position': position,
      if (addedAt != null) 'added_at': addedAt,
      if (title != null) 'title': title,
      if (artistsJson != null) 'artists_json': artistsJson,
      if (durationMs != null) 'duration_ms': durationMs,
      if (artworkUrl != null) 'artwork_url': artworkUrl,
      if (sourcesJson != null) 'sources_json': sourcesJson,
      if (bestSource != null) 'best_source': bestSource,
      if (rowid != null) 'rowid': rowid,
    });
  }

  CachedPlaylistItemsCompanion copyWith({
    Value<String>? playlistId,
    Value<String>? trackId,
    Value<int>? position,
    Value<DateTime>? addedAt,
    Value<String>? title,
    Value<String>? artistsJson,
    Value<int?>? durationMs,
    Value<String?>? artworkUrl,
    Value<String>? sourcesJson,
    Value<String>? bestSource,
    Value<int>? rowid,
  }) {
    return CachedPlaylistItemsCompanion(
      playlistId: playlistId ?? this.playlistId,
      trackId: trackId ?? this.trackId,
      position: position ?? this.position,
      addedAt: addedAt ?? this.addedAt,
      title: title ?? this.title,
      artistsJson: artistsJson ?? this.artistsJson,
      durationMs: durationMs ?? this.durationMs,
      artworkUrl: artworkUrl ?? this.artworkUrl,
      sourcesJson: sourcesJson ?? this.sourcesJson,
      bestSource: bestSource ?? this.bestSource,
      rowid: rowid ?? this.rowid,
    );
  }

  @override
  Map<String, Expression> toColumns(bool nullToAbsent) {
    final map = <String, Expression>{};
    if (playlistId.present) {
      map['playlist_id'] = Variable<String>(playlistId.value);
    }
    if (trackId.present) {
      map['track_id'] = Variable<String>(trackId.value);
    }
    if (position.present) {
      map['position'] = Variable<int>(position.value);
    }
    if (addedAt.present) {
      map['added_at'] = Variable<DateTime>(addedAt.value);
    }
    if (title.present) {
      map['title'] = Variable<String>(title.value);
    }
    if (artistsJson.present) {
      map['artists_json'] = Variable<String>(artistsJson.value);
    }
    if (durationMs.present) {
      map['duration_ms'] = Variable<int>(durationMs.value);
    }
    if (artworkUrl.present) {
      map['artwork_url'] = Variable<String>(artworkUrl.value);
    }
    if (sourcesJson.present) {
      map['sources_json'] = Variable<String>(sourcesJson.value);
    }
    if (bestSource.present) {
      map['best_source'] = Variable<String>(bestSource.value);
    }
    if (rowid.present) {
      map['rowid'] = Variable<int>(rowid.value);
    }
    return map;
  }

  @override
  String toString() {
    return (StringBuffer('CachedPlaylistItemsCompanion(')
          ..write('playlistId: $playlistId, ')
          ..write('trackId: $trackId, ')
          ..write('position: $position, ')
          ..write('addedAt: $addedAt, ')
          ..write('title: $title, ')
          ..write('artistsJson: $artistsJson, ')
          ..write('durationMs: $durationMs, ')
          ..write('artworkUrl: $artworkUrl, ')
          ..write('sourcesJson: $sourcesJson, ')
          ..write('bestSource: $bestSource, ')
          ..write('rowid: $rowid')
          ..write(')'))
        .toString();
  }
}

abstract class _$SonoraDatabase extends GeneratedDatabase {
  _$SonoraDatabase(QueryExecutor e) : super(e);
  $SonoraDatabaseManager get managers => $SonoraDatabaseManager(this);
  late final $LikedTracksTable likedTracks = $LikedTracksTable(this);
  late final $CachedPlaylistsTable cachedPlaylists = $CachedPlaylistsTable(
    this,
  );
  late final $CachedPlaylistItemsTable cachedPlaylistItems =
      $CachedPlaylistItemsTable(this);
  @override
  Iterable<TableInfo<Table, Object?>> get allTables =>
      allSchemaEntities.whereType<TableInfo<Table, Object?>>();
  @override
  List<DatabaseSchemaEntity> get allSchemaEntities => [
    likedTracks,
    cachedPlaylists,
    cachedPlaylistItems,
  ];
}

typedef $$LikedTracksTableCreateCompanionBuilder =
    LikedTracksCompanion Function({
      required String trackId,
      required String title,
      required String artistsJson,
      Value<int?> durationMs,
      Value<String?> artworkUrl,
      required String sourcesJson,
      required String bestSource,
      required DateTime addedAt,
      Value<int> rowid,
    });
typedef $$LikedTracksTableUpdateCompanionBuilder =
    LikedTracksCompanion Function({
      Value<String> trackId,
      Value<String> title,
      Value<String> artistsJson,
      Value<int?> durationMs,
      Value<String?> artworkUrl,
      Value<String> sourcesJson,
      Value<String> bestSource,
      Value<DateTime> addedAt,
      Value<int> rowid,
    });

class $$LikedTracksTableFilterComposer
    extends Composer<_$SonoraDatabase, $LikedTracksTable> {
  $$LikedTracksTableFilterComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  ColumnFilters<String> get trackId => $composableBuilder(
    column: $table.trackId,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get title => $composableBuilder(
    column: $table.title,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get artistsJson => $composableBuilder(
    column: $table.artistsJson,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<int> get durationMs => $composableBuilder(
    column: $table.durationMs,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get artworkUrl => $composableBuilder(
    column: $table.artworkUrl,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get sourcesJson => $composableBuilder(
    column: $table.sourcesJson,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get bestSource => $composableBuilder(
    column: $table.bestSource,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<DateTime> get addedAt => $composableBuilder(
    column: $table.addedAt,
    builder: (column) => ColumnFilters(column),
  );
}

class $$LikedTracksTableOrderingComposer
    extends Composer<_$SonoraDatabase, $LikedTracksTable> {
  $$LikedTracksTableOrderingComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  ColumnOrderings<String> get trackId => $composableBuilder(
    column: $table.trackId,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get title => $composableBuilder(
    column: $table.title,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get artistsJson => $composableBuilder(
    column: $table.artistsJson,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<int> get durationMs => $composableBuilder(
    column: $table.durationMs,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get artworkUrl => $composableBuilder(
    column: $table.artworkUrl,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get sourcesJson => $composableBuilder(
    column: $table.sourcesJson,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get bestSource => $composableBuilder(
    column: $table.bestSource,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<DateTime> get addedAt => $composableBuilder(
    column: $table.addedAt,
    builder: (column) => ColumnOrderings(column),
  );
}

class $$LikedTracksTableAnnotationComposer
    extends Composer<_$SonoraDatabase, $LikedTracksTable> {
  $$LikedTracksTableAnnotationComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  GeneratedColumn<String> get trackId =>
      $composableBuilder(column: $table.trackId, builder: (column) => column);

  GeneratedColumn<String> get title =>
      $composableBuilder(column: $table.title, builder: (column) => column);

  GeneratedColumn<String> get artistsJson => $composableBuilder(
    column: $table.artistsJson,
    builder: (column) => column,
  );

  GeneratedColumn<int> get durationMs => $composableBuilder(
    column: $table.durationMs,
    builder: (column) => column,
  );

  GeneratedColumn<String> get artworkUrl => $composableBuilder(
    column: $table.artworkUrl,
    builder: (column) => column,
  );

  GeneratedColumn<String> get sourcesJson => $composableBuilder(
    column: $table.sourcesJson,
    builder: (column) => column,
  );

  GeneratedColumn<String> get bestSource => $composableBuilder(
    column: $table.bestSource,
    builder: (column) => column,
  );

  GeneratedColumn<DateTime> get addedAt =>
      $composableBuilder(column: $table.addedAt, builder: (column) => column);
}

class $$LikedTracksTableTableManager
    extends
        RootTableManager<
          _$SonoraDatabase,
          $LikedTracksTable,
          LikedTrack,
          $$LikedTracksTableFilterComposer,
          $$LikedTracksTableOrderingComposer,
          $$LikedTracksTableAnnotationComposer,
          $$LikedTracksTableCreateCompanionBuilder,
          $$LikedTracksTableUpdateCompanionBuilder,
          (
            LikedTrack,
            BaseReferences<_$SonoraDatabase, $LikedTracksTable, LikedTrack>,
          ),
          LikedTrack,
          PrefetchHooks Function()
        > {
  $$LikedTracksTableTableManager(_$SonoraDatabase db, $LikedTracksTable table)
    : super(
        TableManagerState(
          db: db,
          table: table,
          createFilteringComposer: () =>
              $$LikedTracksTableFilterComposer($db: db, $table: table),
          createOrderingComposer: () =>
              $$LikedTracksTableOrderingComposer($db: db, $table: table),
          createComputedFieldComposer: () =>
              $$LikedTracksTableAnnotationComposer($db: db, $table: table),
          updateCompanionCallback:
              ({
                Value<String> trackId = const Value.absent(),
                Value<String> title = const Value.absent(),
                Value<String> artistsJson = const Value.absent(),
                Value<int?> durationMs = const Value.absent(),
                Value<String?> artworkUrl = const Value.absent(),
                Value<String> sourcesJson = const Value.absent(),
                Value<String> bestSource = const Value.absent(),
                Value<DateTime> addedAt = const Value.absent(),
                Value<int> rowid = const Value.absent(),
              }) => LikedTracksCompanion(
                trackId: trackId,
                title: title,
                artistsJson: artistsJson,
                durationMs: durationMs,
                artworkUrl: artworkUrl,
                sourcesJson: sourcesJson,
                bestSource: bestSource,
                addedAt: addedAt,
                rowid: rowid,
              ),
          createCompanionCallback:
              ({
                required String trackId,
                required String title,
                required String artistsJson,
                Value<int?> durationMs = const Value.absent(),
                Value<String?> artworkUrl = const Value.absent(),
                required String sourcesJson,
                required String bestSource,
                required DateTime addedAt,
                Value<int> rowid = const Value.absent(),
              }) => LikedTracksCompanion.insert(
                trackId: trackId,
                title: title,
                artistsJson: artistsJson,
                durationMs: durationMs,
                artworkUrl: artworkUrl,
                sourcesJson: sourcesJson,
                bestSource: bestSource,
                addedAt: addedAt,
                rowid: rowid,
              ),
          withReferenceMapper: (p0) => p0
              .map((e) => (e.readTable(table), BaseReferences(db, table, e)))
              .toList(),
          prefetchHooksCallback: null,
        ),
      );
}

typedef $$LikedTracksTableProcessedTableManager =
    ProcessedTableManager<
      _$SonoraDatabase,
      $LikedTracksTable,
      LikedTrack,
      $$LikedTracksTableFilterComposer,
      $$LikedTracksTableOrderingComposer,
      $$LikedTracksTableAnnotationComposer,
      $$LikedTracksTableCreateCompanionBuilder,
      $$LikedTracksTableUpdateCompanionBuilder,
      (
        LikedTrack,
        BaseReferences<_$SonoraDatabase, $LikedTracksTable, LikedTrack>,
      ),
      LikedTrack,
      PrefetchHooks Function()
    >;
typedef $$CachedPlaylistsTableCreateCompanionBuilder =
    CachedPlaylistsCompanion Function({
      required String id,
      required String name,
      Value<String?> description,
      required int itemCount,
      required DateTime createdAt,
      required DateTime updatedAt,
      Value<int> rowid,
    });
typedef $$CachedPlaylistsTableUpdateCompanionBuilder =
    CachedPlaylistsCompanion Function({
      Value<String> id,
      Value<String> name,
      Value<String?> description,
      Value<int> itemCount,
      Value<DateTime> createdAt,
      Value<DateTime> updatedAt,
      Value<int> rowid,
    });

class $$CachedPlaylistsTableFilterComposer
    extends Composer<_$SonoraDatabase, $CachedPlaylistsTable> {
  $$CachedPlaylistsTableFilterComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  ColumnFilters<String> get id => $composableBuilder(
    column: $table.id,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get name => $composableBuilder(
    column: $table.name,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get description => $composableBuilder(
    column: $table.description,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<int> get itemCount => $composableBuilder(
    column: $table.itemCount,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<DateTime> get createdAt => $composableBuilder(
    column: $table.createdAt,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<DateTime> get updatedAt => $composableBuilder(
    column: $table.updatedAt,
    builder: (column) => ColumnFilters(column),
  );
}

class $$CachedPlaylistsTableOrderingComposer
    extends Composer<_$SonoraDatabase, $CachedPlaylistsTable> {
  $$CachedPlaylistsTableOrderingComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  ColumnOrderings<String> get id => $composableBuilder(
    column: $table.id,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get name => $composableBuilder(
    column: $table.name,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get description => $composableBuilder(
    column: $table.description,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<int> get itemCount => $composableBuilder(
    column: $table.itemCount,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<DateTime> get createdAt => $composableBuilder(
    column: $table.createdAt,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<DateTime> get updatedAt => $composableBuilder(
    column: $table.updatedAt,
    builder: (column) => ColumnOrderings(column),
  );
}

class $$CachedPlaylistsTableAnnotationComposer
    extends Composer<_$SonoraDatabase, $CachedPlaylistsTable> {
  $$CachedPlaylistsTableAnnotationComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  GeneratedColumn<String> get id =>
      $composableBuilder(column: $table.id, builder: (column) => column);

  GeneratedColumn<String> get name =>
      $composableBuilder(column: $table.name, builder: (column) => column);

  GeneratedColumn<String> get description => $composableBuilder(
    column: $table.description,
    builder: (column) => column,
  );

  GeneratedColumn<int> get itemCount =>
      $composableBuilder(column: $table.itemCount, builder: (column) => column);

  GeneratedColumn<DateTime> get createdAt =>
      $composableBuilder(column: $table.createdAt, builder: (column) => column);

  GeneratedColumn<DateTime> get updatedAt =>
      $composableBuilder(column: $table.updatedAt, builder: (column) => column);
}

class $$CachedPlaylistsTableTableManager
    extends
        RootTableManager<
          _$SonoraDatabase,
          $CachedPlaylistsTable,
          CachedPlaylist,
          $$CachedPlaylistsTableFilterComposer,
          $$CachedPlaylistsTableOrderingComposer,
          $$CachedPlaylistsTableAnnotationComposer,
          $$CachedPlaylistsTableCreateCompanionBuilder,
          $$CachedPlaylistsTableUpdateCompanionBuilder,
          (
            CachedPlaylist,
            BaseReferences<
              _$SonoraDatabase,
              $CachedPlaylistsTable,
              CachedPlaylist
            >,
          ),
          CachedPlaylist,
          PrefetchHooks Function()
        > {
  $$CachedPlaylistsTableTableManager(
    _$SonoraDatabase db,
    $CachedPlaylistsTable table,
  ) : super(
        TableManagerState(
          db: db,
          table: table,
          createFilteringComposer: () =>
              $$CachedPlaylistsTableFilterComposer($db: db, $table: table),
          createOrderingComposer: () =>
              $$CachedPlaylistsTableOrderingComposer($db: db, $table: table),
          createComputedFieldComposer: () =>
              $$CachedPlaylistsTableAnnotationComposer($db: db, $table: table),
          updateCompanionCallback:
              ({
                Value<String> id = const Value.absent(),
                Value<String> name = const Value.absent(),
                Value<String?> description = const Value.absent(),
                Value<int> itemCount = const Value.absent(),
                Value<DateTime> createdAt = const Value.absent(),
                Value<DateTime> updatedAt = const Value.absent(),
                Value<int> rowid = const Value.absent(),
              }) => CachedPlaylistsCompanion(
                id: id,
                name: name,
                description: description,
                itemCount: itemCount,
                createdAt: createdAt,
                updatedAt: updatedAt,
                rowid: rowid,
              ),
          createCompanionCallback:
              ({
                required String id,
                required String name,
                Value<String?> description = const Value.absent(),
                required int itemCount,
                required DateTime createdAt,
                required DateTime updatedAt,
                Value<int> rowid = const Value.absent(),
              }) => CachedPlaylistsCompanion.insert(
                id: id,
                name: name,
                description: description,
                itemCount: itemCount,
                createdAt: createdAt,
                updatedAt: updatedAt,
                rowid: rowid,
              ),
          withReferenceMapper: (p0) => p0
              .map((e) => (e.readTable(table), BaseReferences(db, table, e)))
              .toList(),
          prefetchHooksCallback: null,
        ),
      );
}

typedef $$CachedPlaylistsTableProcessedTableManager =
    ProcessedTableManager<
      _$SonoraDatabase,
      $CachedPlaylistsTable,
      CachedPlaylist,
      $$CachedPlaylistsTableFilterComposer,
      $$CachedPlaylistsTableOrderingComposer,
      $$CachedPlaylistsTableAnnotationComposer,
      $$CachedPlaylistsTableCreateCompanionBuilder,
      $$CachedPlaylistsTableUpdateCompanionBuilder,
      (
        CachedPlaylist,
        BaseReferences<_$SonoraDatabase, $CachedPlaylistsTable, CachedPlaylist>,
      ),
      CachedPlaylist,
      PrefetchHooks Function()
    >;
typedef $$CachedPlaylistItemsTableCreateCompanionBuilder =
    CachedPlaylistItemsCompanion Function({
      required String playlistId,
      required String trackId,
      required int position,
      required DateTime addedAt,
      required String title,
      required String artistsJson,
      Value<int?> durationMs,
      Value<String?> artworkUrl,
      required String sourcesJson,
      required String bestSource,
      Value<int> rowid,
    });
typedef $$CachedPlaylistItemsTableUpdateCompanionBuilder =
    CachedPlaylistItemsCompanion Function({
      Value<String> playlistId,
      Value<String> trackId,
      Value<int> position,
      Value<DateTime> addedAt,
      Value<String> title,
      Value<String> artistsJson,
      Value<int?> durationMs,
      Value<String?> artworkUrl,
      Value<String> sourcesJson,
      Value<String> bestSource,
      Value<int> rowid,
    });

class $$CachedPlaylistItemsTableFilterComposer
    extends Composer<_$SonoraDatabase, $CachedPlaylistItemsTable> {
  $$CachedPlaylistItemsTableFilterComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  ColumnFilters<String> get playlistId => $composableBuilder(
    column: $table.playlistId,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get trackId => $composableBuilder(
    column: $table.trackId,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<int> get position => $composableBuilder(
    column: $table.position,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<DateTime> get addedAt => $composableBuilder(
    column: $table.addedAt,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get title => $composableBuilder(
    column: $table.title,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get artistsJson => $composableBuilder(
    column: $table.artistsJson,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<int> get durationMs => $composableBuilder(
    column: $table.durationMs,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get artworkUrl => $composableBuilder(
    column: $table.artworkUrl,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get sourcesJson => $composableBuilder(
    column: $table.sourcesJson,
    builder: (column) => ColumnFilters(column),
  );

  ColumnFilters<String> get bestSource => $composableBuilder(
    column: $table.bestSource,
    builder: (column) => ColumnFilters(column),
  );
}

class $$CachedPlaylistItemsTableOrderingComposer
    extends Composer<_$SonoraDatabase, $CachedPlaylistItemsTable> {
  $$CachedPlaylistItemsTableOrderingComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  ColumnOrderings<String> get playlistId => $composableBuilder(
    column: $table.playlistId,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get trackId => $composableBuilder(
    column: $table.trackId,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<int> get position => $composableBuilder(
    column: $table.position,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<DateTime> get addedAt => $composableBuilder(
    column: $table.addedAt,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get title => $composableBuilder(
    column: $table.title,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get artistsJson => $composableBuilder(
    column: $table.artistsJson,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<int> get durationMs => $composableBuilder(
    column: $table.durationMs,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get artworkUrl => $composableBuilder(
    column: $table.artworkUrl,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get sourcesJson => $composableBuilder(
    column: $table.sourcesJson,
    builder: (column) => ColumnOrderings(column),
  );

  ColumnOrderings<String> get bestSource => $composableBuilder(
    column: $table.bestSource,
    builder: (column) => ColumnOrderings(column),
  );
}

class $$CachedPlaylistItemsTableAnnotationComposer
    extends Composer<_$SonoraDatabase, $CachedPlaylistItemsTable> {
  $$CachedPlaylistItemsTableAnnotationComposer({
    required super.$db,
    required super.$table,
    super.joinBuilder,
    super.$addJoinBuilderToRootComposer,
    super.$removeJoinBuilderFromRootComposer,
  });
  GeneratedColumn<String> get playlistId => $composableBuilder(
    column: $table.playlistId,
    builder: (column) => column,
  );

  GeneratedColumn<String> get trackId =>
      $composableBuilder(column: $table.trackId, builder: (column) => column);

  GeneratedColumn<int> get position =>
      $composableBuilder(column: $table.position, builder: (column) => column);

  GeneratedColumn<DateTime> get addedAt =>
      $composableBuilder(column: $table.addedAt, builder: (column) => column);

  GeneratedColumn<String> get title =>
      $composableBuilder(column: $table.title, builder: (column) => column);

  GeneratedColumn<String> get artistsJson => $composableBuilder(
    column: $table.artistsJson,
    builder: (column) => column,
  );

  GeneratedColumn<int> get durationMs => $composableBuilder(
    column: $table.durationMs,
    builder: (column) => column,
  );

  GeneratedColumn<String> get artworkUrl => $composableBuilder(
    column: $table.artworkUrl,
    builder: (column) => column,
  );

  GeneratedColumn<String> get sourcesJson => $composableBuilder(
    column: $table.sourcesJson,
    builder: (column) => column,
  );

  GeneratedColumn<String> get bestSource => $composableBuilder(
    column: $table.bestSource,
    builder: (column) => column,
  );
}

class $$CachedPlaylistItemsTableTableManager
    extends
        RootTableManager<
          _$SonoraDatabase,
          $CachedPlaylistItemsTable,
          CachedPlaylistItem,
          $$CachedPlaylistItemsTableFilterComposer,
          $$CachedPlaylistItemsTableOrderingComposer,
          $$CachedPlaylistItemsTableAnnotationComposer,
          $$CachedPlaylistItemsTableCreateCompanionBuilder,
          $$CachedPlaylistItemsTableUpdateCompanionBuilder,
          (
            CachedPlaylistItem,
            BaseReferences<
              _$SonoraDatabase,
              $CachedPlaylistItemsTable,
              CachedPlaylistItem
            >,
          ),
          CachedPlaylistItem,
          PrefetchHooks Function()
        > {
  $$CachedPlaylistItemsTableTableManager(
    _$SonoraDatabase db,
    $CachedPlaylistItemsTable table,
  ) : super(
        TableManagerState(
          db: db,
          table: table,
          createFilteringComposer: () =>
              $$CachedPlaylistItemsTableFilterComposer($db: db, $table: table),
          createOrderingComposer: () =>
              $$CachedPlaylistItemsTableOrderingComposer(
                $db: db,
                $table: table,
              ),
          createComputedFieldComposer: () =>
              $$CachedPlaylistItemsTableAnnotationComposer(
                $db: db,
                $table: table,
              ),
          updateCompanionCallback:
              ({
                Value<String> playlistId = const Value.absent(),
                Value<String> trackId = const Value.absent(),
                Value<int> position = const Value.absent(),
                Value<DateTime> addedAt = const Value.absent(),
                Value<String> title = const Value.absent(),
                Value<String> artistsJson = const Value.absent(),
                Value<int?> durationMs = const Value.absent(),
                Value<String?> artworkUrl = const Value.absent(),
                Value<String> sourcesJson = const Value.absent(),
                Value<String> bestSource = const Value.absent(),
                Value<int> rowid = const Value.absent(),
              }) => CachedPlaylistItemsCompanion(
                playlistId: playlistId,
                trackId: trackId,
                position: position,
                addedAt: addedAt,
                title: title,
                artistsJson: artistsJson,
                durationMs: durationMs,
                artworkUrl: artworkUrl,
                sourcesJson: sourcesJson,
                bestSource: bestSource,
                rowid: rowid,
              ),
          createCompanionCallback:
              ({
                required String playlistId,
                required String trackId,
                required int position,
                required DateTime addedAt,
                required String title,
                required String artistsJson,
                Value<int?> durationMs = const Value.absent(),
                Value<String?> artworkUrl = const Value.absent(),
                required String sourcesJson,
                required String bestSource,
                Value<int> rowid = const Value.absent(),
              }) => CachedPlaylistItemsCompanion.insert(
                playlistId: playlistId,
                trackId: trackId,
                position: position,
                addedAt: addedAt,
                title: title,
                artistsJson: artistsJson,
                durationMs: durationMs,
                artworkUrl: artworkUrl,
                sourcesJson: sourcesJson,
                bestSource: bestSource,
                rowid: rowid,
              ),
          withReferenceMapper: (p0) => p0
              .map((e) => (e.readTable(table), BaseReferences(db, table, e)))
              .toList(),
          prefetchHooksCallback: null,
        ),
      );
}

typedef $$CachedPlaylistItemsTableProcessedTableManager =
    ProcessedTableManager<
      _$SonoraDatabase,
      $CachedPlaylistItemsTable,
      CachedPlaylistItem,
      $$CachedPlaylistItemsTableFilterComposer,
      $$CachedPlaylistItemsTableOrderingComposer,
      $$CachedPlaylistItemsTableAnnotationComposer,
      $$CachedPlaylistItemsTableCreateCompanionBuilder,
      $$CachedPlaylistItemsTableUpdateCompanionBuilder,
      (
        CachedPlaylistItem,
        BaseReferences<
          _$SonoraDatabase,
          $CachedPlaylistItemsTable,
          CachedPlaylistItem
        >,
      ),
      CachedPlaylistItem,
      PrefetchHooks Function()
    >;

class $SonoraDatabaseManager {
  final _$SonoraDatabase _db;
  $SonoraDatabaseManager(this._db);
  $$LikedTracksTableTableManager get likedTracks =>
      $$LikedTracksTableTableManager(_db, _db.likedTracks);
  $$CachedPlaylistsTableTableManager get cachedPlaylists =>
      $$CachedPlaylistsTableTableManager(_db, _db.cachedPlaylists);
  $$CachedPlaylistItemsTableTableManager get cachedPlaylistItems =>
      $$CachedPlaylistItemsTableTableManager(_db, _db.cachedPlaylistItems);
}
