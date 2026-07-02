nanana Action


## ゲーム概要
このゲームは個人で制作した3Dアクションゲームです。

## 開発環境
- Unity　6
- C#

## ゲームの流れ
・W,A,S,Dキーで移動。

・spaceキーでジャンプ。

・Enterキーを一度押してパンチ、連続で押してキックができます。

・金髪の少女に近づきFキーを押すと会話ができる。

・宇宙船を降り出発地点にいるスライムと会話し目的地を目指す。

・ステージを進み最深部へ進むと会話でき、指示に従いリフトに乗るとボスステージに移動。

・転送地点にスライムがいるので会話し、ステージの攻略方法を聞く。

・スイッチを全て青色に変えたらボスは倒れゲームクリア


これが大まかなゲームの流れとなっております。


## フォルダー
・Animation
　モーションやAnimatorContllerなどが収納してあります。

・Model
　Playerのモデル、NPCのモデルやEnemyのモデルといったキャラクターのモデルが収納されています。

・Resource
　会話文が書かれたCSVファイルが収納されています。

・Scenes
　タイトル、ステージ、ボスステージなどのSceneが収納されています。
　　タイトル　->  TitleScene
　　ステージ　->  Stage1Scene
　　ボスステージ  ->  BossScene
　　プロトタイプステージ　->  MainScene

・Script
　プレイヤーの処理、エネミーの処理、CSV会話の処理など様々なコードが収納されています。
　　プレイヤーの処理　->  Playerフォルダ
　　エネミーの処理　->  Enemyフォルダ
　　ステージギミックなどの処理　->  Stage
　　UIや会話周りの処理　->  UI

・Sprite
　タイトル画面の背景やHPゲージとして表示される画像などが収納されています。

・Stage
　主にTerrainの情報や木などの飾り、スカイドームやPhysicsMatelialなどが収納されています。
　　
　　木などの飾り　->  Decorationフォルダ
　　床の摩擦　-> PhysicsMatelialフォルダ
　　スカイドーム　-> SkyDomeフォルダ
　　Terrainのデータ　-> Terrainフォルダ

・UI
　テキストや会話ウィンドウなどを収納しています。



## 使用したアセット
・muyoutaisu  by Hituji15

・PicoChan    by Picola inc.

・RPG Monster Duo PBR Polyart  by Barking Dog

・Tettain Sample Asset Pack  by Unity Technologies

・Free Trees  by Ada King

・Fighting Motions Vol.1  by Magicpot Inc.

・Human Basic Motions FREE  by kevin lglesias


## その他の外部素材
・ダウンアニメーション　mixamo

・タイトル画面の背景　　ChatGPT

・NananaActionのロゴ　　ChatGPT

・会話時に表示されるウィンドウ　空想曲線
