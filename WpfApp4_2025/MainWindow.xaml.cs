using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4_2025
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// 這是主視窗的後端邏輯
    /// </summary>
    public partial class MainWindow : Window
    {
        // 建構函式：程式啟動並建立此視窗時會執行
        public MainWindow()
        {
            // 初始化元件：載入並解析對應的 XAML 檔案，繪製 UI
            InitializeComponent();
        }

        // 事件處理器：當使用者在主視窗按下「開啟」(Open) 按鈕時觸發
        // 對應 XAML 中的 Button Click="Open_Button_Click"
        private void Open_Button_Click(object sender, RoutedEventArgs e)
        {
            // 1. 建立物件 (Instantiation)
            // 產生一個新的 MyDocumentViewer 視窗實體
            MyDocumentViewer myDocumentViewer = new MyDocumentViewer();

            // 2. 顯示視窗
            // 使用 .Show() 方法開啟視窗
            // 這代表「非強制回應」(Non-modal) 視窗，使用者可以同時操作主視窗和新視窗
            myDocumentViewer.Show();
        }
    }
}