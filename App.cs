using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

[assembly: AssemblyTitle("一二布布桌宠")]
[assembly: AssemblyProduct("一二布布桌宠")]
[assembly: AssemblyDescription("一二和布布会陪你敲键盘")]
[assembly: AssemblyVersion("1.3.0.0")]
[assembly: AssemblyFileVersion("1.3.0.0")]

namespace BearDesk
{
    internal static class App
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-test")
                return SelfTest();
            bool isFirst;
            using (var mutex = new Mutex(true, "Local\\YiErBuBuDeskPet-v1", out isFirst))
            {
                if (!isFirst)
                {
                    var window = NativeInput.FindWindow(null, PetWindow.PetTitle);
                    if (window != IntPtr.Zero)
                        NativeInput.PostMessage(window, NativeInput.ReopenMessage, IntPtr.Zero, IntPtr.Zero);
                    return 0;
                }
                var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                try
                {
                    return app.Run(new PetWindow());
                }
                catch (System.IO.FileNotFoundException)
                {
                    MessageBox.Show("桌宠素材文件缺失。请重新解压完整的发布包。", PetWindow.PetTitle,
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return 1;
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        private static int SelfTest()
        {
            try
            {
                CheckRenderedFeedback();
                CheckCompanionScenes();
                CheckTypingCadence();
                using (var window = new HwndSource(new HwndSourceParameters("一二布布桌宠 · 测试")))
                {
                    if (!NativeInput.Listen(window.Handle, true))
                        return 3;
                    if (!NativeInput.Listen(window.Handle, false))
                        return 4;
                }
                return SmokeTestWindow();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                return 1;
            }
        }

        private static void CheckRenderedFeedback()
        {
            var preview = new PetView();
            foreach (bool useBubu in new[] { false, true })
            {
                preview.SelectBear(useBubu, false, false);
                byte[] idle = ReadPixels(preview.RenderPose(0, false, false, 0, 0, 0, 0, 0, 0, 0, 0));
                byte[] a = ReadPixels(preview.RenderPose(0x41, false, false, 0, 0, 0, 0, 0, 0, 0, 0));
                byte[] p = ReadPixels(preview.RenderPose(0x50, true, false, 0, 0, 0, 0, 0, 0, 0, 0));
                byte[] badge = ReadPixels(preview.RenderPose(0x41, false, true, 0, 0, 0, 0, 0, 0, 0, 0));
                byte[] mouse = ReadPixels(preview.RenderPose(0, false, false, 1, .7, -.4, 0, 0, 0, 0, 0));
                byte[] left = ReadPixels(preview.RenderPose(0, false, false, 1, .7, -.4, 1, 0, 0, 0, 0));
                byte[] right = ReadPixels(preview.RenderPose(0, false, false, 1, .7, -.4, 0, 1, 0, 0, 0));
                byte[] scrollUp = ReadPixels(preview.RenderPose(0, false, false, 1, .7, -.4, 0, 0, 0, 1, 0));
                byte[] scrollDown = ReadPixels(preview.RenderPose(0, false, false, 1, .7, -.4, 0, 0, 0, -1, 0));
                int faceBytes = 218 * PetView.DrawingSize * 4;
                if (idle.SequenceEqual(a) || a.SequenceEqual(p) || a.SequenceEqual(badge)
                    || !idle.Take(faceBytes).SequenceEqual(a.Take(faceBytes))
                    || !idle.Take(faceBytes).SequenceEqual(p.Take(faceBytes))
                    || idle.Take(faceBytes).SequenceEqual(mouse.Take(faceBytes))
                    || CountVisibleEyes(mouse) != 2
                    || mouse.SequenceEqual(left) || left.SequenceEqual(right) || scrollUp.SequenceEqual(scrollDown))
                    throw new InvalidOperationException("Keyboard or mouse feedback did not render as expected");

                preview.SetPrivacy(true);
                byte[] privateA = ReadPixels(preview.RenderPose(0x41, false, true, 0, 0, 0, 0, 0, 0, 0, 0));
                byte[] privateP = ReadPixels(preview.RenderPose(0x50, false, true, 0, 0, 0, 0, 0, 0, 0, 0));
                if (idle.SequenceEqual(privateA) || !privateA.SequenceEqual(privateP))
                    throw new InvalidOperationException("Privacy mode did not hide key identity");
                preview.SetPrivacy(false);
            }
        }

        private static int CountVisibleEyes(byte[] pixels)
        {
            // At the working face's eye line, a slight turn keeps both dot eyes visible.
            int count = 0, width = 0;
            for (int x = 110; x <= 263; x++)
            {
                int pixel = (161 * PetView.DrawingSize + x) * 4;
                bool dark = pixels[pixel + 3] >= 225 && pixels[pixel] < 90
                    && pixels[pixel + 1] < 90 && pixels[pixel + 2] < 115;
                if (dark)
                    width++;
                else
                {
                    if (width >= 9)
                        count++;
                    width = 0;
                }
            }
            return count + (width >= 9 ? 1 : 0);
        }

        private static void CheckCompanionScenes()
        {
            var scenes = new CompanionScenes();
            foreach (bool useBubu in new[] { false, true })
            {
                scenes.StartHandoff(0, !useBubu, useBubu, false);
                CheckFrames(scenes, 1.76, 2.68, CompanionScenes.HandoffDuration);
                scenes.StartWater(0, useBubu);
                CheckFrames(scenes, 1.85, 2.65, CompanionScenes.WaterDuration);
            }
        }

        private static void CheckFrames(CompanionScenes scenes, double first, double second, double duration)
        {
            byte[] a = ReadPixels(PetView.RenderFrame(delegate(System.Windows.Media.DrawingContext dc) { scenes.Draw(dc, first); }));
            byte[] b = ReadPixels(PetView.RenderFrame(delegate(System.Windows.Media.DrawingContext dc) { scenes.Draw(dc, second); }));
            if (!scenes.Active(second) || scenes.Active(duration + .01) || a.SequenceEqual(b) || !a.Any(value => value > 0))
                throw new InvalidOperationException("Companion scene frames or duration did not advance");
        }

        private static void CheckTypingCadence()
        {
            var cadence = new TypingCadence();
            for (int seconds = 0; seconds < TypingCadence.TargetSeconds; seconds++)
            {
                if (cadence.Record(seconds))
                    throw new InvalidOperationException("Water break started early");
            }
            if (!cadence.Record(TypingCadence.TargetSeconds) || cadence.Record(TypingCadence.TargetSeconds + 50))
                throw new InvalidOperationException("Typing duration or idle reset failed");
        }

        private static int SmokeTestWindow()
        {
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            var window = new PetWindow(false) { Opacity = 0 };
            var deadline = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            deadline.Tick += delegate
            {
                deadline.Stop();
                app.Shutdown(5);
            };
            window.ContentRendered += delegate
            {
                window.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate
                {
                    deadline.Stop();
                    int result = 0;
                    try
                    {
                        if (!window.IsVisible || !window.InputListening || !window.Topmost)
                            throw new InvalidOperationException("Initial overlay state");
                        if (window.Width != 160 || window.Height != 160)
                            throw new InvalidOperationException("Default preset size");
                        Point first = window.PointToScreen(new Point(0, 0));
                        Point last = window.PointToScreen(new Point(window.ActualWidth, window.ActualHeight));
                        var desktop = System.Windows.Forms.Screen.PrimaryScreen.WorkingArea;
                        if (first.X < desktop.Left - 1 || first.Y < desktop.Top - 1
                            || last.X > desktop.Right + 1 || last.Y > desktop.Bottom + 1)
                            throw new InvalidOperationException("Overlay starts outside the working area");
                        window.SelectBear(true);
                        window.TogglePause();
                        if (window.InputListening)
                            throw new InvalidOperationException("Paused overlay is still listening");
                        window.TogglePause();
                        if (!window.InputListening)
                            throw new InvalidOperationException("Resumed overlay registration failed");
                        window.SetPetVisible(false);
                        if (window.IsVisible || window.InputListening)
                            throw new InvalidOperationException("Hidden overlay is still active");
                        window.SetPetVisible(true);
                        if (!window.IsVisible || !window.InputListening)
                            throw new InvalidOperationException("Reopening overlay failed");
                        var expected = new[] { 112, 160, 224 };
                        for (int i = 0; i < expected.Length; i++)
                        {
                            window.ChangeSize(i);
                            window.UpdateLayout();
                            Point corner = window.PointToScreen(new Point(window.ActualWidth, window.ActualHeight));
                            if (window.Width != expected[i] || window.Height != expected[i]
                                || Math.Abs(corner.X - last.X) > 2 || Math.Abs(corner.Y - last.Y) > 2)
                                throw new InvalidOperationException("Preset size or resize anchor");
                        }
                    }
                    catch (Exception e)
                    {
                        Console.Error.WriteLine(e);
                        result = 6;
                    }
                    window.Close();
                    app.Shutdown(result);
                }));
            };
            deadline.Start();
            return app.Run(window);
        }

        private static byte[] ReadPixels(BitmapSource bitmap)
        {
            int stride = bitmap.PixelWidth * 4;
            var result = new byte[bitmap.PixelHeight * stride];
            bitmap.CopyPixels(result, stride, 0);
            return result;
        }
    }
}
