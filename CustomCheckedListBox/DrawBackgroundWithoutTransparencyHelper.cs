using System.Runtime.InteropServices;

namespace CustomCheckedListBoxCore
{
    internal class DrawBackgroundWithoutTransparencyHelper
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public Int32 Left, Top, Right, Bottom;

            public RECT(Int32 left, Int32 top, Int32 right, Int32 bottom)
            {
                Left = left;
                Top = top;
                Right = right;
                Bottom = bottom;
            }
        }

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetSysColorBrush(Int32 nIndex);
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern IntPtr CreateSolidBrush(Int32 color);
        [DllImport("user32.dll")]
        private static extern Int32 FillRect(IntPtr hdc, ref RECT rect, IntPtr hBrush);
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern Boolean DeleteObject(IntPtr hObject);

        public static void DrawBackground(Graphics graphics, Color backColor, Rectangle selectBounds)
        {
            //.. Here is the source code :
            //using var hdc = new DeviceContextHdcScope(e);
            //using var hbrush = new Gdi32.CreateBrushScope(backColor);
            //hdc.FillRectangle(textBounds, hbrush);
            //.. Here is the code of what is done :
            IntPtr hdc = graphics.GetHdc();
            IntPtr hbrush;
            if (backColor.IsSystemColor)
            {
                Int32 colorToOle = ColorTranslator.ToOle(backColor);
                Int32 nIndex = colorToOle & 0xFF;
                hbrush = GetSysColorBrush(nIndex);
            }
            else
            {
                Int32 colorToWin32 = ColorTranslator.ToWin32(backColor);
                hbrush = CreateSolidBrush(colorToWin32);
            }
            RECT rect = new RECT(selectBounds.Left, selectBounds.Top, selectBounds.Right, selectBounds.Bottom);
            _ = FillRect(hdc, ref rect, hbrush);
            DeleteObject(hbrush);
            graphics.ReleaseHdc(hdc);
        }
    }
}