namespace project_Solo
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            btn_person1 = new PictureBox();
            btn_person2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)btn_person1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_person2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // btn_person1
            // 
            btn_person1.BackColor = Color.Transparent;
            btn_person1.Image = (Image)resources.GetObject("btn_person1.Image");
            btn_person1.Location = new Point(42, 313);
            btn_person1.Name = "btn_person1";
            btn_person1.Size = new Size(194, 232);
            btn_person1.SizeMode = PictureBoxSizeMode.StretchImage;
            btn_person1.TabIndex = 0;
            btn_person1.TabStop = false;
            btn_person1.Click += btn_person1_Click;
            btn_person1.MouseEnter += btn_person1_MouseEnter;
            btn_person1.MouseLeave += btn_person1_MouseLeave;
            // 
            // btn_person2
            // 
            btn_person2.BackColor = Color.Transparent;
            btn_person2.Image = (Image)resources.GetObject("btn_person2.Image");
            btn_person2.Location = new Point(266, 313);
            btn_person2.Name = "btn_person2";
            btn_person2.Size = new Size(211, 248);
            btn_person2.SizeMode = PictureBoxSizeMode.StretchImage;
            btn_person2.TabIndex = 0;
            btn_person2.TabStop = false;
            btn_person2.Click += btn_person2_Click;
            btn_person2.MouseEnter += btn_person2_MouseEnter;
            btn_person2.MouseLeave += btn_person2_MouseLeave;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(111, 83);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(293, 140);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(514, 750);
            Controls.Add(pictureBox3);
            Controls.Add(btn_person2);
            Controls.Add(btn_person1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)btn_person1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_person2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox btn_person1;
        private PictureBox btn_person2;
        private TextBox textBox1;
        private TextBox textBox2;
        private PictureBox pictureBox3;
    }
}