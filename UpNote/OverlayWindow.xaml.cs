using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;

namespace UpNote
{
    public partial class OverlayWindow : Window
    {
        public OverlayWindow()
        {
            InitializeComponent(); // XAML 연결
            inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            inkCanvas.DefaultDrawingAttributes = new DrawingAttributes
            {
                Color = Colors.Red,
                Width = 3,
                Height = 3,
                IgnorePressure = false,
                FitToCurve = true
            };
        }

        protected override void OnStylusButtonDown(StylusButtonEventArgs e)
        {
            if (e.StylusButton != null && e.StylusButton.Guid == StylusButton.EraserButton.Guid)
            {
                inkCanvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
            }
            base.OnStylusButtonDown(e);
        }

        protected override void OnStylusButtonUp(StylusButtonEventArgs e)
        {
            if (e.StylusButton != null && e.StylusButton.Guid == StylusButton.EraserButton.Guid)
            {
                inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            }
            base.OnStylusButtonUp(e);
        }
    }
}