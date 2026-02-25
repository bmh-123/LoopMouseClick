using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using LoopMouseClick.Common.Events.static写法;

namespace LoopMouseClick.Common.Services
{
    /// <summary>
    /// 鼠标点击服务类：提供鼠标点击功能
    /// </summary>
    public class MouseClickService
    {
        #region Windows API 声明，详情请看https://learn.microsoft.com/zh-cn/windows/win32/api/winuser/nf-winuser-mouse_event

        /// <summary>
        /// 鼠标事件
        /// </summary>
        /// <param name="dwFlags">鼠标事件标志</param>
        /// <param name="dx">注意dx,dy参数，必须是绝对坐标（0,0）~（65535,65535）中的一点</param>
        /// <param name="dy">注意dx,dy参数，必须是绝对坐标（0,0）~（65535,65535）中的一点</param>
        /// <param name="dwData">滚动值(120一个单位)</param>
        /// <param name="dwExtraInfo">不支持该句柄改变 默认new UIntPtr(0)</param>
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        //使用举例：例如，如果按下并按住鼠标左键，则首次按下左键时设置 MOUSEEVENTF_LEFTDOWN，但对于后续动作则不设置。 同样，仅在首次释放按钮时设置 MOUSEEVENTF_LEFTUP。

        /// <summary>
        /// 鼠标操作标志位集合
        /// </summary>
        [Flags]
        enum MouseEventFlag : uint
        {
            /// <summary>
            /// 鼠标移动事件
            /// </summary>
            MOUSEEVENTF_MOVE = 0x0001,

            /// <summary>
            /// 鼠标左键点击事件 - 左侧按钮已关闭。
            /// </summary>
            MOUSEEVENTF_LEFTDOWN = 0x0002,
            /// <summary>
            /// 鼠标左键点击事件 - 左侧按钮已启动。
            /// </summary>
            MOUSEEVENTF_LEFTUP = 0x0004,
            MOUSEEVENTF_MIDDLEDOWN = 0x0020,
            MOUSEEVENTF_MIDDLEUP = 0x0040,
            MOUSEEVENTF_RIGHTDOWN = 0x0008,
            MOUSEEVENTF_RIGHTUP = 0x0010,

            MiddleDown = 0x0020,
            MiddleUp = 0x0040,
            XDown = 0x0080,
            XUp = 0x0100,
            Wheel = 0x0800,
            VirtualDesk = 0x4000,
            /// <summary>
            /// 设置鼠标坐标为绝对位置（dx,dy）,否则为距离最后一次事件触发的相对位置
            /// </summary>
            MOUSEEVENTF_ABSOLUTE = 0x8000
        }

        #endregion



        /// <summary>
        /// 在当前位置执行鼠标左键点击
        /// </summary>
        /// <param name="clickCount">点击次数</param>
        /// <param name="intervalMs">每次点击之间的间隔时长（毫秒）</param>
        /// <param name="cancellationToken">取消令牌</param>
        public async Task PerformClicksAsync(int clickCount, int intervalMs, CancellationToken cancellationToken = default)
        {
            if (clickCount <= 0)
            {
                throw new ArgumentException("点击次数必须大于0", nameof(clickCount));
            }

            if (intervalMs < 0)
            {
                throw new ArgumentException("间隔时长不能为负数", nameof(intervalMs));
            }

            for (int i = 0; i < clickCount; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 执行鼠标点击（按下并释放）
                mouse_event((uint)MouseEventFlag.MOUSEEVENTF_LEFTDOWN, 0, 0, 0, new UIntPtr(0));
                await Task.Delay(10, cancellationToken);
                mouse_event((uint)MouseEventFlag.MOUSEEVENTF_LEFTUP, 0, 0, 0, new UIntPtr(0));

                // 触发事件，传入当前已执行的次数（从1开始计数）
                LoopCounterEventManager.LoopCounterInfo(i + 1);

                // 如果不是最后一次点击，等待指定间隔
                if (i < clickCount - 1 && intervalMs > 0)
                {
                    await Task.Delay(intervalMs, cancellationToken);
                }
            }
        }

        /// <summary>
        /// 同步版本的鼠标点击（用于不需要异步的场景）
        /// </summary>
        /// <param name="clickCount">点击次数</param>
        /// <param name="intervalMs">每次点击之间的间隔时长（毫秒）</param>
        public void PerformClicks(int clickCount, int intervalMs)
        {
            if (clickCount <= 0)
            {
                throw new ArgumentException("点击次数必须大于0", nameof(clickCount));
            }

            if (intervalMs < 0)
            {
                throw new ArgumentException("间隔时长不能为负数", nameof(intervalMs));
            }

            for (int i = 0; i < clickCount; i++)
            {
                // 执行鼠标点击（按下并释放）
                mouse_event((uint)MouseEventFlag.MOUSEEVENTF_LEFTDOWN, 0, 0, 0, new UIntPtr(0));
                Thread.Sleep(10);
                mouse_event((uint)MouseEventFlag.MOUSEEVENTF_LEFTUP, 0, 0, 0, new UIntPtr(0));

                // 如果不是最后一次点击，等待指定间隔
                if (i < clickCount - 1 && intervalMs > 0)
                {
                    Thread.Sleep(intervalMs);
                }
            }
        }
    }
}

