namespace project_Solo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_start = new PictureBox();
            btn_shop = new PictureBox();
            btn_setting = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)btn_start).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_shop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_setting).BeginInit();
            SuspendLayout();
            // 
            // btn_start
            // 
            btn_start.BackColor = Color.Transparent;
            btn_start.Image = (Image)resources.GetObject("btn_start.Image");
            btn_start.Location = new Point(184, 527);
            btn_start.Name = "btn_start";
            btn_start.Size = new Size(158, 86);
            btn_start.SizeMode = PictureBoxSizeMode.StretchImage;
            btn_start.TabIndex = 3;
            btn_start.TabStop = false;
            btn_start.Click += btn_start_Click;
            btn_start.MouseEnter += btn_start_MouseEnter;
            btn_start.MouseLeave += btn_start_MouseLeave;
            // 
            // btn_shop
            // 
            btn_shop.BackColor = Color.Transparent;
            btn_shop.BackgroundImage = (Image)resources.GetObject("btn_shop.BackgroundImage");
            btn_shop.BackgroundImageLayout = ImageLayout.Stretch;
            btn_shop.Location = new Point(265, 628);
            btn_shop.Name = "btn_shop";
            btn_shop.Size = new Size(106, 97);
            btn_shop.TabIndex = 4;
            btn_shop.TabStop = false;
            btn_shop.Click += btn_shop_Click;
            btn_shop.MouseEnter += btn_shop_MouseEnter;
            btn_shop.MouseLeave += btn_shop_MouseLeave;
            // 
            // btn_setting
            // 
            btn_setting.BackColor = Color.Transparent;
            btn_setting.BackgroundImage = (Image)resources.GetObject("btn_setting.BackgroundImage");
            btn_setting.BackgroundImageLayout = ImageLayout.Stretch;
            btn_setting.Location = new Point(133, 628);
            btn_setting.Name = "btn_setting";
            btn_setting.Size = new Size(106, 97);
            btn_setting.TabIndex = 4;
            btn_setting.TabStop = false;
            btn_setting.Click += btn_setting_Click;
            btn_setting.MouseEnter += btn_setting_MouseEnter;
            btn_setting.MouseLeave += btn_setting_MouseLeave;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(514, 750);
            Controls.Add(btn_setting);
            Controls.Add(btn_shop);
            Controls.Add(btn_start);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)btn_start).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_shop).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_setting).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox btn_start;
        private PictureBox btn_shop;
        private PictureBox btn_setting;
    }
}
