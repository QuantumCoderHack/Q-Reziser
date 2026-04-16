using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Image_Resizer
{
    public partial class Form1 : Form
    {
        private Image originalImage;
        private CheckBox chkRatio;

        public Form1()
        {
            InitializeComponent();
        }
        void CloseAnimations()
        {
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            pictureBox7.Visible = false;
            pictureBox8.Visible = false;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CloseAnimations();
            pictureBox1.BringToFront();
            pictureBox1.Visible = true;
            CenterToScreen();
            groupBox1.MouseDown += GroupBox1_MouseDown;
            this.MaximizeBox = false;


            this.FormBorderStyle = FormBorderStyle.None;


            MakeRounded(btnSelect, 20);
            MakeRounded(btnResize, 20);
            MakeRounded(btnSave, 20);
            MakeRounded(txtHeight, 4);
            MakeRounded(txtWidth, 4);
            ApplyGlassEffect();
            // EnableBlur();

            foreach (Control ctrl in groupBox1.Controls)
            {
                ctrl.MouseDown += GroupBox1_MouseDown;

            }
            pictureBox2.MouseDoubleClick += PictureBox2_MouseDoubleClick;
            pictureBox1.MouseDown += PictureBox1_MouseDown;
        }

        private void PictureBox1_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void PictureBox2_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Close();
            }
        }

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void GroupBox1_MouseDown(object sender, MouseEventArgs e)
        {

            if (this.IsDisposed || this.Disposing)
                return;

            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }



        }


        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.ico";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (var img = Image.FromFile(ofd.FileName))
                {
                    originalImage = new Bitmap(img);
                }

                pictureBox1.Image = originalImage;

                txtWidth.Text = originalImage.Width.ToString();
                txtHeight.Text = originalImage.Height.ToString();
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
        }

        private void btnResize_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Önce bir resim seç!");
                return;
            }

            if (!int.TryParse(txtWidth.Text, out int newWidth) ||
                !int.TryParse(txtHeight.Text, out int newHeight))
            {
                MessageBox.Show("Geçerli değer gir!");
                return;
            }

            Bitmap resized = new Bitmap(newWidth, newHeight);

            using (Graphics g = Graphics.FromImage(resized))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                g.DrawImage(pictureBox1.Image, 0, 0, newWidth, newHeight);
            }

            pictureBox1.Image = resized;
        }
        bool _updating = false;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Kaydedilecek resim yok!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG|*.png|JPEG|*.jpg";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string path = GetUniqueFileName(sfd.FileName);

                if (path.EndsWith(".jpg"))
                    SaveJpeg(path, pictureBox1.Image, 100L);
                else
                    pictureBox1.Image.Save(path);

                MessageBox.Show("Kaydedildi: " + path,
                    "Image Resizer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private string GetUniqueFileName(string path)
        {
            if (!System.IO.File.Exists(path))
                return path;

            string directory = System.IO.Path.GetDirectoryName(path);
            string filename = System.IO.Path.GetFileNameWithoutExtension(path);
            string extension = System.IO.Path.GetExtension(path);

            int count = 1;
            string newPath;

            do
            {
                newPath = System.IO.Path.Combine(directory, $"{filename}({count}){extension}");
                count++;
            }
            while (System.IO.File.Exists(newPath));

            return newPath;
        }
        private void SaveJpeg(string path, Image img, long quality)
        {
            ImageCodecInfo jpgEncoder = null;

            foreach (var codec in ImageCodecInfo.GetImageEncoders())
            {
                if (codec.MimeType == "image/jpeg")
                {
                    jpgEncoder = codec;
                    break;
                }
            }

            if (jpgEncoder == null)
            {
                img.Save(path);
                return;
            }

            EncoderParameters encParams = new EncoderParameters(1);
            encParams.Param[0] = new EncoderParameter(
                System.Drawing.Imaging.Encoder.Quality, quality);

            img.Save(path, jpgEncoder, encParams);
        }


        private void txtWidth_TextChanged(object sender, EventArgs e)
        {
            if (chkRatio.Checked && originalImage != null &&
                int.TryParse(txtWidth.Text, out int w))
            {
                txtHeight.Text = ((int)((float)w / originalImage.Width * originalImage.Height)).ToString();
            }
        }

        private void txtHeight_TextChanged(object sender, EventArgs e)
        {
            if (chkRatio.Checked && originalImage != null &&
                int.TryParse(txtHeight.Text, out int h))
            {
                txtWidth.Text = ((int)((float)h / originalImage.Height * originalImage.Width)).ToString();
            }
        }


        private void ApplyGlassEffect()
        {
            this.BackColor = Color.FromArgb(11, 22, 50);

            foreach (Control ctrl in this.Controls)
            {

                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(80, 255, 255, 255);
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(116, 28, 105);
                    txt.ForeColor = Color.White;
                    txt.BorderStyle = BorderStyle.None;

                }
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.White;
                }

            }
        }


        private void MakeRounded(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);

            path.CloseAllFigures();
            control.Region = new Region(path);
        }


        [DllImport("user32.dll")]
        static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        private void EnableBlur()
        {
            var accent = new AccentPolicy { AccentState = 3 };

            int size = Marshal.SizeOf(accent);
            IntPtr ptr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(accent, ptr, false);

            var data = new WindowCompositionAttributeData
            {
                Attribute = 19,
                SizeOfData = size,
                Data = ptr
            };

            SetWindowCompositionAttribute(this.Handle, ref data);
            Marshal.FreeHGlobal(ptr);
        }
        private void SafeClose()
        {
            pictureBox3.MouseDown -= pictureBox3_MouseDown;
            pictureBox4.MouseDown -= pictureBox4_MouseDown;
            groupBox1.MouseDown -= GroupBox1_MouseDown;

            this.Close();
        }
        private void pictureBox2_DoubleClick(object sender, EventArgs e)
        {

        }

        private void pictureBox3_MouseHover(object sender, EventArgs e)
        {
            pictureBox3.BackgroundImage = pictureBox6.BackgroundImage;
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            pictureBox3.BackgroundImage = pictureBox7.BackgroundImage;
        }

        private void pictureBox4_MouseHover(object sender, EventArgs e)
        {
            pictureBox4.BackgroundImage = pictureBox5.BackgroundImage;
        }

        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            pictureBox4.BackgroundImage = pictureBox8.BackgroundImage;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_MouseClick(object sender, MouseEventArgs e)
        {


        }

        private void pictureBox3_MouseClick(object sender, MouseEventArgs e)
        {


        }

        private void pictureBox4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.WindowState = FormWindowState.Minimized;
            }
        }

        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Close();


            }
        }

        private void txtWidth_TextChanged_1(object sender, EventArgs e)
        {
            if (_updating) return;

            if (chkRatio?.Checked == true && originalImage != null &&
                int.TryParse(txtWidth.Text, out int w))
            {
                _updating = true;
                txtHeight.Text = ((int)((float)w / originalImage.Width * originalImage.Height)).ToString();
                _updating = false;
            }
        }

        private void txtHeight_TextChanged_1(object sender, EventArgs e)
        {
            if (_updating) return;

            if (chkRatio?.Checked == true && originalImage != null &&
                int.TryParse(txtHeight.Text, out int h))
            {
                _updating = true;
                txtWidth.Text = ((int)((float)h / originalImage.Height * originalImage.Width)).ToString();
                _updating = false;
            }
        }
    }

    struct AccentPolicy
        {
            public int AccentState;
            public int AccentFlags;
            public int GradientColor;
            public int AnimationId;
        }

        struct WindowCompositionAttributeData
        {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }
    }
