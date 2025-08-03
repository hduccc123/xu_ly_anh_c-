using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Grey_Level_Transformation
{
    
    public partial class HamMu : Form
    {
        Bitmap bmp;
        public HamMu()
        {
            InitializeComponent();
        }

        private void HamMu_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();        
            dlg.Filter = "All Image Files(*.bmg;*.png;*.tif;*.jpg)|*.bmg|PNG(*.png)|*.tif|JPEG(*.jpg)|*.jpg";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string fileName;
                fileName = dlg.FileName;
                bmp = new Bitmap(fileName);
                pictureBox1.Image = Image.FromFile(fileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (bmp != null)
            {
                // Kiểm tra xem người dùng đã nhập giá trị C và gamma chưa
                if (double.TryParse(txtC.Text, out double C) && double.TryParse(txtY.Text, out double gamma))
                {
                    // Chuyển đổi ảnh sang ảnh hàm mũ
                    Bitmap gammaTransformedImage = ApplyGammaTransformation(bmp, C, gamma);

                    // Hiển thị ảnh chuyển đổi trên pictureBox2
                    pictureBox2.Image = gammaTransformedImage;
                }
                else
                {
                    MessageBox.Show("Please enter valid values for C and gamma.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select an image first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private Bitmap ApplyGammaTransformation(Bitmap inputImage, double C, double gamma)
        {
            Bitmap gammaTransformedImage = new Bitmap(inputImage.Width, inputImage.Height);

            for (int y = 0; y < inputImage.Height; y++)
            {
                for (int x = 0; x < inputImage.Width; x++)
                {
                    Color pixelColor = inputImage.GetPixel(x, y);

                    // Áp dụng công thức hàm mũ
                    int red = (int)(Math.Pow(pixelColor.R / 255.0, gamma) * C);
                    int green = (int)(Math.Pow(pixelColor.G / 255.0, gamma) * C);
                    int blue = (int)(Math.Pow(pixelColor.B / 255.0, gamma) * C);

                    // Chuyển Pixel về giá trị để đảm bảo nằm vùng khoảng 0-255
                    int newRed = Math.Max(0, Math.Min(255, red));
                    int newGreen = Math.Max(0, Math.Min(255, green));
                    int newBlue = Math.Max(0, Math.Min(255, blue));

                    gammaTransformedImage.SetPixel(x, y, Color.FromArgb(newRed, newGreen, newBlue));
                }
            }

            return gammaTransformedImage;
        }
        private void txtC_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
