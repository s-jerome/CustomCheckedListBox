using System.Runtime.InteropServices;
using System.Text;

namespace CustomCheckedListBoxCore
{
    internal class GetItemTextHelper
    {
        internal const Int32 LB_ERR = -1;

        /// <summary>Gets a string from a list box.</summary>
		/// <returns>The return value is the length of the string, in **TCHAR**s, excluding the terminating null character. If *wParam* does not specify a valid index, the return value is LB\_ERR.</returns>
		/// <remarks>If the list box has an owner-drawn style but not the [**LBS\_HASSTRINGS**](list-box-styles.md) style, the buffer pointed to by the *lParam* parameter receives the value associated with the item (the item data).</remarks>
		internal const UInt32 LB_GETTEXT = 393U;

        /// <summary>Gets the length of a string in a list box.</summary>
        /// <returns>
        /// <para>The return value is the length of the string, in **TCHAR**s, excluding the terminating null character. Under certain conditions, this value may actually be greater than the length of the text. For more information, see the following Remarks section. If the *wParam* parameter does not specify a valid index, the return value is LB\_ERR.</para>
        /// </returns>
        /// <remarks>
        /// <para>Under certain conditions, the return value is larger than the actual length of the text. This occurs with certain mixtures of ANSI and Unicode, and is due to the operating system allowing for the possible existence of double-byte character set (DBCS) characters within the text. The return value, however, will always be at least as large as the actual length of the text; you can thus always use it to guide buffer allocation. This behavior can occur when an application uses both ANSI functions and common dialogs, which use Unicode. To obtain the exact length of the text, use the [**WM\_GETTEXT**](/windows/desktop/winmsg/wm-gettext), [**LB\_GETTEXT**](lb-gettext.md), or [**CB\_GETLBTEXT**](cb-getlbtext.md) messages, or the [**GetWindowText**](/windows/desktop/api/winuser/nf-winuser-getwindowtexta) function. If the list box has an owner-drawn style, but not the [**LBS\_HASSTRINGS**](list-box-styles.md) style, the return value is always the size, in bytes, of a **DWORD**.</para>
        /// <para><see href="https://learn.microsoft.com/windows/win32/Controls/lb-gettextlen#">Read more on docs.microsoft.com</see>.</para>
        /// </remarks>
        internal const UInt32 LB_GETTEXTLEN = 394U;

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr SendMessageW(IntPtr hWnd, Int32 Msg, IntPtr wParam = default, IntPtr lParam = default);

        [DllImport("user32.dll")]
        private static extern Int32 SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        private static extern Int32 SendMessage(IntPtr hWnd, UInt32 Msg, Int32 wParam, StringBuilder lParam);

        public static Func<IntPtr, Int32, String> GetItemText => EquivalentGetItemText;

        /// <summary>
        ///  Get the text stored by the native control for the specified list item.
        /// </summary>
        private static String EquivalentGetItemText(IntPtr handle, Int32 index)
        {
            //.. Equivalent of the function in the .NET Core source code, without the unsafe part.

            Int32 maxLength = SendMessage(handle, LB_GETTEXTLEN, (IntPtr)index, IntPtr.Zero);
            if (maxLength == LB_ERR)
            {
                return String.Empty;
            }
            StringBuilder sb = new StringBuilder(maxLength + 1);
            Int32 actualLength = SendMessage(handle, LB_GETTEXT, index, sb);
            if (actualLength == LB_ERR)
            {
                return String.Empty;
            }
            String result = sb.ToString();
            return result;
        }

#if false
        //.. Original function from the .NET Core source code

        /// <summary>
        ///  Get the text stored by the native control for the specified list item.
        /// </summary>
        internal unsafe string NativeGetItemText(int index)
        {
            int maxLength = PARAM.ToInt(SendMessageW(this, (WM)LB.GETTEXTLEN, (IntPtr)index));
            if (maxLength == LB_ERR)
            {
                return string.Empty;
            }

            char[] text = ArrayPool<char>.Shared.Rent(maxLength + 1);
            string result;
            fixed (char* pText = text)
            {
                int actualLength = PARAM.ToInt(SendMessageW(this, (WM)LB.GETTEXT, (IntPtr)index, (IntPtr)pText));
                Debug.Assert(actualLength != LB_ERR, "Should have validated the index above");
                if (actualLength == LB_ERR)
                {
                    return string.Empty;
                }

                result = new string(pText, 0, Math.Min(maxLength, actualLength));
            }

            ArrayPool<char>.Shared.Return(text);
            return result;
        }
#endif

#if false
        /// <summary>
        ///  Get the text stored by the native control for the specified list item.
        /// </summary>
        private static unsafe string NativeGetItemText(IntPtr handle, int index)
        {
            //.. Based on the .NET Core source code, with just a few changes.
            //.. It's unsafe so need to active unsafe code in the project settings.

            int maxLength = (int)(SendMessageW(handle, (int)LB_GETTEXTLEN, (IntPtr)index));
            if (maxLength == LB_ERR)
            {
                return string.Empty;
            }

            char[] text = ArrayPool<char>.Shared.Rent(maxLength + 1);
            string result;
            fixed (char* pText = text)
            {
                int actualLength = (int)(SendMessageW(handle, (int)LB_GETTEXT, (IntPtr)index, (IntPtr)pText));
                Debug.Assert(actualLength != LB_ERR, "Should have validated the index above");
                if (actualLength == LB_ERR)
                {
                    return string.Empty;
                }

                result = new string(pText, 0, Math.Min(maxLength, actualLength));
            }

            ArrayPool<char>.Shared.Return(text);
            return result;
        }
#endif
    }
}