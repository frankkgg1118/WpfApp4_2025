using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp4_2025
{
    /// <summary>
    /// MyDocumentViewer.xaml 的互動邏輯
    /// </summary>
    public partial class MyDocumentViewer : Window
    {
        // 定義一個變數來儲存目前的字體顏色，預設為黑色
        Color fontColor = Colors.Black;

        // 建構函式 (Constructor)：當視窗被建立時會執行的程式碼
        public MyDocumentViewer()
        {
            InitializeComponent(); // 初始化 XAML 定義的 UI 元件，這行必須在最前面

            // 設定顏色選擇器的初始選取顏色
            FontColorPicker.SelectedColor = fontColor;

            // 取得系統中所有可用的字型，並加入到字型下拉選單 (ComboBox) 中
            foreach (FontFamily font in Fonts.SystemFontFamilies)
            {
                FontFamilyComboBox.Items.Add(font);
            }
            // 設定預設選取第 2 個字型 (索引從 0 開始)
            FontFamilyComboBox.SelectedIndex = 1;

            // 設定字體大小下拉選單的資料來源
            // 使用 List<double> 來建立常見的字體大小數值
            FontSizeComboBox.ItemsSource = new List<double>()
            {
                8,9,10,11,12,14,16,18,20,22,24,26,28,36,48,72
            };
            // 設定預設選取第 5 個大小 (即數值 12)
            FontSizeComboBox.SelectedIndex = 4;
        }

        // 事件：當顏色選擇器的顏色改變時觸發
        private void FontColorPicker_SelectedColorChanged(object sender, RoutedPropertyChangedEventArgs<Color?> e)
        {
            // 更新目前的顏色變數，(Color)e.NewValue 是將可為 null 的值強制轉型為 Color
            fontColor = (Color)e.NewValue;

            // 建立一個實心筆刷 (SolidColorBrush)，因為 WPF 的前景屬性需要 Brush 而非單純的 Color
            SolidColorBrush fontBrush = new SolidColorBrush(fontColor);

            // 將目前 RichTextBox 選取的文字 (Selection) 套用新的顏色屬性
            MainRichTextBox.Selection.ApplyPropertyValue(TextElement.ForegroundProperty, fontBrush);
        }

        // 事件：當字型下拉選單的選擇改變時觸發
        private void FontFamilyComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 確保使用者真的有選到東西 (防止程式剛啟動時觸發導致錯誤)
            if (FontFamilyComboBox.SelectedItem != null)
            {
                // 將目前 RichTextBox 選取的文字套用新的字型 (FontFamily)
                MainRichTextBox.Selection.ApplyPropertyValue(TextElement.FontFamilyProperty, FontFamilyComboBox.SelectedItem);
            }
        }

        // 事件：當字體大小下拉選單的選擇改變時觸發
        private void FontSizeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 確保有選取數值
            if (FontSizeComboBox.SelectedItem != null)
            {
                // 將目前 RichTextBox 選取的文字套用新的字體大小 (FontSize)
                MainRichTextBox.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, FontSizeComboBox.SelectedItem);
            }
        }

        // 命令：當按下「新建」(New) 按鈕時觸發
        private void NewCommand_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            // 建立一個新的 MyDocumentViewer 視窗實例 (Instance)
            MyDocumentViewer newDocumentViewer = new MyDocumentViewer();
            // 顯示這個新視窗
            newDocumentViewer.Show();
        }

        // 命令：當按下「開啟」(Open) 按鈕時觸發 (目前尚未實作內容)
        private void OpenCommand_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            // 這裡通常會使用 OpenFileDialog 來讓使用者選擇檔案
        }

        // 命令：當按下「儲存」(Save) 按鈕時觸發 (目前尚未實作內容)
        private void SaveCommand_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            // 這裡通常會使用 SaveFileDialog 來將 RichTextBox 的內容存成檔案
        }

        // 事件：當按下垃圾桶按鈕時觸發
        private void TrashButton_Click(object sender, RoutedEventArgs e)
        {
            // 清空 RichTextBox 內的所有文件區塊 (Blocks)
            MainRichTextBox.Document.Blocks.Clear();
        }
    }
}