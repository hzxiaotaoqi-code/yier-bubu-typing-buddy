using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Drawing = System.Drawing;
using Tray = System.Windows.Forms;

namespace BearDesk
{
    internal sealed class PetWindow : Window
    {
        internal const string PetTitle = "一二布布桌宠";
        private static readonly int[] PresetSizes = { 112, 160, 224 };
        private static readonly TimeSpan ActiveFrame = TimeSpan.FromMilliseconds(25);
        private static readonly TimeSpan IdleFrame = TimeSpan.FromMilliseconds(90);
        private readonly PetView pet = new PetView();
        private readonly DispatcherTimer animation;
        private readonly Tray.NotifyIcon tray;
        private readonly Drawing.Icon trayIcon;
        private readonly Tray.ContextMenuStrip menu;
        private readonly Tray.ToolStripMenuItem yier, bubu, pause, top, visibility, privacy, sound;
        private readonly Tray.ToolStripMenuItem[] sizes;
        private readonly bool showTray;
        private HwndSource source;
        private IntPtr windowHandle;
        private bool paused, privateMode, soundEnabled = true, inputListening, pressed, moved;
        private int dragX, dragY, startX, startY, selectedSize = 1;

        internal PetWindow(bool showTray = true)
        {
            this.showTray = showTray;
            Title = PetTitle;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            Topmost = true;
            Width = Height = PresetSizes[selectedSize];
            Content = new Viewbox { Child = pet, Stretch = Stretch.Uniform };
            Cursor = Cursors.Hand;

            animation = new DispatcherTimer(DispatcherPriority.Render);
            animation.Interval = ActiveFrame;
            animation.Tick += Animate;

            menu = new Tray.ContextMenuStrip();
            menu.Font = new Drawing.Font("Microsoft YaHei UI", 9);
            yier = MakeItem("一二", delegate { SelectBear(false); });
            bubu = MakeItem("布布", delegate { SelectBear(true); });
            pause = MakeItem("暂停键鼠同步", TogglePause);
            top = MakeItem("窗口置顶", delegate { Topmost = !Topmost; });
            visibility = MakeItem("隐藏桌宠", delegate { SetPetVisible(!IsVisible); });
            privacy = MakeItem("隐私模式（隐藏键名和键位）", delegate
            {
                privateMode = !privateMode;
                pet.SetPrivacy(privateMode);
            });
            sound = MakeItem("换班音效", delegate { soundEnabled = !soundEnabled; });
            var size = new Tray.ToolStripMenuItem("大小");
            sizes = new[]
            {
                MakeItem("小", delegate { ChangeSize(0); }),
                MakeItem("标准", delegate { ChangeSize(1); }),
                MakeItem("大", delegate { ChangeSize(2); })
            };
            size.DropDownItems.AddRange(sizes);
            menu.Items.AddRange(new Tray.ToolStripItem[]
            {
                yier, bubu, new Tray.ToolStripSeparator(), size, top, privacy, pause,
                new Tray.ToolStripSeparator(), sound, visibility,
                new Tray.ToolStripSeparator(), MakeItem("退出", Close)
            });
            menu.Opening += RefreshMenu;
            menu.Closed += delegate { EndDrag(); };

            trayIcon = Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location)
                ?? (Drawing.Icon)Drawing.SystemIcons.Application.Clone();
            tray = new Tray.NotifyIcon();
            tray.Icon = trayIcon;
            tray.Text = PetTitle;
            tray.ContextMenuStrip = menu;
            tray.DoubleClick += delegate
            {
                if (!IsVisible)
                    SetPetVisible(true);
                else
                    pet.Heart();
            };
            MouseLeftButtonDown += BeginDrag;
            MouseLeftButtonUp += delegate { EndDrag(); };
            MouseRightButtonUp += OpenMenu;
        }

        internal bool InputListening { get { return inputListening; } }

        internal void SelectBear(bool useBubu)
        {
            pet.SelectBear(useBubu, IsVisible, soundEnabled && showTray);
            animation.Interval = ActiveFrame;
            tray.Text = useBubu ? "一二布布桌宠 · 布布" : "一二布布桌宠 · 一二";
        }

        internal void SetPetVisible(bool visible)
        {
            if (visible == IsVisible)
                return;
            if (visible)
            {
                Show();
                KeepOnScreen();
                UpdateInput();
                pet.Heart();
                animation.Start();
            }
            else
            {
                EndDrag();
                Hide();
                UpdateInput();
                pet.HidePet();
                animation.Stop();
            }
        }

        internal void TogglePause()
        {
            paused = inputListening && !paused;
            pet.SetPaused(paused);
            UpdateInput();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            source = (HwndSource)PresentationSource.FromVisual(this);
            windowHandle = source.Handle;
            source.AddHook(ReceiveMessage);
            Tray.Screen screen = Tray.Screen.PrimaryScreen;
            if (screen != null)
            {
                Drawing.Rectangle area = screen.WorkingArea;
                double scale = source.CompositionTarget.TransformToDevice.M11;
                MoveWindow(area.Right - (int)Math.Round(Width * scale) - 20, area.Bottom - (int)Math.Round(Height * scale) - 11);
            }
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            tray.Visible = showTray;
            UpdateInput();
            pet.Advance();
            animation.Start();
        }

        private void UpdateInput()
        {
            bool desired = IsVisible && !paused && windowHandle != IntPtr.Zero;
            if (desired == inputListening)
                return;
            bool success = NativeInput.Listen(windowHandle, desired);
            if (success)
                inputListening = desired;
        }

