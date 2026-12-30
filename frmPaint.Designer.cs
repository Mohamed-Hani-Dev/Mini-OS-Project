namespace Mini_OS_Project
{
    partial class frmPaint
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
            this.pnlToolBar = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.trkThickness = new System.Windows.Forms.TrackBar();
            this.llblChangeColor = new System.Windows.Forms.LinkLabel();
            this.gbTools = new System.Windows.Forms.GroupBox();
            this.btnEraser = new System.Windows.Forms.Button();
            this.btnPen = new System.Windows.Forms.Button();
            this.gbShapes = new System.Windows.Forms.GroupBox();
            this.bnLine = new System.Windows.Forms.Button();
            this.btnEllipse = new System.Windows.Forms.Button();
            this.btnRectangle = new System.Windows.Forms.Button();
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.cdgChangeColor = new System.Windows.Forms.ColorDialog();
            this.pbCanvas = new System.Windows.Forms.PictureBox();
            this.pnlToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkThickness)).BeginInit();
            this.gbTools.SuspendLayout();
            this.gbShapes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlToolBar
            // 
            this.pnlToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolBar.Controls.Add(this.btnSave);
            this.pnlToolBar.Controls.Add(this.trkThickness);
            this.pnlToolBar.Controls.Add(this.llblChangeColor);
            this.pnlToolBar.Controls.Add(this.gbTools);
            this.pnlToolBar.Controls.Add(this.gbShapes);
            this.pnlToolBar.Location = new System.Drawing.Point(0, 20);
            this.pnlToolBar.Margin = new System.Windows.Forms.Padding(0);
            this.pnlToolBar.Name = "pnlToolBar";
            this.pnlToolBar.Size = new System.Drawing.Size(944, 61);
            this.pnlToolBar.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(25, 18);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(57, 29);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // trkThickness
            // 
            this.trkThickness.Location = new System.Drawing.Point(647, 22);
            this.trkThickness.Maximum = 30;
            this.trkThickness.Minimum = 3;
            this.trkThickness.Name = "trkThickness";
            this.trkThickness.Size = new System.Drawing.Size(219, 45);
            this.trkThickness.TabIndex = 5;
            this.trkThickness.Value = 5;
            this.trkThickness.Scroll += new System.EventHandler(this.trkThickness_Scroll);
            // 
            // llblChangeColor
            // 
            this.llblChangeColor.AutoSize = true;
            this.llblChangeColor.Location = new System.Drawing.Point(573, 26);
            this.llblChangeColor.Name = "llblChangeColor";
            this.llblChangeColor.Size = new System.Drawing.Size(68, 13);
            this.llblChangeColor.TabIndex = 4;
            this.llblChangeColor.TabStop = true;
            this.llblChangeColor.Text = "ChangeColor";
            this.llblChangeColor.VisitedLinkColor = System.Drawing.Color.Blue;
            this.llblChangeColor.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblChangeColor_LinkClicked);
            // 
            // gbTools
            // 
            this.gbTools.Controls.Add(this.btnEraser);
            this.gbTools.Controls.Add(this.btnPen);
            this.gbTools.Location = new System.Drawing.Point(121, 3);
            this.gbTools.Name = "gbTools";
            this.gbTools.Size = new System.Drawing.Size(122, 55);
            this.gbTools.TabIndex = 3;
            this.gbTools.TabStop = false;
            this.gbTools.Text = "Tools";
            // 
            // btnEraser
            // 
            this.btnEraser.Location = new System.Drawing.Point(62, 19);
            this.btnEraser.Name = "btnEraser";
            this.btnEraser.Size = new System.Drawing.Size(49, 25);
            this.btnEraser.TabIndex = 3;
            this.btnEraser.Text = "Eraser";
            this.btnEraser.UseVisualStyleBackColor = true;
            this.btnEraser.Click += new System.EventHandler(this.btnEraser_Click);
            // 
            // btnPen
            // 
            this.btnPen.Location = new System.Drawing.Point(7, 19);
            this.btnPen.Name = "btnPen";
            this.btnPen.Size = new System.Drawing.Size(49, 25);
            this.btnPen.TabIndex = 2;
            this.btnPen.Text = "Pen";
            this.btnPen.UseVisualStyleBackColor = true;
            this.btnPen.Click += new System.EventHandler(this.btnPen_Click);
            // 
            // gbShapes
            // 
            this.gbShapes.Controls.Add(this.bnLine);
            this.gbShapes.Controls.Add(this.btnEllipse);
            this.gbShapes.Controls.Add(this.btnRectangle);
            this.gbShapes.Location = new System.Drawing.Point(374, 3);
            this.gbShapes.Name = "gbShapes";
            this.gbShapes.Size = new System.Drawing.Size(176, 55);
            this.gbShapes.TabIndex = 2;
            this.gbShapes.TabStop = false;
            this.gbShapes.Text = "Shapes";
            // 
            // bnLine
            // 
            this.bnLine.Location = new System.Drawing.Point(121, 19);
            this.bnLine.Name = "bnLine";
            this.bnLine.Size = new System.Drawing.Size(49, 25);
            this.bnLine.TabIndex = 3;
            this.bnLine.Text = "Line";
            this.bnLine.UseVisualStyleBackColor = true;
            this.bnLine.Click += new System.EventHandler(this.bnLine_Click);
            // 
            // btnEllipse
            // 
            this.btnEllipse.Location = new System.Drawing.Point(68, 19);
            this.btnEllipse.Name = "btnEllipse";
            this.btnEllipse.Size = new System.Drawing.Size(49, 25);
            this.btnEllipse.TabIndex = 2;
            this.btnEllipse.Text = "Ellipse";
            this.btnEllipse.UseVisualStyleBackColor = true;
            this.btnEllipse.Click += new System.EventHandler(this.btnEllipse_Click);
            // 
            // btnRectangle
            // 
            this.btnRectangle.Location = new System.Drawing.Point(13, 19);
            this.btnRectangle.Name = "btnRectangle";
            this.btnRectangle.Size = new System.Drawing.Size(49, 25);
            this.btnRectangle.TabIndex = 1;
            this.btnRectangle.Text = "Rect";
            this.btnRectangle.UseVisualStyleBackColor = true;
            this.btnRectangle.Click += new System.EventHandler(this.btnRectangle_Click);
            // 
            // pnlTitleBar
            // 
            this.pnlTitleBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(944, 20);
            this.pnlTitleBar.TabIndex = 2;
            // 
            // pbCanvas
            // 
            this.pbCanvas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbCanvas.Location = new System.Drawing.Point(0, 81);
            this.pbCanvas.Margin = new System.Windows.Forms.Padding(0);
            this.pbCanvas.Name = "pbCanvas";
            this.pbCanvas.Size = new System.Drawing.Size(944, 480);
            this.pbCanvas.TabIndex = 0;
            this.pbCanvas.TabStop = false;
            this.pbCanvas.Click += new System.EventHandler(this.pbCanvas_Click);
            this.pbCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pbCanvas_Paint);
            this.pbCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbCanvas_MouseDown);
            this.pbCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbCanvas_MouseMove);
            this.pbCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbCanvas_MouseUp);
            // 
            // frmPaint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.pnlToolBar);
            this.Controls.Add(this.pbCanvas);
            this.MinimumSize = new System.Drawing.Size(650, 450);
            this.Name = "frmPaint";
            this.Text = "frmPaint";
            this.Load += new System.EventHandler(this.frmPaint_Load);
            this.pnlToolBar.ResumeLayout(false);
            this.pnlToolBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkThickness)).EndInit();
            this.gbTools.ResumeLayout(false);
            this.gbShapes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbCanvas;
        private System.Windows.Forms.Panel pnlToolBar;
        private System.Windows.Forms.GroupBox gbShapes;
        private System.Windows.Forms.Button btnRectangle;
        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Button btnEllipse;
        private System.Windows.Forms.LinkLabel llblChangeColor;
        private System.Windows.Forms.GroupBox gbTools;
        private System.Windows.Forms.Button btnEraser;
        private System.Windows.Forms.Button btnPen;
        private System.Windows.Forms.ColorDialog cdgChangeColor;
        private System.Windows.Forms.TrackBar trkThickness;
        private System.Windows.Forms.Button bnLine;
        private System.Windows.Forms.Button btnSave;
    }
}