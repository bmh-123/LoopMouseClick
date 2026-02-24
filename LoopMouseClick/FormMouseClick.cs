using LoopMouseClick.Common.Events.static写法;
using LoopMouseClick.Common.Services;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LoopMouseClick.Common.Events.static写法.LoopCounterEventManager;

namespace CollectionOfFunctionTests
{
    /// <summary>
    /// 鼠标点击程序界面
    /// </summary>
    public partial class FormMouseClick : Form
    {
        private MouseClickService _mouseClickService;
        private CancellationTokenSource? _cancellationTokenSource;
        
        public FormMouseClick()
        {
            InitializeComponent();
            _mouseClickService = new MouseClickService();
            // 订阅事件
            LoopCounterEventManager.OnLoopCounterInfo += UpdateSafeDoorStatus;
        }
        private void UpdateSafeDoorStatus()
        {
            this.TheCurrentNumberOfClicksExecuted.Text = LoopCounterEventManager.LoopCounter.ToString(); // 更新自己的变量
        }
        private async void btnStart_Click(object sender, EventArgs e)
        {
            // 验证输入
            if (!int.TryParse(txtClickCount.Text, out int clickCount) || clickCount <= 0)
            {
                MessageBox.Show("请输入有效的点击次数（必须大于0）！", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClickCount.Focus();
                return;
            }

            if (!int.TryParse(txtInterval.Text, out int intervalMs) || intervalMs < 0)
            {
                MessageBox.Show("请输入有效的间隔时长（必须大于等于0）！", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInterval.Focus();
                return;
            }

            // 禁用控件
            btnStart.Enabled = false;
            btnCancel.Enabled = true;
            txtClickCount.Enabled = false;
            txtInterval.Enabled = false;
            lblStatus.Text = $"准备执行：点击 {clickCount} 次，间隔 {intervalMs} 毫秒\n请将鼠标移动到目标位置...";
            lblStatus.ForeColor = System.Drawing.Color.Blue;

            // 创建取消令牌
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                // 等待一小段时间，让用户有时间移动鼠标
                await Task.Delay(1000, _cancellationTokenSource.Token);

                // 启动计时器
                Stopwatch stopwatch = Stopwatch.StartNew();
                
                lblStatus.Text = $"正在执行点击... \n开始执行的时间({DateTime.Now:HH:mm:ss})";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                // 执行点击
                await _mouseClickService.PerformClicksAsync(clickCount, intervalMs, _cancellationTokenSource.Token);

                // 停止计时器并计算耗时
                stopwatch.Stop();
                string elapsedTime = FormatElapsedTime(stopwatch.Elapsed);
                
                lblStatus.Text = $"执行完成！ 用时 ({elapsedTime})";
                lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
                MessageBox.Show($"点击完成！共执行 {clickCount} 次点击，用时 {elapsedTime}。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "操作已取消";
                lblStatus.ForeColor = System.Drawing.Color.Orange;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"执行出错：{ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"执行出错：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 恢复控件状态
                btnStart.Enabled = true;
                btnCancel.Enabled = false;
                txtClickCount.Enabled = true;
                txtInterval.Enabled = true;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
        }

        /// <summary>
        /// 格式化耗时显示（最小量级显示）
        /// </summary>
        private string FormatElapsedTime(TimeSpan elapsed)
        {
            if (elapsed.TotalMilliseconds < 1000)
            {
                return $"{elapsed.TotalMilliseconds:F2} 毫秒";
            }
            else if (elapsed.TotalSeconds < 60)
            {
                return $"{elapsed.TotalSeconds:F2} 秒";
            }
            else
            {
                int minutes = (int)elapsed.TotalMinutes;
                int seconds = elapsed.Seconds;
                int milliseconds = elapsed.Milliseconds;
                return $"{minutes} 分 {seconds}.{milliseconds:D3} 秒";
            }
        }

        private void FormMouseClick_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 取消订阅事件
            LoopCounterEventManager.OnLoopCounterInfo -= UpdateSafeDoorStatus;
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
        }
    }
}

