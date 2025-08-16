using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CF
{
    public partial class Form1 : Form
    {
        private Image<Bgr, byte> sourceImage;
        private Image<Bgr, byte> resultImage;

        // Параметры фильтра
        private int medianSize = 3;      // trackBarMedian (нечетное)
        private int threshold = 128;     // trackBarThreshold (0–255)
        private int andAlpha = 100;      // trackBarAlpha (0–100)

        private bool autoApply = true;

        public Form1()
        {
            InitializeComponent();
            InitControls();
        }

        private void InitControls()
        {
            imageBox1.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox2.SizeMode = PictureBoxSizeMode.Zoom;

            trackBarMedian.Minimum = 1;
            trackBarMedian.Maximum = 20;
            trackBarMedian.Value = medianSize;
            trackBarMedian.Scroll += (s, e) =>
            {
                medianSize = trackBarMedian.Value | 1; // ensure odd
                lblMedian.Text = $"Median: {medianSize}";
                if (autoApply) ApplyFilter();
            };

            trackBarThreshold.Minimum = 0;
            trackBarThreshold.Maximum = 255;
            trackBarThreshold.Value = threshold;
            trackBarThreshold.Scroll += (s, e) =>
            {
                threshold = trackBarThreshold.Value;
                lblThreshold.Text = $"Threshold: {threshold}";
                if (autoApply) ApplyFilter();
            };

            trackBarAlpha.Minimum = 0;
            trackBarAlpha.Maximum = 100;
            trackBarAlpha.Value = andAlpha;
            trackBarAlpha.Scroll += (s, e) =>
            {
                andAlpha = trackBarAlpha.Value;
                lblAlpha.Text = $"Blend: {andAlpha}%";
                if (autoApply) ApplyFilter();
            };

            checkBoxAuto.CheckedChanged += (s, e) =>
            {
                autoApply = checkBoxAuto.Checked;
            };

            btnLoad.Click += (s, e) => LoadImage();
            btnApply.Click += (s, e) => ApplyFilter();
            btnSave.Click += (s, e) => SaveResult();
            btnReset.Click += (s, e) => ResetParameters();
        }

        private void LoadImage()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.tiff";
            if (dlg.ShowDialog() != DialogResult.OK) return;
            sourceImage?.Dispose();
            sourceImage = new Image<Bgr, byte>(dlg.FileName);
            imageBox1.Image = sourceImage;
            if (autoApply) ApplyFilter();
        }

        private void SaveResult()
        {
            if (resultImage == null) return;
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
            if (dlg.ShowDialog() != DialogResult.OK) return;
            resultImage.Save(dlg.FileName);
        }

        private void ResetParameters()
        {
            medianSize = 3;
            threshold = 128;
            andAlpha = 100;
            trackBarMedian.Value = medianSize;
            trackBarThreshold.Value = threshold;
            trackBarAlpha.Value = andAlpha;
            lblMedian.Text = $"Median: {medianSize}";
            lblThreshold.Text = $"Threshold: {threshold}";
            lblAlpha.Text = $"Blend: {andAlpha}%";
            if (autoApply) ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (sourceImage == null) return;
            resultImage?.Dispose();
            resultImage = CustomCartoon(sourceImage);
            imageBox2.Image = resultImage;
        }

        private Image<Bgr, byte> CustomCartoon(Image<Bgr, byte> src)
        {
            // 1. Grayscale
            var gray = src.Convert<Gray, byte>();

            // 2. Median blur
            Mat grayMat = gray.Mat;
            CvInvoke.MedianBlur(grayMat, grayMat, medianSize);
            gray = grayMat.ToImage<Gray, byte>();

            // 3. Threshold
            var binary = gray.ThresholdBinary(new Gray(threshold), new Gray(255));

            // 4. AND blend
            double alpha = andAlpha / 100.0;
            var result = new Image<Bgr, byte>(src.Size);
            for (int y = 0; y < src.Height; y++)
            {
                for (int x = 0; x < src.Width; x++)
                {
                    if (binary.Data[y, x, 0] > 0)
                    {
                        var p = src[y, x];
                        result[y, x] = new Bgr(p.Blue * alpha, p.Green * alpha, p.Red * alpha);
                    }
                    else
                    {
                        result[y, x] = new Bgr(0, 0, 0);
                    }
                }
            }

            gray.Dispose();
            binary.Dispose();
            return result;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // При необходимости можно выполнить инициализацию здесь
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            sourceImage?.Dispose();
            resultImage?.Dispose();
        }

        private void trackBarMedian_Scroll(object sender, EventArgs e)
        {
            medianSize = trackBarMedian.Value | 1;
            lblMedian.Text = $"Размытие: {medianSize}";
            if (autoApply) ApplyFilter();
        }

        private void trackBarThreshold_Scroll(object sender, EventArgs e)
        {
            threshold = trackBarThreshold.Value;
            lblThreshold.Text = $"Порог: {threshold}";
            if (autoApply) ApplyFilter();
        }

        private void trackBarAlpha_Scroll(object sender, EventArgs e)
        {
            andAlpha = trackBarAlpha.Value;
            lblAlpha.Text = $"Прозрачность: {andAlpha}%";
            if (autoApply) ApplyFilter();
        }

        private void checkBoxAuto_CheckedChanged(object sender, EventArgs e)
        {
            autoApply = checkBoxAuto.Checked;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadImage();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveResult();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetParameters();
        }

    }
}
