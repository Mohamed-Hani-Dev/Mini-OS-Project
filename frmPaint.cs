using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mini_OS_Project.Properties;
using System.Drawing.Imaging;
using System.IO;

namespace Mini_OS_Project
{
    public partial class frmPaint : Form
    {
        private bool NewImage = false;
        private enSaveTypes Type;
        private Bitmap bmpCanvas;
        private Point Click;
        private Point CurrentMousePoint;
        private Color bgColor;
        private Color BrushColor = Color.Black;
        private int Thickness = 3;
        private enTools crntTool = enTools.Brush;
        private bool Dragging = false;
        private dynamic Shape = null;
        private string imgPath;
        private enum enTools : byte
        {
            Brush,
            Eraser,
            Bucket,
            Clear,
            Line,
            Rectangle,
            Ellipse,
            ColorPicker
        }
        public frmPaint(string imgpath = null, bool NewImage = false, enSaveTypes SaveType = enSaveTypes.Png)
        {
            InitializeComponent();

            if (string.IsNullOrEmpty(imgpath))
            {
                bmpCanvas = new Bitmap(pbCanvas.Width, pbCanvas.Height);
            }
            else
            {
                using (FileStream fs = new FileStream(imgpath, FileMode.Open, FileAccess.Read))
                using (Bitmap temp = new Bitmap(fs))
                {
                    bmpCanvas = new Bitmap(temp);
                }
            }

            crntTool = enTools.Brush;
            pbCanvas.Image = bmpCanvas;
            bgColor = pbCanvas.BackColor;
            this.NewImage = NewImage;
            this.imgPath = imgpath;
            this.Type = SaveType;
        }

        private void pbCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            Click = new Point(e.X, e.Y);
            CurrentMousePoint = new Point(e.X, e.Y);
            Dragging = true;
        }

        private void pbCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if(Dragging)
            {
                if (crntTool == enTools.Brush || crntTool == enTools.Eraser)
                {
                    Color Color = crntTool == enTools.Brush ? BrushColor : bgColor;
                    using (Graphics g = Graphics.FromImage(bmpCanvas))
                    using (Pen p = new Pen(Color, Thickness))
                    {
                        p.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                        p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                        g.DrawLine(p, Click, e.Location);
                    }

                    Click = new Point(e.X,e.Y);
                    pbCanvas.Invalidate();
                }
                else
                {
                   CurrentMousePoint = new Point(e.X,e.Y);
                    pbCanvas.Invalidate();
                }
                
            }
        }

        private void pbCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (Shape != null)
            {
                if (crntTool == enTools.Rectangle)
                {
                    using (Graphics g = Graphics.FromImage(bmpCanvas))
                    using (Pen p = new Pen(BrushColor, Thickness))
                    {
                        p.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                        p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                        g.DrawRectangle(p, Shape);
                    }
                    Shape = null;
                }
                else if (crntTool == enTools.Ellipse)
                {
                    using (Graphics g = Graphics.FromImage(bmpCanvas))
                    using (Pen p = new Pen(BrushColor, Thickness))
                    {
                        p.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                        p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                        g.DrawEllipse(p, Shape);
                    }
                    Shape = null;
                }
            }
            if (crntTool == enTools.Line)
            {
                using (Graphics g = Graphics.FromImage(bmpCanvas))
                
                using (Pen p = new Pen(BrushColor, Thickness))
                {
                    p.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(p, Click, CurrentMousePoint);
                }
                Shape = null;
            }
            Dragging = false;
        }

        private void pbCanvas_Click(object sender, EventArgs e)
        {

        }

        private void llblChangeColor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (cdgChangeColor.ShowDialog() == DialogResult.OK)
            {
                BrushColor = cdgChangeColor.Color;
            }
        }

        private void trkThickness_Scroll(object sender, EventArgs e)
        {
            Thickness = trkThickness.Value;
        }

        private void btnRectangle_Click(object sender, EventArgs e)
        {
            crntTool = enTools.Rectangle;
        }

        private void btnEllipse_Click(object sender, EventArgs e)
        {
            crntTool = enTools.Ellipse;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            ImageFormat format;
            if (NewImage)
            {
                frmSave sfd = new frmSave(12, bmpCanvas, NewImage);
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (sfd.Type == 4)
                        format = ImageFormat.Png;

                    else
                        format = ImageFormat.Bmp;

                    //bmpCanvas.Save(sfd.File, format); IMPORTANT SAVE IT IN CUSTOM STORAGE FOR IMAGES THEN ADD THE FILE NAME INTO THE TEXT STORAGE FILES
                }
            }
            else
            {
                format = Type == enSaveTypes.Png ? ImageFormat.Png : ImageFormat.Bmp;

                using (MemoryStream ms = new MemoryStream())
                {
                    bmpCanvas.Save(ms, format);
                    File.WriteAllBytes(imgPath, ms.ToArray());
                }
            }


        }
        private void pbCanvas_Paint(object sender, PaintEventArgs e)
        {
            //Preview
            if (Dragging)
            {
                if (crntTool == enTools.Rectangle)
                {
                    using (Pen p = new Pen(BrushColor, Thickness))
                    {
    
                        int x = Math.Min(Click.X, CurrentMousePoint.X);
                        int y = Math.Min(Click.Y, CurrentMousePoint.Y);
                        int width = Math.Abs(CurrentMousePoint.X - Click.X); 
                        int height = Math.Abs(CurrentMousePoint.Y - Click.Y); 
                        Shape = new Rectangle(x, y, width, height);
                        e.Graphics.DrawRectangle(p, Shape);
                    }
                }
                else if (crntTool == enTools.Ellipse)
                {
                    using (Pen p = new Pen(BrushColor, Thickness))
                    {
                        int width = CurrentMousePoint.X - Click.X;
                        int height = CurrentMousePoint.Y - Click.Y;
                        Shape = new Rectangle(Click.X, Click.Y, width, height);
                        e.Graphics.DrawEllipse(p, Shape);
                    }
                }
                else if (crntTool == enTools.Line)
                {
                    using (Pen p = new Pen(BrushColor, Thickness))
                    {
                        int width = CurrentMousePoint.X - Click.X;
                        int height = CurrentMousePoint.Y - Click.Y;
                        e.Graphics.DrawLine(p, Click,CurrentMousePoint);
                    }
                }
            }
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            crntTool = enTools.Bucket;
        }

        private void btnEraser_Click(object sender, EventArgs e)
        {
            crntTool = enTools.Eraser;
        }

        private void btnPen_Click(object sender, EventArgs e)
        {
            crntTool = enTools.Brush;
        }

        private void btnColorPicker_Click(object sender, EventArgs e)
        {
            crntTool = enTools.ColorPicker;
        }

        private void bnLine_Click(object sender, EventArgs e)
        {
            crntTool = enTools.Line;
        }

        private void frmPaint_Load(object sender, EventArgs e)
        {

        }
    }
}
