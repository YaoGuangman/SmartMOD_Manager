using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMOD_Manager
{
    public partial class ListViewMODS : Form
    {
        /// <summary>
        /// 构造函数，设置排序
        /// </summary>
        public ListViewMODS()
        {
            InitializeComponent();

            //listView数据行按照递增排序【按时间戳排序MOD安装顺序为递增】
            listView1.Sorting = SortOrder.Ascending;
        }

        /// <summary>
        /// 隐藏窗口替代关闭（防止因关闭而引发异常）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ListViewMODS_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }
    }
}
