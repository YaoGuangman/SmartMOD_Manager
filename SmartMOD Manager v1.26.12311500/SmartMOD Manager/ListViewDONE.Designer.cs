namespace SmartMOD_Manager
{
    partial class ListViewDONE
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListViewDONE));
            this.listView2 = new System.Windows.Forms.ListView();
            this.listView2_ColumnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView2_ColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView2_ColumnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.iL_LargeDONE = new System.Windows.Forms.ImageList(this.components);
            this.iL_SmallDONE = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // listView2
            // 
            this.listView2.BackColor = System.Drawing.Color.White;
            this.listView2.BackgroundImageTiled = true;
            this.listView2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.listView2_ColumnHeader1,
            this.listView2_ColumnHeader2,
            this.listView2_ColumnHeader3});
            this.listView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView2.ForeColor = System.Drawing.Color.Black;
            this.listView2.FullRowSelect = true;
            this.listView2.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView2.LargeImageList = this.iL_LargeDONE;
            this.listView2.Location = new System.Drawing.Point(0, 0);
            this.listView2.MultiSelect = false;
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(834, 512);
            this.listView2.SmallImageList = this.iL_SmallDONE;
            this.listView2.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listView2.TabIndex = 1;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // listView2_ColumnHeader1
            // 
            this.listView2_ColumnHeader1.Text = "Name";
            this.listView2_ColumnHeader1.Width = 150;
            // 
            // listView2_ColumnHeader2
            // 
            this.listView2_ColumnHeader2.Text = "Path";
            this.listView2_ColumnHeader2.Width = 250;
            // 
            // listView2_ColumnHeader3
            // 
            this.listView2_ColumnHeader3.Text = "Size";
            this.listView2_ColumnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.listView2_ColumnHeader3.Width = 100;
            // 
            // iL_LargeDONE
            // 
            this.iL_LargeDONE.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("iL_LargeDONE.ImageStream")));
            this.iL_LargeDONE.TransparentColor = System.Drawing.Color.Transparent;
            this.iL_LargeDONE.Images.SetKeyName(0, "ICON (8).png");
            // 
            // iL_SmallDONE
            // 
            this.iL_SmallDONE.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("iL_SmallDONE.ImageStream")));
            this.iL_SmallDONE.TransparentColor = System.Drawing.Color.Transparent;
            this.iL_SmallDONE.Images.SetKeyName(0, "ICON (8).png");
            // 
            // ListViewDONE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 512);
            this.Controls.Add(this.listView2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ListViewDONE";
            this.Text = "游戏MOD库（已安装）";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ListViewDONE_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ListView listView2;
        private System.Windows.Forms.ColumnHeader listView2_ColumnHeader1;
        private System.Windows.Forms.ColumnHeader listView2_ColumnHeader2;
        private System.Windows.Forms.ColumnHeader listView2_ColumnHeader3;
        private System.Windows.Forms.ImageList iL_SmallDONE;
        private System.Windows.Forms.ImageList iL_LargeDONE;
    }
}