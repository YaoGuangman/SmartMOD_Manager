namespace SmartMOD_Manager
{
    partial class Information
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Information));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.button_right = new System.Windows.Forms.Button();
            this.button_left = new System.Windows.Forms.Button();
            this.pictureBox_PicInfo = new System.Windows.Forms.PictureBox();
            this.richTextBox_TXTInfo = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_PicInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.button_right);
            this.splitContainer1.Panel1.Controls.Add(this.button_left);
            this.splitContainer1.Panel1.Controls.Add(this.pictureBox_PicInfo);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.richTextBox_TXTInfo);
            this.splitContainer1.Size = new System.Drawing.Size(834, 512);
            this.splitContainer1.SplitterDistance = 336;
            this.splitContainer1.TabIndex = 0;
            // 
            // button_right
            // 
            this.button_right.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.button_right.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button_right.BackgroundImage")));
            this.button_right.FlatAppearance.BorderSize = 0;
            this.button_right.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.button_right.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this.button_right.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_right.Location = new System.Drawing.Point(774, 147);
            this.button_right.Name = "button_right";
            this.button_right.Size = new System.Drawing.Size(48, 48);
            this.button_right.TabIndex = 4;
            this.button_right.UseVisualStyleBackColor = true;
            this.button_right.Click += new System.EventHandler(this.button_right_Click);
            // 
            // button_left
            // 
            this.button_left.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.button_left.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button_left.BackgroundImage")));
            this.button_left.FlatAppearance.BorderSize = 0;
            this.button_left.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.button_left.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this.button_left.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_left.Location = new System.Drawing.Point(12, 147);
            this.button_left.Name = "button_left";
            this.button_left.Size = new System.Drawing.Size(48, 48);
            this.button_left.TabIndex = 3;
            this.button_left.UseVisualStyleBackColor = true;
            this.button_left.Click += new System.EventHandler(this.button_left_Click);
            // 
            // pictureBox_PicInfo
            // 
            this.pictureBox_PicInfo.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_PicInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox_PicInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox_PicInfo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_PicInfo.Image")));
            this.pictureBox_PicInfo.Location = new System.Drawing.Point(0, 0);
            this.pictureBox_PicInfo.Name = "pictureBox_PicInfo";
            this.pictureBox_PicInfo.Size = new System.Drawing.Size(834, 336);
            this.pictureBox_PicInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_PicInfo.TabIndex = 0;
            this.pictureBox_PicInfo.TabStop = false;
            // 
            // richTextBox_TXTInfo
            // 
            this.richTextBox_TXTInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox_TXTInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox_TXTInfo.Location = new System.Drawing.Point(0, 0);
            this.richTextBox_TXTInfo.Name = "richTextBox_TXTInfo";
            this.richTextBox_TXTInfo.Size = new System.Drawing.Size(834, 172);
            this.richTextBox_TXTInfo.TabIndex = 0;
            this.richTextBox_TXTInfo.Text = resources.GetString("richTextBox_TXTInfo.Text");
            // 
            // Information
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(834, 512);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Information";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "说明信息 Information";
            this.Load += new System.EventHandler(this.Manual_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_PicInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PictureBox pictureBox_PicInfo;
        private System.Windows.Forms.RichTextBox richTextBox_TXTInfo;
        private System.Windows.Forms.Button button_left;
        private System.Windows.Forms.Button button_right;
    }
}