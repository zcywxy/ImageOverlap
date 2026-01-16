using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageOverlap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image != null)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp",
                    Title = "Save the combined image"
                };
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox.Image.Save(saveFileDialog.FileName);
                }
            }
        }

        private void textBox_back_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(baseImagePathTextBox.Text))
                {
                    baseImage?.Dispose(); // 释放之前的资源
                    baseImage = new Bitmap(baseImagePathTextBox.Text);
                    CombineImages();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading base image: " + ex.Message);
            }
        }

        private void textBox_front_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(overlayImagePathTextBox.Text))
                {
                    overlayImage?.Dispose(); // 释放之前的资源
                    overlayImage = new Bitmap(overlayImagePathTextBox.Text);
                    CombineImages();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading overlay image: " + ex.Message);
            }
        }

        private Bitmap baseImage;
        private Bitmap overlayImage;
        private Point baseImagePosition;
        private void CombineImages()
        {
            if (baseImage != null && overlayImage != null)
            {
                Bitmap combinedImage = new Bitmap(Math.Max(baseImage.Width, overlayImage.Width),
                                                  Math.Max(baseImage.Height, overlayImage.Height));
                using (Graphics g = Graphics.FromImage(combinedImage))
                {
                    g.DrawImage(baseImage, new Point(0, 0));
                    g.DrawImage(overlayImage, baseImagePosition);
                }
                pictureBox.Image?.Dispose(); // 释放之前的PictureBox图像资源
                pictureBox.Image = combinedImage;
            }
        }


        private void textBox_x_TextChanged(object sender, EventArgs e)
        {
            baseImagePosition.X=int.TryParse(textBox_x.Text, out int x)?x:0;
            CombineImages();
        }

        private void textBox_y_TextChanged(object sender, EventArgs e)
        {
            baseImagePosition.Y = int.TryParse(textBox_y.Text, out int x) ? x : 0;
            CombineImages();
        }

        private void baseImagePathTextBox_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.bmp, *.jpg, *.jpeg, *.png)|*.bmp;*.jpg;*.jpeg;*.png";
            openFileDialog.Title = "Select a base image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                baseImagePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void overlayImagePathTextBox_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.bmp, *.jpg, *.jpeg, *.png)|*.bmp;*.jpg;*.jpeg;*.png";
            openFileDialog.Title = "Select an overlay image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                overlayImagePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string basePath = @"E:\imageworkspace\";
            // 源BMP文件路径
            string bmpFilePath = basePath+ @"login.bmp";
            // 目标JPG文件路径
            string jpgFilePath = basePath + @"login.jpg";

            // 分辨率降低的倍数
            int reductionFactor = 13; // 例如，这里设置为2表示宽度和高度都减半

            // 加载BMP图像
            using (Bitmap originalImage = new Bitmap(bmpFilePath))
            {
                // 计算新的宽度和高度
                int newWidth = originalImage.Width / reductionFactor;
                int newHeight = originalImage.Height / reductionFactor;

                // 创建新的图像对象，指定新的尺寸
                using (Bitmap resizedImage = new Bitmap(originalImage, new Size(newWidth, newHeight)))
                {
                    // 设置JPEG图片的质量
                    ImageCodecInfo jpgEncoder = GetEncoder(ImageFormat.Jpeg);
                    System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
                    EncoderParameters myEncoderParameters = new EncoderParameters(1);
                    EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 90L);
                    myEncoderParameters.Param[0] = myEncoderParameter;

                    // 保存为JPG
                    resizedImage.Save(jpgFilePath, jpgEncoder, myEncoderParameters);
                }
            }
        }


        // 获取图像编码器
        private static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }
    }
}
