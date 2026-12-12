# ⚠️Japanese only⚠️
```
日本語話者向けを前提に作成されてるので、
英語及び他の言語へのローカライズには対応してません。

今後のアップデートで対応する可能性はあります。
(未定ですが。)
```

# ❓️リリース未定・リリースしてない
```
まだIdentity Modはリリースしてません。
理由はバニラプレイヤーに不利益が生じる可能性が残っているからです。

例えば、「ウェルカムメッセージがバニラ部屋でも送信される」、
「生存しているのに他プレイヤーの役職が見える」、
「特殊なゲームモードが他の部屋で実行されてしまう」
などの不具合が考えられます。

Modは設計を誤ればチートツールになってしまいます。
ですので不完全な今の状態ではリリースできないわけです。
```

# ⚠️Warning / 警告⚠️
```
現在はMod部屋を公開ルームでも使えるようにしてますが、
Innerslothが推奨していない行為のため、
今後のアプデで禁止される可能性があります。

この機能によるアカウントBAN等は自己責任です。
また、使用禁止になった際は自主的に使用を控えてください。

クライアント限定の機能は使用しても問題ありません。
```

# 📢Announce / お知らせ
バグ報告は「ここのGithubにある**Issues**」にお願いします。<br>
間違っても公式には報告しないでください。

---

![Modのアイコン（仮）](ModIcon_tentative.jpg)

# 🌏️Identity Mod
### バニラの機能を拡張する
- Mod導入者限定でUIを拡張する
- 死亡時に全員のロールとタスク進行度を表示
- かくれんぼモードで逃げ側のときに全員の頭上にタスク進行度を表示
- 予定: かくれんぼモードで全員のタスク進行度をランキングする

### Mod部屋を立てて全員に機能を共有
- 全員にリザルト機能が有効になる。
- 予定: [ランク戦](docs/RankSystem.md)クラシックモード[(ポイントの詳細)](docs/RankPoint.md)
- 更に追加のクラシックゲームモード(1+)
- 予定: 追加のかくれんぼゲームモード(0+)
- 廃村コマンドとショートカットキー
- 会議の強制終了コマンド

### アンチチート対策
- ホスト側のメッセージ送信にレート制限を設定
- プレイヤー名の表示変更はMod側に限定

### 公開ルームで使用可能
- バニラ参加者が入室したときに自動メッセージで返信します
- 混乱を防ぐために最初に参加する意思を確認します
- 予定: 特殊なゲームモードを遊ぶときは20秒間待ちます
- ロビーを開始してからの経過時間で制限が適用されます

| 経過時間(分) | 制限の内容 |
| :---: | :---: |
| 7 | 新規入室を受け付けなくする |
| 8 | 参加に同意していないプレイヤーをキック |
| 9 | 自動的にスタート処理を実行 |

# 導入方法
<details>
<summary>🖥️PC版（Steam/Epic）</summary>
既にMod環境がある方は3から読んでください。

1. BepinExをAmongUsフォルダ内に配置してください<br>
2. AmongUs.exeを起動してMod環境を構築してください<br>
3. BepinExのpluginフォルダにModを配置してください<br>
4. AmongUs.exeを起動すると導入完了です<br>
</details>
<details>
<summary>📱スマホ版（Androidのみ）</summary>
導入方法が確定したら編集します。

1. Starlightをインストールしてください👉️https://play.google.com/store/apps/details?id=dev.allofus.starlight<br>
2. StarlightとGoogleアカウントを紐付けてください<br>
3. 導入方法なし
</details>

# Disclaimer / 免責事項
```
[JP] このMODはAmong UsまたはInnersloth LLCとは一切関係がなく、
その内容はInnersloth LLCによって承認または後援されているものではありません。
ここに記載されている素材の一部はInnersloth LLCの所有物です。© Innersloth LLC.

[EN] This mod is not affiliated with Among Us or Innersloth LLC,
and the content contained therein is not endorsed or otherwise sponsored by Innersloth LLC.
Portions of the materials contained herein are property of Innersloth LLC. © Innersloth LLC.
```