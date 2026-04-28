# BUNNY GARDEN 2 - Cheat Mod

BUNNY GARDEN 2 用の非公式 BepInEx チートプラグインです。

## 機能

| キー | 機能 |
|------|------|
| Ctrl+F1 | 所持金MAX (9,999,999,999) |
| Ctrl+F2 | 全キャラ好感度MAX |
| Ctrl+F3 | バー無料 / VIP無料 |
| Ctrl+F4 | ギャンブル回数リセット |
| Ctrl+F5 | ギャラリー解放 |
| Ctrl+F6 | 酔い覚まし |
| Ctrl+F7 | Steam実績全解除 |
| Ctrl+F8 | Steam実績全クリア |
| Ctrl+F9 | フルアンロック (上記全部) |
| Ctrl+F10 | ヘルプ表示切替 |
| Ctrl+F11 | 好感度トラッカー表示切替 |
| Ctrl+F12 | アイテム色分け表示切替 |

### 常時有効

- お金を使うと逆に増える (SpendMoney → AddMoney)
- バーが閉まらない / ギャンブル無制限
- ドリンク・フード選択画面で好み色分け表示 (緑=好き / 黄=流行 / 赤=嫌い)
- 会話選択肢に正解マーク表示 (★=好感度UP / ▼=好感度DOWN)

### 好感度トラッカー

画面右上にリアルタイムで6キャラの好感度バーを表示。好感度上昇時にはポップアップで変動量と効果を表示します。

## 技術スタック

- C# / .NET Standard 2.1
- [BepInEx 5](https://github.com/BepInEx/BepInEx) (Unity Mono)
- [HarmonyX](https://github.com/BepInEx/HarmonyX) によるランタイムパッチ
- Unity IMGUI によるオーバーレイ UI
- Unity Input System 対応

## ビルド

```bash
dotnet build ModTools/CheatMod/CheatMod.csproj -c Release
```

出力先: `ModTools/CheatMod/bin/Release/netstandard2.1/BunnyGarden2Cheat.dll`

## インストール

1. [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) をゲームディレクトリに導入
2. ビルドした `BunnyGarden2Cheat.dll` を `BepInEx/plugins/` に配置
3. ゲームを起動し、Ctrl+F10 でヘルプを確認

## ダウンロード

[Releases](../../releases) からビルド済み DLL をダウンロードできます。

## 免責事項

本プロジェクトは非公式のファンメイドMODであり、ゲーム開発元とは一切関係ありません。自己責任でご利用ください。
