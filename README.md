# UltraToolTipManager ツールチップの形状を設定する。

UltraToolTipManager のツールチップの形状 (表示スタイル) を、実行時に切り替えるサンプルです。
ツールチップは、既定ではバルーンの形で表示されます。形状は、`UltraToolTipManager` の `DisplayStyle` プロパティに `ToolTipDisplayStyle` 列挙体の値を指定して変更できます。
このサンプルでは、ラジオボタンの選択に応じて `DisplayStyle` を切り替えます。

詳しい解説は、KB 記事「[UltraToolTipManager ツールチップの形状を設定する。](https://kb.jp.infragistics.com/?p=6388)」を参照してください。

## ポイント

- [Form1.cs](KB6388-SampleApp1/Form1.cs): ラジオボタンの `Text` に応じて、`ultraToolTipManager1.DisplayStyle` に `BalloonTip`、`Office2007`、`Office2013`、`Standard`、`WindowsVista` のいずれかを設定しています。

## 実行方法

Visual Studio でソリューション `KB6388-SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics Windows Forms v20.2 (Infragistics4.Win.v20.2 など) を参照しています。参照先の DLL は含まれていないため、Infragistics Ultimate UI for Windows Forms をインストールしたうえで、参照を解決してください。
作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
