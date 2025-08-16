using System;
using System.Drawing;
using System.Windows.Forms;

namespace CF
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Emgu.CV.UI.ImageBox imageBox1;
        private Emgu.CV.UI.ImageBox imageBox2;
        private Button btnLoad;
        private Button btnApply;
        private Button btnSave;
        private Button btnReset;
        private TrackBar trackBarMedian;
        private TrackBar trackBarThreshold;
        private TrackBar trackBarAlpha;
        private Label lblMedian;
        private Label lblThreshold;
        private Label lblAlpha;
        private CheckBox checkBoxAuto;
        private GroupBox groupBoxImages;
        private GroupBox groupBoxControls;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            this.imageBox2 = new Emgu.CV.UI.ImageBox();
            this.btnLoad = new Button();
            this.btnApply = new Button();
            this.btnSave = new Button();
            this.btnReset = new Button();
            this.trackBarMedian = new TrackBar();
            this.trackBarThreshold = new TrackBar();
            this.trackBarAlpha = new TrackBar();
            this.lblMedian = new Label();
            this.lblThreshold = new Label();
            this.lblAlpha = new Label();
            this.checkBoxAuto = new CheckBox();
            this.groupBoxImages = new GroupBox();
            this.groupBoxControls = new GroupBox();

            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMedian)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAlpha)).BeginInit();
            this.groupBoxImages.SuspendLayout();
            this.groupBoxControls.SuspendLayout();
            this.SuspendLayout();

            // groupBoxImages
            this.groupBoxImages.Controls.Add(this.imageBox1);
            this.groupBoxImages.Controls.Add(this.imageBox2);
            this.groupBoxImages.Location = new Point(12, 12);
            this.groupBoxImages.Name = "groupBoxImages";
            this.groupBoxImages.Size = new Size(860, 380);
            this.groupBoxImages.TabIndex = 0;
            this.groupBoxImages.TabStop = false;
            this.groupBoxImages.Text = "Изображения";

            // imageBox1
            this.imageBox1.Location = new Point(6, 19);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new Size(420, 350);
            this.imageBox1.SizeMode = PictureBoxSizeMode.Zoom;
            this.imageBox1.TabIndex = 0;
            this.imageBox1.TabStop = false;

            // imageBox2
            this.imageBox2.Location = new Point(432, 19);
            this.imageBox2.Name = "imageBox2";
            this.imageBox2.Size = new Size(420, 350);
            this.imageBox2.SizeMode = PictureBoxSizeMode.Zoom;
            this.imageBox2.TabIndex = 1;
            this.imageBox2.TabStop = false;

            // groupBoxControls
            this.groupBoxControls.Controls.Add(this.lblMedian);
            this.groupBoxControls.Controls.Add(this.trackBarMedian);
            this.groupBoxControls.Controls.Add(this.lblThreshold);
            this.groupBoxControls.Controls.Add(this.trackBarThreshold);
            this.groupBoxControls.Controls.Add(this.lblAlpha);
            this.groupBoxControls.Controls.Add(this.trackBarAlpha);
            this.groupBoxControls.Controls.Add(this.checkBoxAuto);
            this.groupBoxControls.Location = new Point(12, 408);
            this.groupBoxControls.Name = "groupBoxControls";
            this.groupBoxControls.Size = new Size(650, 180);
            this.groupBoxControls.TabIndex = 1;
            this.groupBoxControls.TabStop = false;
            this.groupBoxControls.Text = "Параметры фильтра";

            // lblMedian
            this.lblMedian.AutoSize = true;
            this.lblMedian.Location = new Point(15, 25);
            this.lblMedian.Name = "lblMedian";
            this.lblMedian.Size = new Size(97, 13);
            this.lblMedian.TabIndex = 0;
            this.lblMedian.Text = "Размытие: 3";

            // trackBarMedian
            this.trackBarMedian.Location = new Point(15, 45);
            this.trackBarMedian.Minimum = 1;
            this.trackBarMedian.Maximum = 50;
            this.trackBarMedian.Value = 3;
            this.trackBarMedian.Name = "trackBarMedian";
            this.trackBarMedian.Size = new Size(200, 45);
            this.trackBarMedian.TabIndex = 1;
            this.trackBarMedian.Scroll += new EventHandler(this.trackBarMedian_Scroll);

            // lblThreshold
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new Point(235, 25);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new Size(76, 13);
            this.lblThreshold.TabIndex = 2;
            this.lblThreshold.Text = "Порог: 128";

            // trackBarThreshold
            this.trackBarThreshold.Location = new Point(235, 45);
            this.trackBarThreshold.Minimum = 0;
            this.trackBarThreshold.Maximum = 255;
            this.trackBarThreshold.Value = 128;
            this.trackBarThreshold.Name = "trackBarThreshold";
            this.trackBarThreshold.Size = new Size(200, 45);
            this.trackBarThreshold.TabIndex = 3;
            this.trackBarThreshold.Scroll += new EventHandler(this.trackBarThreshold_Scroll);

            // lblAlpha
            this.lblAlpha.AutoSize = true;
            this.lblAlpha.Location = new Point(455, 25);
            this.lblAlpha.Name = "lblAlpha";
            this.lblAlpha.Size = new Size(112, 13);
            this.lblAlpha.TabIndex = 4;
            this.lblAlpha.Text = "Прозрачность: 100%";

            // trackBarAlpha
            this.trackBarAlpha.Location = new Point(455, 45);
            this.trackBarAlpha.Minimum = 0;
            this.trackBarAlpha.Maximum = 100;
            this.trackBarAlpha.Value = 100;
            this.trackBarAlpha.Name = "trackBarAlpha";
            this.trackBarAlpha.Size = new Size(180, 45);
            this.trackBarAlpha.TabIndex = 5;
            this.trackBarAlpha.Scroll += new EventHandler(this.trackBarAlpha_Scroll);

            // checkBoxAuto
            this.checkBoxAuto.AutoSize = true;
            this.checkBoxAuto.Checked = true;
            this.checkBoxAuto.CheckState = CheckState.Checked;
            this.checkBoxAuto.Location = new Point(350, 130);
            this.checkBoxAuto.Name = "checkBoxAuto";
            this.checkBoxAuto.Size = new Size(112, 17);
            this.checkBoxAuto.TabIndex = 6;
            this.checkBoxAuto.Text = "Автоприменение";
            this.checkBoxAuto.UseVisualStyleBackColor = true;
            this.checkBoxAuto.CheckedChanged += new EventHandler(this.checkBoxAuto_CheckedChanged);

            // btnLoad
            this.btnLoad.Location = new Point(680, 420);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new Size(100, 35);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new EventHandler(this.btnLoad_Click);

            // btnApply
            this.btnApply.Location = new Point(680, 465);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new Size(100, 35);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new EventHandler(this.btnApply_Click);

            // btnSave
            this.btnSave.Location = new Point(680, 510);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(100, 35);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            // btnReset
            this.btnReset.Location = new Point(680, 555);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(100, 35);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Сброс";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new EventHandler(this.btnReset_Click);

            // Form1
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(890, 600);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.groupBoxControls);
            this.Controls.Add(this.groupBoxImages);
            this.Name = "Form1";
            this.Text = "Мультипликационный фильтр изображений";
            this.Load += new EventHandler(this.Form1_Load);
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);

            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMedian)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAlpha)).EndInit();
            this.groupBoxImages.ResumeLayout(false);
            this.groupBoxControls.ResumeLayout(false);
            this.groupBoxControls.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}

