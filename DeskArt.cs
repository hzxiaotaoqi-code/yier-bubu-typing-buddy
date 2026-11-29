using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace BearDesk
{
    internal static class DeskArt
    {
        private const ushort LeftPrivateKey = 0x46;
        private const ushort RightPrivateKey = 0x4a;
        private static readonly SolidColorBrush Ink = Brush(91, 53, 45);
        private static readonly SolidColorBrush DeskSide = Brush(218, 164, 128);
        private static readonly SolidColorBrush DeskTop = Brush(242, 206, 165);
        private static readonly SolidColorBrush DeskShine = Brush(253, 226, 197);
        private static readonly SolidColorBrush Board = Brush(253, 239, 219);
        private static readonly SolidColorBrush BoardSide = Brush(224, 192, 155);
        private static readonly SolidColorBrush Tile = Brush(255, 249, 239);
        private static readonly SolidColorBrush TileSide = Brush(226, 196, 166);
        private static readonly SolidColorBrush Accent = Brush(249, 221, 206);
        private static readonly SolidColorBrush AccentSide = Brush(226, 175, 156);
        private static readonly SolidColorBrush Glow = Brush(255, 192, 140);
        private static readonly SolidColorBrush GlowEdge = Brush(212, 120, 84);
        private static readonly SolidColorBrush Legend = Brush(134, 96, 78);
        private static readonly SolidColorBrush MouseBase = Brush(239, 159, 164);
        private static readonly SolidColorBrush MouseButton = Brush(251, 190, 192);
        private static readonly SolidColorBrush MousePressed = Brush(224, 133, 146);
        private static readonly SolidColorBrush MouseWheel = Brush(174, 101, 114);
        private static readonly Pen DeskPen = Stroke(Ink, 2.8);
        private static readonly Pen ShinePen = Stroke(DeskShine, 1.8);
        private static readonly Pen BoardPen = Stroke(Ink, 2);
        private static readonly Pen TilePen = Stroke(TileSide, .8);
        private static readonly Pen AccentPen = Stroke(AccentSide, .8);
        private static readonly Pen GlowPen = Stroke(GlowEdge, 1.1);
        private static readonly Pen MousePen = Stroke(Ink, 2.1);
        private static readonly Pen MouseDetailPen = Stroke(MouseWheel, 1.15);
        private static readonly Typeface KeyTypeface = new Typeface("Segoe UI");

        private static readonly Geometry LowerKnob = Path("M-18,0 C-18,-12 -11,-18 0,-18 C11,-18 18,-12 18,0 C18,13 13,20 0,20 C-13,20 -18,13 -18,0 Z");
        private static readonly Geometry LeftButton = Path("M-16,-1 C-16,-11 -9,-16 -1,-16 L-1,-1 Q-8,1 -16,-1 Z");
        private static readonly Geometry RightButton = Path("M16,-1 C16,-11 9,-16 1,-16 L1,-1 Q8,1 16,-1 Z");
        private static readonly KeyCap[] Keys = CreateKeys();
        private static readonly Dictionary<ushort, KeyCap> KeyLookup = LookupKeys();
        private static readonly DrawingGroup Desk = MakeDesk();
        private static readonly DrawingGroup KeyboardFrame = MakeKeyboardFrame();
        private static readonly DrawingGroup KeyboardIdle = MakeKeyboardIdle();

        private sealed class KeyCap
        {
            internal readonly ushort Code;
            internal readonly string Label;
            internal readonly Rect Bounds;
            internal readonly bool IsAccent;
            internal readonly FormattedText Glyph;
            internal DrawingGroup Idle;

            internal KeyCap(ushort code, string label, Rect bounds, bool accent)
            {
                Code = code;
                Label = label;
                Bounds = bounds;
                IsAccent = accent;
                double size = label.Length > 2 ? 3.4 : 4.35;
                Glyph = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    KeyTypeface, size, Legend, 1);
            }
        }

        internal static void DrawDesk(DrawingContext dc)
        {
            dc.DrawDrawing(Desk);
        }

        internal static void DrawKeyboard(DrawingContext dc, ushort leftKey, double leftPress,
            ushort rightKey, double rightPress, bool privateMode)
        {
            if (leftPress <= .01 && rightPress <= .01)
            {
                dc.DrawDrawing(KeyboardIdle);
                return;
            }
            if (privateMode)
            {
                dc.DrawDrawing(KeyboardIdle);
                DrawPrivatePulse(dc, 101, leftPress);
                DrawPrivatePulse(dc, 207, rightPress);
                return;
            }
            KeyCap first = FindKey(leftKey);
            KeyCap second = FindKey(rightKey);
            dc.DrawDrawing(KeyboardFrame);
            foreach (KeyCap key in Keys)
            {
                double press = key == first ? leftPress : 0;
                if (key == second)
                    press = Math.Max(press, rightPress);
                if (press > .01)
                    DrawCap(dc, key, press);
                else
                    dc.DrawDrawing(key.Idle);
            }
            if (first == null)
                DrawPrivatePulse(dc, 101, leftPress);
            if (second == null)
                DrawPrivatePulse(dc, 207, rightPress);
        }

        private static void DrawPrivatePulse(DrawingContext dc, double x, double pressure)
        {
            if (pressure <= .01)
                return;
            dc.PushOpacity(.70 * Clamp(pressure, 0, 1));
            dc.DrawRoundedRectangle(Glow, null, new Rect(x - 37, 324, 74, 2.2), 1.1, 1.1);
            dc.Pop();
        }

        internal static Point KeyPosition(ushort key)
        {
            KeyCap cap = FindKey(key);
            if (cap == null)
                return new Point(245, 269);
            Rect bounds = cap.Bounds;
            return new Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
        }

        internal static bool HasKey(ushort key)
        {
            return FindKey(key) != null;
        }

        internal static Point PrivateKeyPosition(bool right)
        {
            return KeyPosition(right ? RightPrivateKey : LeftPrivateKey);
        }

        internal static string KeyLabel(ushort key)
        {
            if (key >= 0x41 && key <= 0x5a)
                return ((char)key).ToString();
            if (key >= 0x30 && key <= 0x39)
                return ((char)key).ToString();
            if (key >= 0x60 && key <= 0x69)
                return "小键盘 " + (key - 0x60);
            if (key >= 0x70 && key <= 0x87)
                return "F" + (key - 0x6f);
            switch (key)
            {
                case 0: return "";
                case 0x20: return "空格";
                case 0x0d: return "回车";
                case 0x10d: return "小键盘回车";
                case 0x08: return "退格";
                case 0x09: return "Tab";
                case 0x13: return "Pause";
                case 0x14: return "大写锁定";
                case 0x1b: return "Esc";
                case 0x21: return "Page Up";
                case 0x22: return "Page Down";
                case 0x23: return "End";
                case 0x24: return "Home";
                case 0x2c: return "截图";
                case 0x2d: return "Insert";
                case 0x2e: return "Delete";
                case 0x5b:
                case 0x5c: return "Win";
                case 0x5d: return "菜单";
                case 0x6a: return "小键盘 ×";
                case 0x6b: return "小键盘 +";
                case 0x6d: return "小键盘 −";
                case 0x6e: return "小键盘 .";
                case 0x6f: return "小键盘 ÷";
                case 0x90: return "数字锁定";
                case 0x91: return "Scroll Lock";
                case 0xa0:
                case 0xa1: return "Shift";
                case 0xa2:
                case 0xa3: return "Ctrl";
                case 0xa4:
                case 0xa5: return "Alt";
                case 0xad: return "静音";
                case 0xae: return "音量 −";
                case 0xaf: return "音量 +";
                default:
                    KeyCap cap;
                    return KeyLookup.TryGetValue(key, out cap) ? cap.Label : "按键";
            }
        }

        internal static Point MousePosition(double x, double y)
        {
            return new Point(299 + Clamp(x, -1, 1) * 10.5, 303 + Clamp(y, -1, 1) * 7.5);
        }

        internal static void DrawMouse(DrawingContext dc, Point position, double left, double right,
            double middle, double wheel, double horizontalWheel)
        {
            dc.PushTransform(new TranslateTransform(position.X, position.Y));
            dc.PushTransform(new RotateTransform(-11));
            dc.DrawGeometry(MouseBase, MousePen, LowerKnob);
            DrawMouseButton(dc, LeftButton, left);
            DrawMouseButton(dc, RightButton, right);
            dc.DrawLine(MouseDetailPen, new Point(0, -17), new Point(0, -1));
            double wheelX = Clamp(horizontalWheel, -1, 1) * 1.8;
            double wheelY = -10 + Clamp(wheel, -1, 1) * 2.1 + Clamp(middle, 0, 1) * 1.1;
            dc.DrawRoundedRectangle(middle > .12 ? Ink : MouseWheel, null,
                new Rect(wheelX - 2.35, wheelY - 4.15, 4.7, 8.3), 2.3, 2.3);
            dc.DrawLine(ShinePen, new Point(wheelX - .9, wheelY - .1), new Point(wheelX + .9, wheelY - .1));
            dc.DrawLine(MouseDetailPen, new Point(-13.5, 2), new Point(13.5, 2));
            dc.Pop();
            dc.Pop();
        }

        private static void DrawMouseButton(DrawingContext dc, Geometry geometry, double pressure)
        {
            dc.PushTransform(new TranslateTransform(0, 1.2 * Clamp(pressure, 0, 1)));
            dc.DrawGeometry(pressure > .09 ? MousePressed : MouseButton, null, geometry);
            dc.Pop();
        }

        private static DrawingGroup MakeDesk()
        {
            var drawing = new DrawingGroup();
            using (DrawingContext dc = drawing.Open())
            {
                dc.DrawRoundedRectangle(DeskSide, DeskPen, new Rect(13, 286, 326, 59), 25, 25);
                dc.DrawRoundedRectangle(DeskTop, DeskPen, new Rect(13, 274, 326, 59), 25, 25);
                dc.DrawGeometry(null, ShinePen,
                    Path("M27,300 Q28,282 48,281 M306,281 Q322,282 326,294"));
            }
            drawing.Freeze();
            return drawing;
        }

        private static DrawingGroup MakeKeyboardFrame()
        {
            var drawing = new DrawingGroup();
            using (DrawingContext dc = drawing.Open())
            {
                dc.DrawRoundedRectangle(BoardSide, BoardPen, new Rect(44, 266, 220, 61.5), 8, 8);
                dc.DrawRoundedRectangle(Board, BoardPen, new Rect(44, 263, 220, 61.5), 8, 8);
            }
            drawing.Freeze();
            return drawing;
        }

        private static DrawingGroup MakeKeyboardIdle()
        {
            var drawing = new DrawingGroup();
            using (DrawingContext dc = drawing.Open())
            {
                dc.DrawDrawing(KeyboardFrame);
                foreach (KeyCap cap in Keys)
                {
                    cap.Idle = new DrawingGroup();
                    using (DrawingContext keyDrawing = cap.Idle.Open())
                        DrawCap(keyDrawing, cap, 0);
                    cap.Idle.Freeze();
                    dc.DrawDrawing(cap.Idle);
                }
            }
            drawing.Freeze();
            return drawing;
        }

        private static void DrawCap(DrawingContext dc, KeyCap cap, double pressure)
        {
            Rect bounds = cap.Bounds;
            bool pressed = pressure > .01;
            Rect baseRect = bounds;
            baseRect.Offset(0, 1.8);
            dc.DrawRoundedRectangle(cap.IsAccent ? AccentSide : TileSide, null, baseRect, 1.65, 1.65);
            double sink = Clamp(pressure, 0, 1) * 1.5;
            bounds.Offset(0, sink);
            dc.DrawRoundedRectangle(pressed ? Glow : cap.IsAccent ? Accent : Tile,
                pressed ? GlowPen : cap.IsAccent ? AccentPen : TilePen, bounds, 1.65, 1.65);
            dc.DrawText(cap.Glyph, new Point(bounds.X + (bounds.Width - cap.Glyph.Width) / 2,
                bounds.Y + (bounds.Height - cap.Glyph.Height) / 2));
        }

        private static KeyCap FindKey(ushort key)
        {
            KeyCap cap;
            return KeyLookup.TryGetValue(key, out cap) ? cap : null;
        }

        private static Dictionary<ushort, KeyCap> LookupKeys()
        {
            var lookup = new Dictionary<ushort, KeyCap>();
            foreach (KeyCap key in Keys)
                lookup.Add(key.Code, key);
            return lookup;
        }

        private static KeyCap[] CreateKeys()
        {
            var keys = new List<KeyCap>();
            var functionKeys = new ushort[13];
            var functionNames = new string[13];
            functionKeys[0] = 0x1b;
            functionNames[0] = "Esc";
            for (int i = 1; i < functionKeys.Length; i++)
            {
                functionKeys[i] = (ushort)(0x6f + i);
                functionNames[i] = "F" + i;
            }
            AddRow(keys, 267.8, 6, functionKeys, functionNames, new[] { 1.4, 1d, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 });
            AddRow(keys, 276, 7.5, new ushort[] { 0xc0, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37,
                0x38, 0x39, 0x30, 0xbd, 0xbb, 0x08 },
                new[] { "`", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-", "=", "⌫" },
                new[] { 1d, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1.85 });
            AddRow(keys, 285.7, 7.5, new ushort[] { 0x09, 0x51, 0x57, 0x45, 0x52, 0x54, 0x59, 0x55, 0x49,
                0x4f, 0x50, 0xdb, 0xdd, 0xdc },
                new[] { "Tab", "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P", "[", "]", "\\" },
                new[] { 1.45, 1d, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1.40 });
            AddRow(keys, 295.4, 7.5, new ushort[] { 0x14, 0x41, 0x53, 0x44, 0x46, 0x47, 0x48, 0x4a, 0x4b,
                0x4c, 0xba, 0xde, 0x0d },
                new[] { "Caps", "A", "S", "D", "F", "G", "H", "J", "K", "L", ";", "'", "Enter" },
                new[] { 1.8, 1d, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 2.05 });
            AddRow(keys, 305.1, 7.5, new ushort[] { 0xa0, 0x5a, 0x58, 0x43, 0x56, 0x42, 0x4e, 0x4d,
                0xbc, 0xbe, 0xbf, 0xa1, 0x26 },
                new[] { "Shift", "Z", "X", "C", "V", "B", "N", "M", ",", ".", "/", "Shift", "↑" },
                new[] { 2.25, 1d, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1.60, 1 });
            AddRow(keys, 314.8, 5.9, new ushort[] { 0xa2, 0x5b, 0xa4, 0x20, 0xa5, 0xa3, 0x25, 0x28, 0x27 },
                new[] { "Ctrl", "Win", "Alt", "—", "Alt", "Ctrl", "←", "↓", "→" },
                new[] { 1.25, 1.25, 1.25, 5.45, 1.25, 1.25, 1d, 1, 1 });
            return keys.ToArray();
        }

        private static void AddRow(List<KeyCap> keys, double y, double height, ushort[] codes,
            string[] labels, double[] sizes)
        {
            double units = 0;
            foreach (double size in sizes)
                units += size;
            const double gap = 1.55;
            double unit = (206 - gap * (codes.Length - 1)) / units;
            double x = 51;
            for (int i = 0; i < codes.Length; i++)
            {
                ushort code = codes[i];
                double width = sizes[i] * unit;
                bool accent = code == 0x1b || code == 0x0d || code == 0x20 || (code >= 0x25 && code <= 0x28);
                keys.Add(new KeyCap(code, labels[i], new Rect(x, y, width, height), accent));
                x += width + gap;
            }
        }

        private static SolidColorBrush Brush(byte red, byte green, byte blue)
        {
            var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
            brush.Freeze();
            return brush;
        }

        private static Pen Stroke(Brush brush, double width)
        {
            var pen = new Pen(brush, width);
            pen.StartLineCap = pen.EndLineCap = PenLineCap.Round;
            pen.Freeze();
            return pen;
        }

        private static Geometry Path(string data)
        {
            Geometry geometry = Geometry.Parse(data);
            geometry.Freeze();
            return geometry;
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}
