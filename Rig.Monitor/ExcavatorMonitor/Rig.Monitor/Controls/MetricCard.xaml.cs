using System.Windows.Controls;
using System.Windows.Media;

namespace Rig.Monitor.Controls
{
    public partial class MetricCard : UserControl
    {
        public MetricCard()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 初始化仪表信息
        /// </summary>
        public void Init(string title, string unit)
        {
            TitleText.Text = title;
            UnitText.Text = unit;
        }

        /// <summary>
        /// 更新仪表数值
        /// </summary>
        public void SetValue(string value)
        {
            ValueText.Text = value;
        }

        /// <summary>
        /// 设置数值颜色
        /// </summary>
        public void SetValueColor(Brush color)
        {
            ValueText.Foreground = color;
        }

        /// <summary>
        /// 清除仪表数据
        /// </summary>
        public void Clear()
        {
            ValueText.Text = "--";
        }
    }
}