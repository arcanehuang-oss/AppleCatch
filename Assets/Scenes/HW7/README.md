# HW7: No Bearish Candle!

## 詳細實作：

和之前一樣，我們利用協程函數進行掉落物生成，並利用 `Destroy(candleStick, 3.5f)` 讓每個生成的掉落物在固定時間後自動消失。這點也和之前的作業實現方式相同。

由於久留美一直在賠錢，因此我們設計讓久留美閃避場景中隨機掉落的 K 線（表示股市中的股價漲跌），其中綠色 K 線代表股價下跌，當我們遇到綠色 K 線時就代表我們又要賠錢了；反之，碰到紅色 K 線時我們理論上能夠賺錢，但由於我們操作的角色是久留美，因此當我們快要碰到紅色 K 線時，紅色 K 線會變成綠色 K 線，於是碰到後仍然會賠錢。

因為紅色 K 線永遠不會碰觸到玩家，因此我們並未為紅色 K 線掛上 Collision 組件，並且在腳本中利用 K 線的目前高度 `Candlestick.transform.position.y` 和與玩家的水平距離 `Mathf.Abs(Player.transform.position.x - Candlestick.transform.position.x)` 共同圈出一個矩形範圍，紅色 K 線只會在位於該矩形範圍內時會轉變為綠色 K 線。之所以這麼設計，是因為玩家的形狀非常偏向窄長方形，使用半徑法會導致高度不夠高或寬度過寬。

我們利用 `transform.rotation = new(0, 0, 0, 0)` 和 `transform.rotation = new(0, 180, 0, 0)` 使得角色在左移和右移時會有不同朝向。

除此之外，我們使用螢幕上的按鈕控制玩家，但玩家可能會將角色移動到按鈕後面，因此我們還通過修改 `buttonImage.style.opacity` 屬性控制按鈕在遮擋玩家時將不透明度改為 50%（並利用 UI Toolkit 裡的 `Transition Animations` 機制控制按鈕在改變透明度時套用 Ease-Out 動畫，如此一來就可以快速讓按鈕不再遮擋玩家）。遊戲計時結束後自動結束遊戲的邏輯也和先前的作業實現方式相同。

## 遇到的問題：

0. 因為我們找不到久留美的 3D 模型，並且我們在這個作業中會用到的技術和先前作業中使用的技術並無二致，因此改採用 2D 的表現形式（該場景依舊保留在和上一份作業相同的 3D 專案內）。久留美的 Q 版形象由 Microsoft Copilot 所設計。
1. 因為掛在預製體上的腳本不能序列化場景物件，且若直接將該序列化欄位指向對應場景物件的預製體會導致 `transform.position` 不會隨著遊戲進行自動更新；因此我們必須使用 `GameObject.Find()` 來搜尋場景中物件的引用，或是在掛在該物件的腳本內新增一個回傳該物件引用的 `Init()` 方法。
2. 在 2D 遊戲中，應該只在地形輪廓使用 `Edge Collider` ，否則可能導致兩物件之間無法正常發生碰撞（因 `Edge Collider` 不像其他碰撞框一樣是封閉區域，故它們之間的碰撞可能不如預期，現在使用的是 `Polygon Collider`，也可以改用多個簡單碰撞框的組合）。
3. 使用 UI Toolkit 將 Spirit 圖片指定為按鈕需要使用 `Image` 類別物件並註冊一個 `PointerUpEvent` 和 `PointerDownEvent` 的回調函數，但由於 UI Toolkit 只在游標在該按鈕圖片上被按下或被釋放時才會觸發回調，導致當玩家釋放游標的位置不在該按紐上時角色會持續移動。該問題已透過 `CapturePointer(evt.pointerId)` 方法指定當游標按下該按鈕後，即使移出按鈕範圍也會繼續檢查該游標是否被釋放，隨後再利用 `ReleasePointer(evt.pointerId)` 方法停止繼續檢查該游標。
4. UI Toolkit 並未內建和 uGUI 相同的 Image Filled 功能，因此使用最新推出的 Gemini-4-Hydrogen 設計了一套使用 Mesh API、跨版本通用的復刻方案，即自訂組件 `FilledImageElement`。
5. 該遊戲畫面在不同設備上可能會發生意外裁切（比如我的手機）。該錯誤已通過將 Pixel Perfect Camera 的 Crop Frame 設為 Letterbox 的方式解決。

## DEMO 影片連結

https://youtu.be/T7a62irw5xk