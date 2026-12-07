# HW8

## 詳細實作

我們使用 Mecanim 動畫系統播放玩家操作角色 Clawd 的跳躍動畫，並利用 `OnCollisionEnter2D` 方法使得角色在碰到雲朵後速度歸零、重新向上跳起並重播跳躍動畫。攝影機利用 `Lerp` 方法平滑追蹤玩家操作角色，並將追蹤目標位置的Ｘ軸座標限制在固定值。可拾取物品利用 `Mathf.Sin(Time.time * speed)` 方法讓物品隨著時間不停在餘弦函數中上下偏移。

至於 PPT 中提到的左右翻轉功能在上一份作業中已有實作，其實作方式是透過 `transform.rotation = (0, 1, 0, 0)` 達成，其中第一到第三個值分別表示三個旋轉軸（Ｘ、Ｙ、Ｚ）、而第四個值代表旋轉角度（$cos(θ/2) = 0$，算出 $θ = 180^{∘}$，也就是沿Ｙ軸旋轉 180 度，也可以改用 `transform.rotation = Quaternion.Euler(0, 180, 0)` 的方式得到相同結果）。另一個功能是使用方向鍵和空白鍵操作角色，這在最初加入專題前的簡單角色移動 Demo 中已經實作過。

## 遇到的問題

1. 將 GIF 匯出為 2D Sprite，再對其進行切割時遇到了經常留下空白格的問題。該問題尚未獲得根本解決，但已通過選取該空白格再按下 Delete 鍵將空白格移除並手動調整的方式暫時獲得解決。

## DEMO 影片連結

[https://youtube.com/shorts/HUEe-oT9c40](https://youtube.com/shorts/HUEe-oT9c40?feature=share)

## 特別感謝


| 用途                 | 網站                                                     |
| ------------------ | ------------------------------------------------------ |
| 將 GIF 轉成 Sprite 圖集 | [Split GIF image into frames](https://ezgif.com/split) |
