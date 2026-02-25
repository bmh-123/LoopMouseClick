using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LoopMouseClick.Common.Services
{
    /// <summary>
    /// 键盘输入服务类：提供键盘输入功能
    /// </summary>
    public class KeybdClickService
    {
        #region Windows API 声明，详情请看https://learn.microsoft.com/zh-cn/windows/win32/api/winuser/nf-winuser-keybd_event
        /// <summary>
        /// 键盘事件
        /// </summary>
        /// <param name="bVk"> virtual-key code</param>
        /// <param name="bScan">hardware scan code</param>
        /// <param name="dwFlags"> 设置0表示按下，2表示抬起</param>
        /// <param name="dwExtraInfo"> additional data associated with keystroke</param>
        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);
        //bvk为键值，例如回车13，bScan设置为0，dwFlags设置0表示按下，2表示抬起；dwExtraInfo也设置为0即可。
        //bVk - Virtual-Key 代码详情请看https://learn.microsoft.com/zh-cn/windows/win32/inputdev/virtual-key-codes
        #endregion

        /// <summary>
        /// 演示触发Ctrl+C组合键
        /// </summary>
        private static void event_Ctrl_C()
        {
            keybd_event((byte)Keys.ControlKey, 0, 0, 0);
            keybd_event((byte)Keys.C, 0, 0, 0);
            keybd_event((byte)Keys.ControlKey, 0, 2, 0);
            keybd_event((byte)Keys.C, 0, 2, 0);
        }

    }
}
