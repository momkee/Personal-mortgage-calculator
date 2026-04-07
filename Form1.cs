using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 個人房貸試算器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            groupBox1.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // --- A. 讀取並驗證輸入值 ---
                if (!double.TryParse(textBox1.Text, out double totalHousePrice) ||
                    !double.TryParse(textBox2.Text, out double downPayment) ||
                    !double.TryParse(textBox3.Text, out double annualRate) ||
                    !int.TryParse(textBox4.Text, out int loanYears))
                {
                    MessageBox.Show("請確保所有欄位皆已輸入正確數字格式！", "輸入錯誤");
                    return;
                }

                // --- B. 核心計算邏輯 ---
                double loanAmount = totalHousePrice - downPayment;       // 貸款總金額
                double monthlyRate = annualRate / 100 / 12;              // 月利率
                int totalMonths = loanYears * 12;                        // 總期數

                // 每月應繳金額 (本息平均攤還公式)
                double monthlyPayment = 0;
                if (monthlyRate > 0)
                {
                    monthlyPayment = loanAmount * (monthlyRate * Math.Pow(1 + monthlyRate, totalMonths)) /
                                     (Math.Pow(1 + monthlyRate, totalMonths) - 1);
                }
                else // 考慮極端情況：0 利率
                {
                    monthlyPayment = loanAmount / totalMonths;
                }

                // 首期利息與本金
                double firstMonthInterest = loanAmount * monthlyRate;
                double firstMonthPrincipal = monthlyPayment - firstMonthInterest;

                // 總還款與總利息
                double totalRepayment = monthlyPayment * totalMonths;
                double totalInterest = totalRepayment - loanAmount;

                // --- C. 格式化輸出到 Label (千分位 + 小數點二位) ---
                label14.Text = $"{loanAmount:N2} 元";
                label15.Text = $"{monthlyPayment:N2} 元";
                label16.Text = $"本金: {firstMonthPrincipal:N2}元 / 利息: {firstMonthInterest:N2}元";
                label17.Text = $"{totalInterest:N2} 元";
                label18.Text = $"{totalRepayment:N2} 元";

                // --- D. 顯示結果面板 ---
                groupBox1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("計算過程中發生錯誤，請檢查輸入內容。");
            }
        }
    }
}
