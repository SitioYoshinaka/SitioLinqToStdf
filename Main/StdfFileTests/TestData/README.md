# TestData

このフォルダには、実際のSTDFファイルを使ったユニットテスト用のテストデータを配置します。

配置するファイルはライセンス上の理由からリポジトリには含めていません（`.gitignore` で `*.stdf` を除外しています）。
実ファイルを使うテストを実行する前に、以下の手順に従って**手作業で**ダウンロード・配置してください。

## pystdf （GPL-2.0）

- 配置先: `TestData/pystdf/`
- ダウンロード元: https://github.com/cmars/pystdf/tree/main/data
- ファイル: `demofile.stdf`, `lot2.stdf`, `lot3.stdf`
- ライセンス: GPL-2.0
- 備考: GPL-2.0のライセンス条件があるため、リポジトリには含めずローカルでの動作確認のみに使用すること。

## Semi-ATE/STDF （MIT）

- 配置先: `TestData/semi-ate/`
- ダウンロード元: https://github.com/Semi-ATE/STDF/tree/main/tests
- ファイル: `test.stdf`
- ライセンス: MIT
