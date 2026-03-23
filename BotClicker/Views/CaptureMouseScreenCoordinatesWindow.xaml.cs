using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using BotClicker.Utils;
using Serilog;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Point = System.Drawing.Point;
using WPFCursor = System.Windows.Forms.Cursor;

namespace BotClicker.Views
{
    public partial class CaptureMouseScreenCoordinatesWindow : Window
    {
        #region Life Cycle

        public CaptureMouseScreenCoordinatesWindow()
        {
            DataContext = this;
            InitializeComponent();

            Log.Information("Opening capture mouse coordinates window");

            Title = Constants.CAPTURE_MOUSE_COORDINATES_WINDOW_TITLE;
            Width = 0;
            Height = 0;
            Top = 0;
            Left = 0;
            WindowStyle = WindowStyle.None;
            WindowStartupLocation = WindowStartupLocation.Manual;
            ResizeMode = ResizeMode.NoResize;

            Screen[] screens = Screen.AllScreens;
            Log.Debug("Total number of screens detected={Screens}", screens.Length);

            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            foreach (Screen screen in screens)
            {
                Log.Debug(screen.ToString());

                if (screen.Bounds.X < minX) minX = screen.Bounds.X;
                if (screen.Bounds.Y < minY) minY = screen.Bounds.Y;
                if (screen.Bounds.Right > maxX) maxX = screen.Bounds.Right;
                if (screen.Bounds.Bottom > maxY) maxY = screen.Bounds.Bottom;
            }

            Left = minX;
            Top = minY;
            Width = maxX - minX;
            Height = maxY - minY;

            Log.Debug("Set window size: width={Width:F0}, height={Height:F0}. Window position: left={Left}, top={Top}", Width, Height, Left, Top);
        }

        #endregion

        #region Event Handlers

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Point position = WPFCursor.Position;
            LabelXCoordinate.Content = position.X;
            LabelYCoordinate.Content = position.Y;
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);

            Point position = WPFCursor.Position;
            OnCoordinatesCaptured?.Invoke(this, position);

            Log.Information("Captured mouse position: {PositionX}, {PositionY}", position.X, position.Y);
            Close();
        }

        public event EventHandler<Point> OnCoordinatesCaptured;

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                Close();
            }
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            Log.Debug("Rendered window size: width={Width:F0}, height={Height:F0}. Window position: left={Left}, top={Top}", RenderSize.Width, RenderSize.Height, Left, Top);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            Log.Information("Closing capture mouse coordinates window");
        }

        #endregion
    }
}
