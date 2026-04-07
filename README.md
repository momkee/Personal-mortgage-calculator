這個專案提供一個簡潔的桌面應用程式，協助使用者快速計算房貸。
透過輸入房屋總價、自備款、利率及年限，程式能自動依據公式，產出結果
本程式的運行流程分為三個階段：初始化、資料獲取與運算、結果展示。

1.當視窗載入時，將包含結果標籤的 groupBox1 設定為 Visible = false。
2.當使用者點擊按鈕時，程式執行以下數學轉換：M=P*((r(1+r)^n/(1+r)^n-1)，P=貸款總額，r=月利率 (年利率/ 0.12)，n = 總期數 (年限 × 12)
3.點擊按鈕後groupBox1 設定為 Visible = true
<img width="1822" height="810" alt="image" src="https://github.com/user-attachments/assets/23f3ef10-8373-46ee-bad2-38364a8c1a9d" />
