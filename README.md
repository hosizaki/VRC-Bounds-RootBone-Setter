# VRC Bounds & RootBone Setter

VRChat 向けアバターやオブジェクトの `SkinnedMeshRenderer` に対して、`localBounds` と `rootBone` をまとめて設定できる Unity Editor 拡張ツールです。

> **制作メモ:** 本ツールは AI との対話を通じて設計・コード生成・調整を行いながら作成しています。

## できること

* **Local Bounds の一括設定**
  * 選択したオブジェクト配下の `SkinnedMeshRenderer` にまとめて `localBounds` を適用できます。
  * `Center` は初期値が `(0, 0, 0)` ですが、任意の数値へ自由に編集でき、ワンクリックで `(0, 0, 0)` に戻すこともできます。
  * `Size` は数値入力に加えてプリセットボタンからも素早く設定できます。
* **RootBone の柔軟な扱い**
  * 初期状態では既存の `rootBone` をそのまま維持します（自動検知による書き換えは行いません）。
  * 変更したい場合のみ有効化し、当てはめたい Bone（`Transform`）をドラッグ＆ドロップして反映できます。
* **複数選択・Undo 対応**
  * 複数のオブジェクトや階層をまとめて選択した状態でも一括適用でき、`Ctrl+Z`（Undo）で元に戻せます。

## インストール方法（ALCOM / VPM）

1. ALCOM を開き、**Package Management** から以下のリポジトリ URL を追加します。
   `https://hosizaki.github.io/VRC-Bounds-RootBone-Setter/vpm.json`
2. 対象プロジェクトの **Manage** 画面から **VRC Bounds & RootBone Setter** を追加し、**Apply** を押します。
3. Unity を開き、上部メニューの **`Hosizaki_Tools > Avatar Bounds & RootBone Setter`** からウィンドウを開きます。

## 使い方

1. Hierarchy または Project で対象となる `SkinnedMeshRenderer` を含むオブジェクトを選択します。
2. **`Hosizaki_Tools > Avatar Bounds & RootBone Setter`** からウィンドウを開き、`Bounds`（Center / Size）や `RootBone` の設定を調整します。
3. **Apply to Selected** を押して反映します。

## 更新履歴

* **v0.2.0**
  * Local Bounds の `Center` を初期値 `(0, 0, 0)` から自由に数値編集できるよう変更（`Reset (0)` ボタン追加）
  * `RootBone` の自動検知を廃止し、初期状態では既存の `rootBone` を維持しつつ指定した `Transform` をドラッグ＆ドロップで反映できるよう変更
  * Unity のメニュー配置を `Hosizaki_Tools > Avatar Bounds & RootBone Setter` に変更
* **v0.1.0** — 初版公開
