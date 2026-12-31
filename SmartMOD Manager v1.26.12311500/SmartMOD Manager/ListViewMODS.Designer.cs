namespace SmartMOD_Manager
{
    partial class ListViewMODS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListViewMODS));
            this.listView1 = new System.Windows.Forms.ListView();
            this.listView1_ColumnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView1_ColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView1_ColumnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.iL_LargeMODS = new System.Windows.Forms.ImageList(this.components);
            this.iL_SmallMODS = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.AllowDrop = true;
            this.listView1.BackColor = System.Drawing.Color.White;
            this.listView1.BackgroundImageTiled = true;
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.listView1_ColumnHeader1,
            this.listView1_ColumnHeader2,
            this.listView1_ColumnHeader3});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listView1.ForeColor = System.Drawing.Color.Black;
            this.listView1.FullRowSelect = true;
            this.listView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView1.LargeImageList = this.iL_LargeMODS;
            this.listView1.Location = new System.Drawing.Point(0, 0);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(834, 512);
            this.listView1.SmallImageList = this.iL_SmallMODS;
            this.listView1.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // listView1_ColumnHeader1
            // 
            this.listView1_ColumnHeader1.Text = "Name";
            this.listView1_ColumnHeader1.Width = 150;
            // 
            // listView1_ColumnHeader2
            // 
            this.listView1_ColumnHeader2.Text = "Path";
            this.listView1_ColumnHeader2.Width = 250;
            // 
            // listView1_ColumnHeader3
            // 
            this.listView1_ColumnHeader3.Text = "Size";
            this.listView1_ColumnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.listView1_ColumnHeader3.Width = 100;
            // 
            // iL_LargeMODS
            // 
            this.iL_LargeMODS.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("iL_LargeMODS.ImageStream")));
            this.iL_LargeMODS.TransparentColor = System.Drawing.Color.Transparent;
            this.iL_LargeMODS.Images.SetKeyName(0, "ICON (9).png");
            // 
            // iL_SmallMODS
            // 
            this.iL_SmallMODS.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("iL_SmallMODS.ImageStream")));
            this.iL_SmallMODS.TransparentColor = System.Drawing.Color.Transparent;
            this.iL_SmallMODS.Images.SetKeyName(0, "ICON (9).png");
            // 
            // ListViewMODS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 512);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ListViewMODS";
            this.Text = "游戏MOD库（未安装）";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ListViewMODS_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ColumnHeader listView1_ColumnHeader1;
        private System.Windows.Forms.ColumnHeader listView1_ColumnHeader2;
        private System.Windows.Forms.ColumnHeader listView1_ColumnHeader3;
        public System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ImageList iL_SmallMODS;
        private System.Windows.Forms.ImageList iL_LargeMODS;
    }
}