# Moonpost 雲端郵差

Unity 2D 物理小遊戲　｜　陳嘉恩　414262349　｜　HW8

從最下方的雲出發，帶小貓跳上六朵高低交錯的雲，碰到山頂的旗子即可過關。

## 操作方式

按 ←、→ 移動，按空白鍵起跳。在空中仍可調整方向，落到雲上後才能再次起跳。若掉出關卡，會回到起點。過關後，在畫面任一處按一下滑鼠左鍵即可重玩。

## 開啟專案

以 Unity Hub 加入專案資料夾，使用 Unity 6000.6.2f1 開啟。在 Project 視窗開啟 Assets/Scenes/GameScene.unity，再按 Play。

## 作業連結

- [GitHub 專案](https://github.com/bryan154/1151VR-HW8-414262349-Chen-ChiaEn)
- [YouTube 實機示範](https://youtu.be/4fbpMaKb-OY)

## 專案截圖

![起點與操作提示](Documentation/start.jpg)

![向旗子跳躍](Documentation/climb.jpg)

![碰旗後的過關畫面](Documentation/clear.jpg)

## 製作流程

1. **角色與移動**　匯入教材第六章的角色、雲、旗子及背景 PNG，將圖片設為 Sprite。玩家採用動態 Rigidbody2D，Gravity Scale 設為 3，凍結 Z 軸旋轉，並在腳邊配置 Circle Collider 2D。PlayerController.cs 在 FixedUpdate 更新水平速度，以 AddForce 的 Impulse 模式施加向上衝量 10.8。

2. **平台與落地**　每朵雲配置靜態 Rigidbody2D、Box Collider 2D 與 Platform Effector 2D，讓小貓從下方穿過、下降時站穩。角色以接觸法線的垂直分量判定腳下是否有支撐。

3. **走路動畫與轉向**　將 cat_walk1、cat_walk2、cat_walk3 依序設為 Walk 動畫影格，以每秒 9 格循環播放。Animator 的 Walking 參數在角色落地且有水平輸入時切入 Walk。向左或向右時，將 localScale.x 分別設為 −1 或 1。

4. **相機與過關**　相機在 LateUpdate 同步至玩家的 Y 座標上方 2.1 單位。旗子使用 Finish 標籤與 Trigger Collider，PlayerController 在 OnTriggerEnter2D 載入 ClearScene。過關場景偵測滑鼠左鍵後重新載入 GameScene。
