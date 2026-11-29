using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BearDesk
{
    internal sealed class PetView : FrameworkElement
    {
        internal const int DrawingSize = 352;
        private const double NoEvent = -100;
        private const double TapDuration = .30;
        private const double LabelDuration = .82;
        private static readonly Point LeftRest = new Point(122, 267);
        private static readonly Point RightRest = new Point(221, 267);
        private static readonly Typeface LabelFont = new Typeface(new FontFamily("Microsoft YaHei UI"),
            FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        private readonly Func<double> readTime;
        private readonly CompanionScenes scenes = new CompanionScenes();
        private readonly TypingCadence cadence = new TypingCadence();
        private readonly Badge[] badges = new Badge[4];
        private readonly double[] buttonTaps = { NoEvent, NoEvent, NoEvent, NoEvent, NoEvent };
        private HandTap leftTap = new HandTap { StartedAt = NoEvent };
        private HandTap rightTap = new HandTap { StartedAt = NoEvent };
        private bool isBubu, paused, privateMode, nextIsLeft = true;
        private int nextBadge, buttons;
        private double time, lastInteraction, mouseAt = NoEvent, heartAt = NoEvent, mouseX, mouseY, targetX, targetY;
        private double reach, wheel, horizontalWheel, typingEnergy, effort;

        private struct HandTap
        {
            internal ushort Key;
            internal Point Start;
            internal double StartedAt;
        }

        private struct Badge
        {
            internal string Label;
            internal Point Anchor;
            internal double At;
        }

        internal PetView() : this(null)
        {
        }

        internal PetView(Func<double> readTime)
        {
            this.readTime = readTime ?? StartClock();
            Width = Height = DrawingSize;
        }

        private static Func<double> StartClock()
        {
            var clock = Stopwatch.StartNew();
            return () => clock.Elapsed.TotalSeconds;
        }

        internal bool IsBubu { get { return isBubu; } }
        private bool Busy { get { return scenes.Active(readTime()); } }
        internal bool RecentlyActive { get { return Busy || time - lastInteraction < 2.5; } }

        internal void SelectBear(bool useBubu, bool animate, bool playSound)
        {
            if (isBubu == useBubu)
                return;
            bool previous = isBubu;
            isBubu = useBubu;
            ResetFeedback();
            scenes.Reset();
            if (animate)
                scenes.StartHandoff(readTime(), previous, useBubu, playSound);
            else
                Heart();
            InvalidateVisual();
        }

        private void StartWaterBreak()
        {
            if (Busy)
                return;
            ResetFeedback();
            scenes.StartWater(readTime(), isBubu);
            InvalidateVisual();
        }

        private void ResetFeedback()
        {
            ClearTaps();
            ReleaseMouse();
            typingEnergy = effort = 0;
            cadence.Reset();
            lastInteraction = readTime();
        }

        internal void HidePet()
        {
            scenes.Reset();
            ResetFeedback();
        }

        internal void ReleaseMouse()
        {
            for (int i = 0; i < buttonTaps.Length; i++)
                buttonTaps[i] = NoEvent;
            buttons = 0;
            mouseAt = NoEvent;
            mouseX = mouseY = targetX = targetY = reach = wheel = horizontalWheel = 0;
        }

        private void ClearTaps()
        {
            Array.Clear(badges, 0, badges.Length);
            leftTap = rightTap = new HandTap { StartedAt = NoEvent };
            nextBadge = 0;
            nextIsLeft = true;
        }

        internal void SetPaused(bool value)
        {
            paused = value;
            ResetFeedback();
            InvalidateVisual();
        }

        internal void SetPrivacy(bool value)
        {
            privateMode = value;
            ClearTaps();
            InvalidateVisual();
        }

        internal void Heart()
        {
            heartAt = lastInteraction = readTime();
            InvalidateVisual();
        }

        internal void React(InputSignal signal)
        {
            double now = readTime();
            lastInteraction = now;
            if (scenes.Active(now))
                return;

            if (signal.KeyDown)
            {
                typingEnergy = Math.Min(2, typingEnergy + .24);
                if (cadence.Record(now))
                {
                    StartWaterBreak();
                    return;
                }

                ushort key = privateMode ? (ushort)0 : signal.Key;
                bool useRight = !nextIsLeft;
                HandTap previous = useRight ? rightTap : leftTap;
                Point start = HandPosition(previous, useRight, now);
                if (useRight)
                    start = MoveTowards(start, MouseGrip(mouseX, mouseY), reach);
                var tap = new HandTap { Key = key, Start = start, StartedAt = now };
                if (useRight)
                    rightTap = tap;
                else
                    leftTap = tap;
                reach = 0;
                nextIsLeft = !nextIsLeft;

                if (key != 0)
                    AddBadge(key, now);
            }

            if (signal.Mouse)
            {
                mouseAt = now;
                buttons = (buttons | signal.ButtonsDown) & ~signal.ButtonsUp;
                for (int i = 0; i < buttonTaps.Length; i++)
                {
                    if ((signal.ButtonsDown & 1 << i) != 0)
                        buttonTaps[i] = now;
                }
                targetX = Clamp(targetX + signal.X * .031, -1, 1);
                targetY = Clamp(targetY + signal.Y * .031, -1, 1);
                wheel = Clamp(wheel + signal.Wheel / 120.0, -1, 1);
                horizontalWheel = Clamp(horizontalWheel + signal.HorizontalWheel / 120.0, -1, 1);
            }
        }

        private void AddBadge(ushort key, double now)
        {
            string label = DeskArt.KeyLabel(key);
            if (String.IsNullOrEmpty(label))
                return;
            Point anchor = DeskArt.KeyPosition(key);
            for (int i = 0; i < badges.Length; i++)
            {
                if (badges[i].Label == label && badges[i].Anchor == anchor)
                {
                    badges[i].At = now;
                    return;
                }
            }
            badges[nextBadge] = new Badge { Label = label, Anchor = anchor, At = now };
            nextBadge = (nextBadge + 1) % badges.Length;
        }

        internal void Advance()
        {
            double now = readTime();
            double elapsed = Math.Min(.15, Math.Max(0, now - time));
            double ease = 1 - Math.Exp(-elapsed * 19);
            time = now;
            double friction = Math.Exp(-elapsed * 4.0);
            targetX *= friction;
            targetY *= friction;
            wheel *= Math.Exp(-elapsed * 6.5);
            horizontalWheel *= Math.Exp(-elapsed * 6.5);
            mouseX += (targetX - mouseX) * ease;
            mouseY += (targetY - mouseY) * ease;
            bool movedRecently = time - mouseAt < .36 || buttons != 0;
            bool typing = time - Math.Max(leftTap.StartedAt, rightTap.StartedAt) < .16;
            double desiredReach = movedRecently && !typing ? 1 : 0;
            reach += (desiredReach - reach) * ease;
            typingEnergy *= Math.Exp(-elapsed * 1.5);
            effort += (Clamp((typingEnergy - .78) / .68, 0, 1) - effort) * (1 - Math.Exp(-elapsed * 6));
            for (int i = 0; i < badges.Length; i++)
            {
                if (badges[i].Label != null && time - badges[i].At >= LabelDuration)
                    badges[i] = default(Badge);
            }
            if (time - leftTap.StartedAt > TapDuration)
                leftTap.Key = 0;
            if (time - rightTap.StartedAt > TapDuration)
                rightTap.Key = 0;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            if (scenes.Draw(dc, time))
                return;

            bool resting = paused || time - lastInteraction > 42;
            double heartAge = time - heartAt;
            double lift = 1.2 * Math.Sin(time * (resting ? 1.7 : 2.65));
            if (heartAge >= 0 && heartAge < .64)
                lift -= 5.5 * Math.Sin(Math.PI * heartAge / .64);
            double blink = resting ? 1 : Blink(time);
            DrawWork(dc, leftTap.Key, Press(time - leftTap.StartedAt), rightTap.Key, Press(time - rightTap.StartedAt),
                HandPosition(leftTap, false, time), HandPosition(rightTap, true, time), reach, mouseX, mouseY,
                ButtonPress(0), ButtonPress(1), ButtonPress(2), wheel, horizontalWheel, lift, blink,
                ButtonPress(3), ButtonPress(4), effort);

            for (int i = 0; i < badges.Length; i++)
                DrawBadge(dc, badges[(nextBadge + i) % badges.Length], time);
            if (heartAge >= 0 && heartAge < 1.0)
            {
                DrawHeart(dc, 258 + 15 * heartAge, 96 - 48 * heartAge, 6.5 + 5 * Math.Sin(Math.PI * heartAge), 1 - heartAge);
                DrawHeart(dc, 279 + 17 * heartAge, 116 - 35 * heartAge, 5.5, .78 - heartAge * .74);
            }
            if (resting && heartAge >= 1.0)
            {
                DrawSleep(dc, time % 3);
                DrawSleep(dc, (time + 1.5) % 3);
            }
        }

        private void DrawWork(DrawingContext dc, ushort leftKey, double leftPress, ushort rightKey, double rightPress,
            Point leftHand, Point rightHand, double towardMouse, double x, double y,
            double leftButton, double rightButton, double wheelButton, double wheelStep, double horizontalStep,
            double lift, double blink, double backButton = 0, double forwardButton = 0, double focus = 0)
        {
            double turn = towardMouse * (.19 + .04 * Clamp(x, -1, 1));
            Point mouse = DeskArt.MousePosition(x, y);
            Point grip = MouseGrip(x, y);
            grip.Y += Math.Max(leftButton, Math.Max(rightButton, wheelButton)) * 1.8;
            rightHand = MoveTowards(rightHand, grip, towardMouse);
            BearArt.DrawDeskBody(dc, isBubu, turn, lift, blink, focus);
            DeskArt.DrawDesk(dc);
            DeskArt.DrawKeyboard(dc, leftKey, leftPress, rightKey, rightPress, privateMode);
            DeskArt.DrawMouse(dc, mouse, leftButton, rightButton, wheelButton, wheelStep, horizontalStep);
            BearArt.DrawDeskArms(dc, isBubu, turn, lift, leftHand, rightHand);
            DrawMouseFeedback(dc, mouse, leftButton, rightButton, wheelButton, wheelStep, horizontalStep,
                backButton, forwardButton);
        }

        private static Point MouseGrip(double x, double y)
        {
            Point mouse = DeskArt.MousePosition(x, y);
            return new Point(mouse.X - 9, mouse.Y + 5);
        }

        private double ButtonPress(int index)
        {
            return (buttons & (1 << index)) != 0 ? 1 : Press(time - buttonTaps[index]);
        }

        private static Point ContactPoint(ushort key, bool right)
        {
            return DeskArt.HasKey(key) ? DeskArt.KeyPosition(key) : DeskArt.PrivateKeyPosition(right);
        }

        private static Point HandPosition(HandTap tap, bool right, double now)
        {
            Point rest = right ? RightRest : LeftRest;
            double age = now - tap.StartedAt;
            if (age < 0 || age >= TapDuration)
                return rest;
            Point contact = ContactPoint(tap.Key, right);
            if (age < .075)
            {
                double portion = age / .075;
                Point travel = MoveTowards(tap.Start, contact, Ease(portion));
                travel.Y -= 7.5 * Math.Sin(Math.PI * portion);
                return travel;
            }
            if (age < .12)
                return contact;
            return MoveTowards(contact, rest, Ease((age - .12) / (TapDuration - .12)));
        }

        private static double Press(double age)
        {
            if (age < .038 || age >= .26)
                return 0;
            if (age < .076)
                return Ease((age - .038) / .038);
            return 1 - Ease((age - .076) / .184);
        }

        private static double Blink(double now)
        {
            double phase = (now + .81) % 4.7;
            return phase < .20 ? Math.Sin(Math.PI * phase / .20) : 0;
        }

        private void DrawBadge(DrawingContext dc, Badge badge, double now)
        {
            double age = now - badge.At;
            if (badge.Label == null || age < .035 || age >= LabelDuration)
                return;
            double progress = (age - .035) / (LabelDuration - .035);
            var text = new FormattedText(badge.Label, CultureInfo.GetCultureInfo("zh-CN"),
                FlowDirection.LeftToRight, LabelFont, 18, Paint(86, 49, 42, 1), VisualTreeHelper.GetDpi(this).PixelsPerDip);
            double w = Math.Max(30, text.Width + 16);
            double x = Clamp(badge.Anchor.X - w / 2, 12, DrawingSize - 12 - w);
            double y = badge.Anchor.Y - 30 - 53 * (1 - Math.Pow(1 - progress, 2));
            dc.PushOpacity(Math.Min(1, (1 - progress) * 3.6));
            dc.DrawRoundedRectangle(Paint(91, 49, 42, .15), null, new Rect(x, y + 2, w, 26), 7, 7);
            dc.DrawRoundedRectangle(Paint(255, 249, 229, 1), new Pen(Paint(145, 96, 78, .95), 1.4),
                new Rect(x, y, w, 25), 7, 7);
            dc.DrawText(text, new Point(x + (w - text.Width) / 2, y + (24 - text.Height) / 2));
            dc.Pop();
        }

        private static void DrawMouseFeedback(DrawingContext dc, Point mouse, double left, double right,
            double middle, double wheel, double horizontal, double backButton, double forwardButton)
        {
            double click = Math.Max(left, Math.Max(right, middle));
            if (click > .08)
            {
                var pen = RoundPen(217, 113, 134, .9 * click, 2.3);
                if (left > .08)
                    dc.DrawLine(pen, new Point(mouse.X - 15, mouse.Y - 21), new Point(mouse.X - 20, mouse.Y - 26));
                if (right > .08)
                    dc.DrawLine(pen, new Point(mouse.X + 14, mouse.Y - 21), new Point(mouse.X + 19, mouse.Y - 26));
                if (middle > .08)
                    dc.DrawLine(pen, new Point(mouse.X, mouse.Y - 24), new Point(mouse.X, mouse.Y - 31));
            }
            if (Math.Abs(wheel) > .11)
            {
                int direction = Math.Sign(wheel);
                var pen = RoundPen(178, 91, 114, .9 * Math.Abs(wheel), 2.3);
                var tip = new Point(mouse.X + 25, mouse.Y - direction * 5);
                dc.DrawLine(pen, new Point(tip.X - 4, tip.Y + direction * 5), tip);
                dc.DrawLine(pen, tip, new Point(tip.X + 4, tip.Y + direction * 5));
            }
            if (Math.Abs(horizontal) > .11)
            {
                int direction = Math.Sign(horizontal);
                var pen = RoundPen(178, 91, 114, .9 * Math.Abs(horizontal), 2.3);
                var tip = new Point(mouse.X + direction * 6, mouse.Y + 23);
                dc.DrawLine(pen, new Point(tip.X - direction * 5, tip.Y - 4), tip);
                dc.DrawLine(pen, tip, new Point(tip.X - direction * 5, tip.Y + 4));
            }
            if (backButton > .08)
                dc.DrawEllipse(Paint(217, 113, 134, backButton), null, new Point(mouse.X - 18, mouse.Y + 7), 3.2, 2.6);
            if (forwardButton > .08)
                dc.DrawEllipse(Paint(217, 113, 134, forwardButton), null, new Point(mouse.X - 19, mouse.Y + 1), 3.2, 2.6);
        }

        private static void DrawSleep(DrawingContext dc, double age)
        {
            double x = 270 + age * 13, y = 99 - age * 21, size = 7 + age * 1.8;
            var pen = RoundPen(136, 102, 116, .86 * Math.Sin(Math.PI * age / 3), 2.6);
            dc.DrawLine(pen, new Point(x, y), new Point(x + size, y - .8));
            dc.DrawLine(pen, new Point(x + size, y - .8), new Point(x + 1, y + size));
            dc.DrawLine(pen, new Point(x + 1, y + size), new Point(x + size + 1, y + size - .8));
        }

        private static void DrawHeart(DrawingContext dc, double x, double y, double size, double opacity)
        {
            var geometry = new StreamGeometry();
            using (StreamGeometryContext ctx = geometry.Open())
            {
                ctx.BeginFigure(new Point(x, y + size), true, true);
                ctx.BezierTo(new Point(x - size * 1.5, y + size * .08), new Point(x - size * .95, y - size), new Point(x, y - size * .35), true, false);
                ctx.BezierTo(new Point(x + size * .95, y - size), new Point(x + size * 1.5, y + size * .08), new Point(x, y + size), true, false);
            }
            dc.DrawGeometry(Paint(239, 114, 142, opacity), null, geometry);
        }

        private static Pen RoundPen(byte r, byte g, byte b, double opacity, double thickness)
        {
            return new Pen(Paint(r, g, b, opacity), thickness) {
                StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
            };
        }

        private static Brush Paint(byte r, byte g, byte b, double opacity)
        {
            return new SolidColorBrush(Color.FromArgb((byte)(255 * Clamp(opacity, 0, 1)), r, g, b));
        }

        private static Point MoveTowards(Point start, Point end, double value)
        {
            return start + (end - start) * value;
        }

        private static double Clamp(double number, double minimum, double maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, number));
        }

        private static double Ease(double value)
        {
            value = Clamp(value, 0, 1);
            return value * value * (3 - 2 * value);
        }

        internal BitmapSource RenderPose(ushort key, bool right, bool showBadge, double mouseReach, double x, double y,
            double leftButton, double rightButton, double wheelButton, double wheelStep, double horizontalStep)
        {
            return RenderFrame(delegate(DrawingContext dc)
            {
                bool tapped = key != 0;
                ushort visibleKey = privateMode ? (ushort)0 : key;
                Point leftHand = tapped && !right ? ContactPoint(visibleKey, false) : LeftRest;
                Point rightHand = tapped && right ? ContactPoint(visibleKey, true) : RightRest;
                DrawWork(dc, !right ? visibleKey : (ushort)0, tapped && !right ? 1 : 0,
                    right ? visibleKey : (ushort)0, tapped && right ? 1 : 0, leftHand, rightHand, mouseReach, x, y,
                    leftButton, rightButton, wheelButton, wheelStep, horizontalStep, 0, 0);
                if (key != 0 && showBadge && !privateMode)
                    DrawBadge(dc, new Badge { Label = DeskArt.KeyLabel(key), Anchor = DeskArt.KeyPosition(key), At = 0 }, .22);
            });
        }

        internal static BitmapSource RenderFrame(Action<DrawingContext> draw)
        {
            var visual = new DrawingVisual();
            using (DrawingContext dc = visual.RenderOpen())
                draw(dc);
            var bitmap = new RenderTargetBitmap(DrawingSize, DrawingSize, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            return bitmap;
        }

        internal BitmapSource RenderCurrentFrame()
        {
            return RenderFrame(OnRender);
        }
    }

    internal sealed class TypingCadence
    {
        internal const double TargetSeconds = 300;
        private double last = -1;
        private double elapsed;

        internal bool Record(double now)
        {
            if (last >= 0 && now - last < 40)
                elapsed += Math.Min(now - last, 3);
            else
                elapsed = 0;
            last = now;
            return elapsed >= TargetSeconds;
        }

        internal void Reset()
        {
            last = -1;
            elapsed = 0;
        }
    }
}
