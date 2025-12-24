using System.Windows;
using System.Windows.Input;

namespace UpNote
{
    public partial class MainWindow : Window
    {
        OverlayWindow overlay;

        public MainWindow()
        {
            InitializeComponent();
            overlay = new OverlayWindow();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        protected override void OnStylusButtonDown(StylusButtonEventArgs e)
        {
            // 펜 우클릭 버튼으로 오버레이 토글
            if (e.StylusButton != null && e.StylusButton.Guid == StylusButton.RightButton.Guid)
            {
                if (overlay.IsVisible)
                    overlay.Hide();
                else
                    overlay.Show();
            }
            base.OnStylusButtonDown(e);
        }
    }
}