namespace Image_Resizer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox pictureBox1;
        private Button btnSelect;
        private Button btnResize;
        private Button btnSave;
        private TextBox txtWidth;
        private TextBox txtHeight;
        private Label label1;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            btnSelect = new Button();
            btnResize = new Button();
            btnSave = new Button();
            txtWidth = new TextBox();
            txtHeight = new TextBox();
            label1 = new Label();
            label2 = new Label();
            chkRatio = new CheckBox();
            label3 = new Label();
            label4 = new Label();
            ımageList1 = new ImageList(components);
            groupBox1 = new GroupBox();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            label5 = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(12, 63);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(522, 375);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(540, 84);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(150, 35);
            btnSelect.TabIndex = 1;
            btnSelect.Text = "Görsel Seç";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnResize
            // 
            btnResize.Location = new Point(540, 347);
            btnResize.Name = "btnResize";
            btnResize.Size = new Size(150, 35);
            btnResize.TabIndex = 6;
            btnResize.Text = "Yeniden Boyutlandır";
            btnResize.UseVisualStyleBackColor = true;
            btnResize.Click += btnResize_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(540, 403);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 35);
            btnSave.TabIndex = 7;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtWidth
            // 
            txtWidth.BackColor = Color.Green;
            txtWidth.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtWidth.Location = new Point(540, 173);
            txtWidth.Multiline = true;
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(150, 25);
            txtWidth.TabIndex = 3;
            txtWidth.TextChanged += txtWidth_TextChanged_1;
            // 
            // txtHeight
            // 
            txtHeight.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtHeight.Location = new Point(540, 251);
            txtHeight.Multiline = true;
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(150, 26);
            txtHeight.TabIndex = 5;
            txtHeight.TextChanged += txtHeight_TextChanged_1;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(540, 149);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(100, 20);
            label1.TabIndex = 2;
            label1.Text = "Genişlik";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.Transparent;
            label2.ImageAlign = ContentAlignment.MiddleRight;
            label2.Location = new Point(540, 228);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 4;
            label2.Text = "Yükseklik";
            // 
            // chkRatio
            // 
            chkRatio.BackColor = Color.Transparent;
            chkRatio.Checked = true;
            chkRatio.CheckState = CheckState.Checked;
            chkRatio.ForeColor = Color.White;
            chkRatio.Location = new Point(540, 299);
            chkRatio.Name = "chkRatio";
            chkRatio.Size = new Size(104, 24);
            chkRatio.TabIndex = 0;
            chkRatio.Text = "Field Ratio";
            chkRatio.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(696, 178);
            label3.Name = "label3";
            label3.Size = new Size(22, 17);
            label3.TabIndex = 8;
            label3.Text = "px";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(696, 255);
            label4.Name = "label4";
            label4.Size = new Size(22, 17);
            label4.TabIndex = 9;
            label4.Text = "px";
            // 
            // ımageList1
            // 
            ımageList1.ColorDepth = ColorDepth.Depth32Bit;
            ımageList1.ImageStream = (ImageListStreamer)resources.GetObject("ımageList1.ImageStream");
            ımageList1.TransparentColor = Color.Transparent;
            ımageList1.Images.SetKeyName(0, "logo (1)(1).png");
            ımageList1.Images.SetKeyName(1, "minus-sign (1).png");
            ımageList1.Images.SetKeyName(2, "minus-sign.png");
            ımageList1.Images.SetKeyName(3, "close (1).png");
            ımageList1.Images.SetKeyName(4, "close.png");
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(pictureBox8);
            groupBox1.Controls.Add(pictureBox7);
            groupBox1.Controls.Add(pictureBox6);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Location = new Point(-2, -14);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(747, 472);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.BackgroundImage = (Image)resources.GetObject("pictureBox8.BackgroundImage");
            pictureBox8.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox8.Location = new Point(433, 36);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(20, 22);
            pictureBox8.TabIndex = 7;
            pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BackgroundImage = (Image)resources.GetObject("pictureBox7.BackgroundImage");
            pictureBox7.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox7.Location = new Point(470, 36);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(18, 18);
            pictureBox7.TabIndex = 6;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackgroundImage = (Image)resources.GetObject("pictureBox6.BackgroundImage");
            pictureBox6.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox6.Location = new Point(362, 36);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(18, 18);
            pictureBox6.TabIndex = 5;
            pictureBox6.TabStop = false;
            pictureBox6.Click += pictureBox6_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.BackgroundImage = (Image)resources.GetObject("pictureBox5.BackgroundImage");
            pictureBox5.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox5.Location = new Point(313, 36);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(20, 22);
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(656, 32);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(20, 22);
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            pictureBox4.MouseClick += pictureBox4_MouseClick;
            pictureBox4.MouseDown += pictureBox4_MouseDown;
            pictureBox4.MouseLeave += pictureBox4_MouseLeave;
            pictureBox4.MouseHover += pictureBox4_MouseHover;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(702, 34);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(18, 18);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            pictureBox3.MouseClick += pictureBox3_MouseClick;
            pictureBox3.MouseDown += pictureBox3_MouseDown;
            pictureBox3.MouseLeave += pictureBox3_MouseLeave;
            pictureBox3.MouseHover += pictureBox3_MouseHover;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(57, 36);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 1;
            label5.Text = "Q Resizer";
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Center;
            pictureBox2.Location = new Point(14, 26);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(49, 45);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            pictureBox2.DoubleClick += pictureBox2_DoubleClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(736, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(chkRatio);
            Controls.Add(btnSelect);
            Controls.Add(label1);
            Controls.Add(txtWidth);
            Controls.Add(label2);
            Controls.Add(txtHeight);
            Controls.Add(btnResize);
            Controls.Add(btnSave);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Image Resizer";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label3;
        private Label label4;
        private ImageList ımageList1;
        private GroupBox groupBox1;
        private Label label5;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
    }
}