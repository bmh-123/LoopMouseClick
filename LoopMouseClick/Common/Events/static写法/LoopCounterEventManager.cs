using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopMouseClick.Common.Events.static写法
{
    class LoopCounterEventManager
    {
        /// <summary>
        /// 定义一个委托
        /// </summary>
        /// <param name="IntoMaterialsInfoHandler"></param>
        /// <returns></returns>
        public delegate void LoopCounterInfoHandler();
        public static int LoopCounter =0;

        /// <summary> 
        /// 事件声明 后跟+=调用的函数签名 -=注销的函数签名 
        /// </summary>       
        public static event LoopCounterInfoHandler OnLoopCounterInfo;//表示当事件被触发时，有订阅该事件的订阅者都会开始执行。

        /// <summary>
        /// 触发事件的方法
        /// </summary>
        /// <param name="lLoopCounter">当前循环计数</param>
        /// <returns></returns>
        public static int LoopCounterInfo(int lLoopCounter)//发布者 发布事件
        {
            LoopCounter = lLoopCounter;
            
            // 触发事件（需要在UI线程上执行）
            if (OnLoopCounterInfo != null)
            {
                if (Application.OpenForms.Count > 0)
                {
                    Application.OpenForms[0].Invoke(() =>
                    {
                        OnLoopCounterInfo?.Invoke();
                    });
                }
                else
                {
                    // 如果没有打开的窗体，直接调用
                    OnLoopCounterInfo?.Invoke();
                }
            }
            return LoopCounter;
        }
    }
}
