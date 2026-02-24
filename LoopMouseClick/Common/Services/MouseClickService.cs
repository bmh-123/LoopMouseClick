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
        #region Windows API 声明
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);

        // 鼠标事件标志
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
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
                // 检查是否取消
                cancellationToken.ThrowIfCancellationRequested();

                // 执行鼠标点击（按下并释放）
                mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                await Task.Delay(10, cancellationToken); // 短暂延迟确保按下和释放事件被识别
                mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                
                // 触发事件，传入当前已执行的次数（从1开始计数，更符合用户理解）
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
                mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                Thread.Sleep(10); // 短暂延迟确保按下和释放事件被识别
                mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);

                // 如果不是最后一次点击，等待指定间隔
                if (i < clickCount - 1 && intervalMs > 0)
                {
                    Thread.Sleep(intervalMs);
                }
            }
        }
    }
}

