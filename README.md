# Windows祝日対応アラームアプリ

Windows向けの高機能アラームアプリケーション。日本の祝日に対応し、複数アラーム設定、週間繰り返し設定、祝日除外機能を備えています。

## 特徴

### 🚀 主要機能
- ✅ **複数アラーム管理** - 複数のアラームを同時に設定・管理
- ✅ **祝日対応** - 日本の祝日を自動取得し、祝日にはアラームをスキップ
- ✅ **振替休日計算** - 祝日が土日の場合の振替休日を自動計算
- ✅ **柔軟な繰り返し設定** - 毎日、平日のみ、週末のみ、カスタム曜日指定
- ✅ **カスタム音声** - システム音源およびカスタム音声ファイルに対応
- ✅ **スヌーズ機能** - 設定可能なスヌーズ間隔

### 🎯 スリープ解除オプション
- **PCが起動中のみ動作**（推奨・デフォルト）
- **スリープから自動起動して動作**
- **手動起動時のみ動作**

## アーキテクチャ

### 3つのコンポーネント構成

1. **WindowsAlarmApp** - メインWPFアプリケーション
   - 非常駐の設定・管理用UI
   - アラーム設定、祝日管理機能

2. **WindowsAlarmTray** - 軽量常駐サービス（計画中）
   - システムトレイ常駐（メモリ使用量5-10MB以下）
   - アラーム監視、祝日判定

3. **WindowsAlarmExecutor** - 軽量実行プログラム（計画中）
   - Windows Task Schedulerから起動
   - 祝日チェック、アラーム実行

### 技術スタック
- **.NET 9.0** (Windows 10.0.19041.0+)
- **WPF** - UI Framework
- **Prism.Unity** - MVVM + DI + Navigation
- **MahApps.Metro** - Modern UI
- **Entity Framework Core** - Data Access
- **SQLite** - Database
- **ReactiveProperty** - Reactive Programming

## 要件

- Windows 10 (19041) 以上
- .NET 9.0 Runtime

## ビルド方法

```bash
# ソリューション全体をビルド
dotnet build

# 個別プロジェクトをビルド
dotnet build WindowsAlarmApp\WindowsAlarmApp.csproj
dotnet build WindowsAlarmTray\WindowsAlarmTray.csproj
dotnet build WindowsAlarmExecutor\WindowsAlarmExecutor.csproj
```

## 実行方法

```bash
# メインアプリケーションを実行
dotnet run --project WindowsAlarmApp

# トレイアプリケーションを実行
dotnet run --project WindowsAlarmTray

# Executor（アラームID指定）
dotnet run --project WindowsAlarmExecutor -- <alarmId>
```

## 開発状況

### Phase 1: 基盤構築 🚧
- [x] Core層ドメインモデル
- [ ] Infrastructure層（EF Core）
- [ ] 基本的なメインアプリUI

### Phase 2: MVP機能 📋
- [ ] 祝日データ取得・管理
- [ ] アラーム実行機能
- [ ] Windows通知・音声再生

### Phase 3: 拡張機能 🔮
- [ ] システムトレイ常駐
- [ ] タスクスケジューラー連携
- [ ] 高度な設定機能

## ライセンス

このプロジェクトはMITライセンスの下で公開されています。詳細は[LICENSE](LICENSE)ファイルを参照してください。

## 貢献

Issue報告、機能提案、プルリクエストを歓迎します。

## 作者

開発者: [あなたの名前]  
作成日: 2025年1月12日