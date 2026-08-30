# Sonora

Ad-free, multi-source music app. Backend is ASP.NET Core 8; mobile is Flutter in `mobile/`.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or a later SDK that can target `net8.0`)
- [Docker](https://docs.docker.com/get-docker/) with Compose
- [Flutter 3.x](https://docs.flutter.dev/get-started/install) for the mobile app

## Run locally

From the repository root, start PostgreSQL 16 (pgvector) and Redis:

```bash
docker compose up -d
```

Postgres is on `localhost:5432` (`sonora` / `sonora` / database `sonora`). Redis is on `localhost:6379`.

Then run the API:

```bash
dotnet run --project backend/src/Sonora.Api/Sonora.Api.csproj
```

The API listens on `http://localhost:5000` by default.

## Android release APK (signed)

From `mobile/`, create an upload keystore once (gitignored; do not commit `*.jks` or `android/key.properties`):

```bash
keytool -genkeypair -v -keystore android/upload-keystore.jks -keyalg RSA -keysize 2048 -validity 10000 -alias upload -storepass CHANGE_ME -keypass CHANGE_ME -dname "CN=Sonora, OU=Sonora, O=Sonora, L=Unknown, ST=Unknown, C=US"
```

Write `mobile/android/key.properties`:

```
storePassword=CHANGE_ME
keyPassword=CHANGE_ME
keyAlias=upload
storeFile=../upload-keystore.jks
```

Then:

```bash
cd mobile
flutter pub get
flutter build apk --release
```

If Kotlin compile fails with “this and base files have different roots” (project on `D:` and pub cache on `C:`), `mobile/android/gradle.properties` already sets `kotlin.incremental=false`. Run `flutter clean` then rebuild.

The signed APK is:

`mobile/build/app/outputs/flutter-apk/app-release.apk`

If Gradle reports it cannot find target `android-37`, your SDK likely installed the folder as `platforms/android-37.0`. Create a junction (Windows) or symlink so Gradle can resolve the API:

```bash
# Windows (PowerShell, as the SDK owner)
New-Item -ItemType Junction -Path "$env:LOCALAPPDATA\Android\Sdk\platforms\android-37" -Target "$env:LOCALAPPDATA\Android\Sdk\platforms\android-37.0"
```

To install on a device:

```bash
adb install -r build/app/outputs/flutter-apk/app-release.apk
```

If `android/key.properties` is missing, the Gradle release build falls back to the debug keystore (not for Play upload).

## iOS TestFlight (macOS only)

Xcode, CocoaPods, and an Apple Developer account with an App Store Connect app (`com.sonora.app`) are required. These commands do not run on Windows.

```bash
cd mobile
flutter pub get
cd ios
pod install
cd ..
flutter build ipa --release --export-method app-store
```

The archive is:

`mobile/build/ios/ipa/sonora.ipa`

Upload:

```bash
xcrun altool --upload-app --type ios --file build/ios/ipa/sonora.ipa --apiKey YOUR_APP_STORE_CONNECT_API_KEY_ID --apiIssuer YOUR_ISSUER_ID
```

Or open `mobile/build/ios/archive/Runner.xcarchive` in Xcode Organizer and Distribute App → App Store Connect → Upload.

## Solution layout

See `backend/Sonora.sln`. Domain has no project references; Application and Sources sit on Domain via Application; the API references Application, Infrastructure, and Sources.
