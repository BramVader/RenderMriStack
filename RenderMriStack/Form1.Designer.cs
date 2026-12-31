namespace RenderMriStack
{
    partial class Form1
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
            topPanel = new Panel();
            rightPanel = new Panel();
            glControl1 = new OpenTK.GLControl.GLControl();
            splitter2 = new Splitter();
            leftPanel = new Panel();
            pictureBox1 = new PictureBox();
            splitter1 = new Splitter();
            bottomPanel = new Panel();
            label1 = new Label();
            setSectionZ = new Button();
            setSectionY = new Button();
            setSectionX = new Button();
            densityWidthTrackbar = new TrackBar();
            densityCenterTrackbar = new TrackBar();
            topPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)densityWidthTrackbar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)densityCenterTrackbar).BeginInit();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.Controls.Add(rightPanel);
            topPanel.Controls.Add(splitter2);
            topPanel.Controls.Add(leftPanel);
            topPanel.Dock = DockStyle.Fill;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(996, 400);
            topPanel.TabIndex = 0;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(glControl1);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(577, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(419, 400);
            rightPanel.TabIndex = 2;
            // 
            // glControl1
            // 
            glControl1.API = OpenTK.Windowing.Common.ContextAPI.OpenGL;
            glControl1.APIVersion = new Version(3, 3, 0, 0);
            glControl1.Dock = DockStyle.Fill;
            glControl1.Flags = OpenTK.Windowing.Common.ContextFlags.Default;
            glControl1.IsEventDriven = true;
            glControl1.Location = new Point(0, 0);
            glControl1.Name = "glControl1";
            glControl1.Profile = OpenTK.Windowing.Common.ContextProfile.Core;
            glControl1.SharedContext = null;
            glControl1.Size = new Size(419, 400);
            glControl1.TabIndex = 0;
            // 
            // splitter2
            // 
            splitter2.BackColor = SystemColors.ControlDark;
            splitter2.Location = new Point(574, 0);
            splitter2.Name = "splitter2";
            splitter2.Size = new Size(3, 400);
            splitter2.TabIndex = 1;
            splitter2.TabStop = false;
            // 
            // leftPanel
            // 
            leftPanel.AutoScroll = true;
            leftPanel.Controls.Add(pictureBox1);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(574, 400);
            leftPanel.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveBorder;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(383, 332);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // splitter1
            // 
            splitter1.BackColor = SystemColors.ControlDark;
            splitter1.Dock = DockStyle.Bottom;
            splitter1.Location = new Point(0, 400);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(996, 3);
            splitter1.TabIndex = 1;
            splitter1.TabStop = false;
            // 
            // bottomPanel
            // 
            bottomPanel.Controls.Add(label1);
            bottomPanel.Controls.Add(setSectionZ);
            bottomPanel.Controls.Add(setSectionY);
            bottomPanel.Controls.Add(setSectionX);
            bottomPanel.Controls.Add(densityWidthTrackbar);
            bottomPanel.Controls.Add(densityCenterTrackbar);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 403);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(996, 184);
            bottomPanel.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(490, 8);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 3;
            label1.Text = "Set Section";
            // 
            // setSectionZ
            // 
            setSectionZ.Location = new Point(583, 29);
            setSectionZ.Name = "setSectionZ";
            setSectionZ.Size = new Size(42, 43);
            setSectionZ.TabIndex = 2;
            setSectionZ.Text = "Z";
            setSectionZ.UseVisualStyleBackColor = true;
            setSectionZ.Click += SetSectionZ_Click;
            // 
            // setSectionY
            //  
            setSectionY.Location = new Point(533, 29);
            setSectionY.Name = "setSectionY";
            setSectionY.Size = new Size(42, 43);
            setSectionY.TabIndex = 2;
            setSectionY.Text = "Y";
            setSectionY.UseVisualStyleBackColor = true;
            setSectionY.Click += SetSectionY_Click;
            // 
            // setSectionX
            // 
            setSectionX.Location = new Point(484, 29);
            setSectionX.Name = "setSectionX";
            setSectionX.Size = new Size(42, 43);
            setSectionX.TabIndex = 2;
            setSectionX.Text = "X";
            setSectionX.UseVisualStyleBackColor = true;
            setSectionX.Click += SetSectionX_Click;
            // 
            // densityWidthTrackbar
            // 
            densityWidthTrackbar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            densityWidthTrackbar.Location = new Point(669, 67);
            densityWidthTrackbar.Maximum = 255;
            densityWidthTrackbar.Name = "densityWidthTrackbar";
            densityWidthTrackbar.Size = new Size(315, 45);
            densityWidthTrackbar.TabIndex = 1;
            densityWidthTrackbar.TickStyle = TickStyle.TopLeft;
            densityWidthTrackbar.Value = 16;
            // 
            // densityCenterTrackbar
            // 
            densityCenterTrackbar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            densityCenterTrackbar.Location = new Point(669, 16);
            densityCenterTrackbar.Maximum = 255;
            densityCenterTrackbar.Name = "densityCenterTrackbar";
            densityCenterTrackbar.Size = new Size(315, 45);
            densityCenterTrackbar.TabIndex = 0;
            densityCenterTrackbar.TickStyle = TickStyle.TopLeft;
            densityCenterTrackbar.Value = 255;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(996, 587);
            Controls.Add(topPanel);
            Controls.Add(splitter1);
            Controls.Add(bottomPanel);
            Name = "Form1";
            Text = "Form1";
            topPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            bottomPanel.ResumeLayout(false);
            bottomPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)densityWidthTrackbar).EndInit();
            ((System.ComponentModel.ISupportInitialize)densityCenterTrackbar).EndInit();
            ResumeLayout(false);
        }

        private void SetSectionZ_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SetSectionY_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SetSectionX_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel topPanel;
        private Panel rightPanel;
        private Splitter splitter2;
        private Panel leftPanel;
        private PictureBox pictureBox1;
        private Splitter splitter1;
        private Panel bottomPanel;
        private OpenTK.GLControl.GLControl glControl1;
        private TrackBar densityWidthTrackbar;
        private TrackBar densityCenterTrackbar;
        private Button setSectionX;
        private Label label1;
        private Button setSectionZ;
        private Button setSectionY;
    }
}