        private IntPtr ReceiveMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (message == NativeInput.RawInputMessage && inputListening && IsVisible && !paused && !pressed && !menu.Visible)
            {
                InputSignal signal;
                if (NativeInput.ReadActivity(lParam, !privateMode, out signal))
                {
                    pet.React(signal);
                    if (animation.Interval != ActiveFrame)
                        animation.Interval = ActiveFrame;
                }
            }
            else if (message == NativeInput.ReopenMessage)
            {
                SetPetVisible(true);
                pet.Heart();
                handled = true;
            }
            else if (message == NativeInput.DisplayChangeMessage)
            {
                Dispatcher.BeginInvoke(new Action(KeepOnScreen));
            }
            else if (message == 0x0021) // WM_MOUSEACTIVATE
            {
                handled = true;
                return new IntPtr(3); // MA_NOACTIVATE keeps other apps focused.
            }
            return IntPtr.Zero;
        }

        private void Animate(object sender, EventArgs e)
        {
            if (pressed)
                DragFrame();
            pet.Advance();
            animation.Interval = pet.RecentlyActive || pressed ? ActiveFrame : IdleFrame;
        }

        private void BeginDrag(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                pet.Heart();
                animation.Interval = ActiveFrame;
                return;
            }
            NativeInput.ScreenPoint cursor;
            if (!NativeInput.GetCursorPos(out cursor))
                return;
            Point window = PointToScreen(new Point(0, 0));
            dragX = cursor.X;
            dragY = cursor.Y;
            startX = (int)Math.Round(window.X);
            startY = (int)Math.Round(window.Y);
            moved = false;
            pressed = true;
            pet.ReleaseMouse();
            CaptureMouse();
            animation.Interval = ActiveFrame;
            e.Handled = true;
        }

        private void DragFrame()
        {
            if ((NativeInput.GetAsyncKeyState(1) & 0x8000) == 0)
            {
                EndDrag();
                return;
            }
            NativeInput.ScreenPoint cursor;
            if (!NativeInput.GetCursorPos(out cursor))
                return;
            int x = cursor.X - dragX, y = cursor.Y - dragY;
            if (!moved && Math.Abs(x) + Math.Abs(y) <= 4)
                return;
            moved = true;
            MoveWindow(startX + x, startY + y);
        }

        private void EndDrag()
        {
            if (!pressed)
                return;
            pressed = false;
            if (IsMouseCaptured)
                ReleaseMouseCapture();
            if (moved)
                KeepOnScreen();
        }

        private void MoveWindow(int x, int y)
        {
            if (windowHandle != IntPtr.Zero)
            {
                const uint noSizeNoZOrderNoActivate = 0x0015;
                NativeInput.SetWindowPos(windowHandle, IntPtr.Zero, x, y, 0, 0, noSizeNoZOrderNoActivate);
            }
        }

        private void KeepOnScreen()
        {
            if (windowHandle == IntPtr.Zero || !IsVisible)
                return;
            Point current = PointToScreen(new Point(0, 0));
            double scale = source.CompositionTarget.TransformToDevice.M11;
            int x = (int)Math.Round(current.X), y = (int)Math.Round(current.Y);
            int width = (int)Math.Round(Width * scale), height = (int)Math.Round(Height * scale);
            var center = new Drawing.Point(x + width / 2, y + height / 2);
            Drawing.Rectangle area = Tray.Screen.FromPoint(center).WorkingArea;
            int clampedX = Math.Max(area.Left, Math.Min(area.Right - width, x));
            int clampedY = Math.Max(area.Top, Math.Min(area.Bottom - height, y));
            if (clampedX != x || clampedY != y)
                MoveWindow(clampedX, clampedY);
        }

        internal void ChangeSize(int value)
        {
            Point old = PointToScreen(new Point(0, 0));
            double previous = Width;
            selectedSize = value;
            Width = Height = PresetSizes[value];
            Matrix transform = source.CompositionTarget.TransformToDevice;
            double delta = previous - Width;
            MoveWindow((int)Math.Round(old.X + delta * transform.M11), (int)Math.Round(old.Y + delta * transform.M22));
            KeepOnScreen();
        }

        private void OpenMenu(object sender, MouseButtonEventArgs e)
        {
            EndDrag();
            menu.Show(Tray.Cursor.Position);
            e.Handled = true;
        }

        private void RefreshMenu(object sender, CancelEventArgs e)
        {
            pet.ReleaseMouse();
            yier.Checked = !pet.IsBubu;
            bubu.Checked = pet.IsBubu;
            pause.Text = paused ? "恢复键鼠同步" : IsVisible && !inputListening ? "重试键鼠同步" : "暂停键鼠同步";
            pause.Enabled = IsVisible;
            top.Checked = Topmost;
            privacy.Checked = privateMode;
            sound.Checked = soundEnabled;
            visibility.Text = IsVisible ? "隐藏桌宠" : "显示桌宠";
            for (int i = 0; i < sizes.Length; i++)
            {
                sizes[i].Checked = selectedSize == i;
                sizes[i].Enabled = IsVisible;
            }
        }

        private static Tray.ToolStripMenuItem MakeItem(string text, Action action)
        {
            return new Tray.ToolStripMenuItem(text, null, delegate { action(); });
        }

        protected override void OnClosed(EventArgs e)
        {
            animation.Stop();
            if (inputListening)
                NativeInput.Listen(windowHandle, false);
            if (source != null)
                source.RemoveHook(ReceiveMessage);
            tray.Visible = false;
            tray.Dispose();
            trayIcon.Dispose();
            menu.Dispose();
            base.OnClosed(e);
        }
    }
}
