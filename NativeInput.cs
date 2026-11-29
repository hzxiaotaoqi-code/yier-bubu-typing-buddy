using System;
using System.Runtime.InteropServices;

namespace BearDesk
{
    internal struct InputSignal
    {
        internal bool KeyDown;
        internal ushort Key;
        internal bool Mouse;
        internal int X, Y, ButtonsDown, ButtonsUp, Wheel, HorizontalWheel;
    }

    internal static class NativeInput
    {
        internal const int RawInputMessage = 0x00ff;
        internal const int ReopenMessage = 0x8001;
        internal const int DisplayChangeMessage = 0x007e;
        private const uint InputSink = 0x00000100;
        private const uint Remove = 0x00000001;
        private const uint ReadInput = 0x10000003;
        private static readonly uint HeaderSize = (uint)Marshal.SizeOf(typeof(InputHeader));

        [StructLayout(LayoutKind.Sequential)]
        private struct InputDevice
        {
            internal ushort UsagePage, Usage;
            internal uint Flags;
            internal IntPtr Window;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct InputHeader
        {
            internal uint Type, Size;
            internal IntPtr Device, Parameter;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct ScreenPoint
        {
            internal int X, Y;
        }

        private static IntPtr absoluteMouse;
        private static bool hasAbsolutePosition;
        private static int absoluteX, absoluteY;

        internal static bool Listen(IntPtr window, bool enable)
        {
            hasAbsolutePosition = false;
            absoluteMouse = IntPtr.Zero;
            absoluteX = absoluteY = 0;
            uint flags = enable ? InputSink : Remove;
            IntPtr target = enable ? window : IntPtr.Zero;
            var devices = new[]
            {
                new InputDevice { UsagePage = 1, Usage = 6, Flags = flags, Window = target },
                new InputDevice { UsagePage = 1, Usage = 2, Flags = flags, Window = target }
            };
            return RegisterRawInputDevices(devices, (uint)devices.Length, (uint)Marshal.SizeOf(typeof(InputDevice)));
        }

        internal static unsafe bool ReadActivity(IntPtr message, bool revealKey, out InputSignal signal)
        {
            signal = new InputSignal();
            const int packetCapacity = 64;
            byte* packet = stackalloc byte[packetCapacity];
            uint size = packetCapacity;
            try
            {
                uint read = GetRawInputData(message, ReadInput, packet, ref size, HeaderSize);
                if (read > packetCapacity || read < HeaderSize)
                    return false;

                byte* data = packet + HeaderSize;
                uint deviceType = *(uint*)packet;
                if (deviceType == 1 && read >= HeaderSize + 8)
                {
                    ushort flags = *(ushort*)(data + 2);
                    ushort scan = *(ushort*)data;
                    bool extended = (flags & 2) != 0;
                    if ((flags & 1) != 0 || (extended && (scan == 0x2a || scan == 0x36)))
                        return false;
                    if (revealKey)
                    {
                        ushort key = *(ushort*)(data + 6);
                        if (key == 0xff || key == 0)
                            return false;
                        signal.Key = KeySide(key, scan, extended);
                    }
                    signal.KeyDown = true;
                    return true;
                }

                if (deviceType != 0 || read < HeaderSize + 20)
                    return false;

                ushort mouseFlags = *(ushort*)data;
                ushort buttons = *(ushort*)(data + 4);
                for (int button = 0; button < 5; button++)
                {
                    int down = 1 << (button * 2);
                    if ((buttons & down) != 0)
                        signal.ButtonsDown |= 1 << button;
                    if ((buttons & (down << 1)) != 0)
                        signal.ButtonsUp |= 1 << button;
                }
                short scroll = *(short*)(data + 6);
                if ((buttons & 0x0400) != 0)
                    signal.Wheel = scroll;
                if ((buttons & 0x0800) != 0)
                    signal.HorizontalWheel = scroll;

                int x = *(int*)(data + 12);
                int y = *(int*)(data + 16);
                if ((mouseFlags & 1) == 0)
                {
                    signal.X = x;
                    signal.Y = y;
                }
                else
                {
                    IntPtr device = ((InputHeader*)packet)->Device;
                    if (hasAbsolutePosition && device == absoluteMouse)
                    {
                        bool virtualDesktop = (mouseFlags & 2) != 0;
                        int width = GetSystemMetrics(virtualDesktop ? 78 : 0);
                        int height = GetSystemMetrics(virtualDesktop ? 79 : 1);
                        signal.X = (int)Math.Round((x - absoluteX) * (width / 65535.0));
                        signal.Y = (int)Math.Round((y - absoluteY) * (height / 65535.0));
                    }
                    absoluteMouse = device;
                    hasAbsolutePosition = true;
                    absoluteX = x;
                    absoluteY = y;
                }
                signal.Mouse = signal.X != 0 || signal.Y != 0
                    || signal.ButtonsDown != 0 || signal.ButtonsUp != 0
                    || signal.Wheel != 0 || signal.HorizontalWheel != 0;
                return signal.Mouse;
            }
            finally
            {
                for (int index = 0; index < packetCapacity; index++)
                    packet[index] = 0;
            }
        }

        private static ushort KeySide(ushort key, ushort scan, bool extended)
        {
            switch (key)
            {
                case 0x10: return (ushort)(scan == 0x36 ? 0xa1 : 0xa0);
                case 0x11: return (ushort)(extended ? 0xa3 : 0xa2);
                case 0x12: return (ushort)(extended ? 0xa5 : 0xa4);
                case 0x0d: return (ushort)(extended ? 0x10d : 0x0d);
                default: return key;
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterRawInputDevices(InputDevice[] devices, uint count, uint structureSize);

        [DllImport("user32.dll")]
        private static extern unsafe uint GetRawInputData(IntPtr message, uint command, byte* data, ref uint size, uint headerSize);

        [DllImport("user32.dll")]
        internal static extern bool GetCursorPos(out ScreenPoint point);

        [DllImport("user32.dll")]
        internal static extern short GetAsyncKeyState(int key);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int index);

        [DllImport("user32.dll")]
        internal static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern IntPtr FindWindow(string className, string title);

        [DllImport("user32.dll")]
        internal static extern bool PostMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    }
}
