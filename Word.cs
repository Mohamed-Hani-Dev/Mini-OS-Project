    using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Mini_OS_Project
{
    public partial class frmWord : Form
    {
        private bool CreatedFile = false;
        private string thisFilePath;
        private enSaveTypes thisType;
        public frmWord(string deftext = null, bool NewFile = false, string thisFile = null, enSaveTypes Type = enSaveTypes.Txt)
        {
            InitializeComponent();
            AddPage(deftext);
            CreatedFile = NewFile;
            cbFontFamily.DataSource = FontFamily.Families;
            cbFontFamily.DisplayMember = "Name";
            btnBold.Tag = FontStyle.Bold;
            btnItalic.Tag = FontStyle.Italic;
            btnUnderline.Tag = FontStyle.Underline;
            _middleX = (pnlMain.Width - PanelWidth) / 2;
            cbFontFamily.Text = _rtbMain.Font.FontFamily.ToString().Replace("FontFamily: Name=", "");
            nudFontSize.Value = (int)Font.Size;
            cbFontFamily.SelectedItem = this.Font.FontFamily;
            this.thisType = thisType;
            this.thisFilePath = thisFile;
            
        }
        private bool Saved = true;
        private RichTextBox _rtbMain;
        private Panel _pnlRtb;
        private int _totalPages = 0;
        private int _middleX;
        private const int _PageHeight = 576;
        private const int _GapHeight = 20;
        private const int _FullPageHeight = _PageHeight + _GapHeight;//596
        private const int PanelWidth = 504;
        private bool _skippingGap = false;
        private List<Panel> _GapPanels = new List<Panel>();
        Keys KeyPressed;

        private void frmWord_Load(object sender, EventArgs e)
        {

        }

        private void btnPaste_Click(object sender, EventArgs e)
        {
            _rtbMain.Paste();
        }

        private void cbFontFamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            _rtbMain.SelectionFont = new Font((FontFamily)cbFontFamily.SelectedItem, _rtbMain.Font.Size, _rtbMain.Font.Style);
        }

        private void nudFontSize_ValueChanged(object sender, EventArgs e)
        {
            _rtbMain.SelectionFont = new Font(_rtbMain.Font.FontFamily, (int)nudFontSize.Value, _rtbMain.Font.Style);
        }

        private void btnAlignLeft_Click(object sender, EventArgs e)
        {
            _rtbMain.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void btnAlignCenter_Click(object sender, EventArgs e)
        {
            _rtbMain.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void btnAlignRight_Click(object sender, EventArgs e)
        {
            _rtbMain.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _rtbMain.Undo();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _rtbMain.Redo();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _rtbMain.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _rtbMain.Paste();
        }
        private void AddPage(string DefaultText)
        {
            Panel rtbPnl = new Panel();
            RichTextBox rtbPage = new RichTextBox();

            ///Panel
            rtbPnl.Size = new Size(504, 598);
            rtbPnl.Padding = new Padding(10, 10, 10, 10);
            rtbPnl.Margin = new Padding(10, 10, 10, 10);
            int yPos = (10) + pnlMain.AutoScrollPosition.Y;
            rtbPnl.Location = new Point(_middleX, yPos);
            rtbPnl.BackColor = SystemColors.Window;
            rtbPnl.BorderStyle = BorderStyle.None;
            rtbPnl.AutoScroll = false;
            rtbPnl.Anchor = AnchorStyles.Top;
           
            //rtb
            rtbPage.Dock = DockStyle.Fill;
            rtbPage.Font = this.Font;
            rtbPage.BackColor = SystemColors.Window;
            rtbPage.BorderStyle = BorderStyle.None;
            rtbPage.Size = new Size(482, 576);
            rtbPage.AcceptsTab = true;
            rtbPage.SelectionAlignment = HorizontalAlignment.Left;
            rtbPage.ContentsResized += rtbPage_ContentsResized;
            rtbPage.MouseDown += rtbPage_MouseDown;
            rtbPage.TextChanged += RtbPage_TextChanged;
            rtbPage.KeyPress += rtbPage_KeyPress;
            rtbPage.ScrollBars = RichTextBoxScrollBars.None;
            if(!(string.IsNullOrEmpty(DefaultText)))
                rtbPage.Text = DefaultText;


            _totalPages++;
            _rtbMain = rtbPage;
            _pnlRtb = rtbPnl;
            rtbPnl.Controls.Add(rtbPage);
            pnlMain.Controls.Add(rtbPnl);
        }

        private void rtbPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                KeyPressed = Keys.Enter;
            else if (e.KeyChar == (char)Keys.Back)
                KeyPressed = Keys.Back;
            else
                KeyPressed = Keys.None;
            Saved = false;
            
        }

        void IncreasePageSize()
        {
            _skippingGap = true;
            Panel pnlGap = new Panel();
            pnlGap.Height = _GapHeight;
            pnlGap.Width = _pnlRtb.Width;
            pnlGap.Location = new Point(0, _rtbMain.Height);
            pnlGap.BackColor = pnlMain.BackColor;
            _pnlRtb.Controls.Add(pnlGap);
            pnlGap.BringToFront();
            _rtbMain.Parent.Height += _FullPageHeight;
            _rtbMain.SelectedText = "\n\n";
            _totalPages++;
            _GapPanels.Add(pnlGap);

            _skippingGap = false;
        }
        void DecreasePageSize()
        {
            if (_GapPanels.Count == 0) return;

            _skippingGap = true;

            int lastIndex = _GapPanels.Count - 1;
            Panel lastGap = _GapPanels[lastIndex];

            _pnlRtb.Height -= _FullPageHeight;

            _pnlRtb.Controls.Remove(lastGap);
            _GapPanels.RemoveAt(lastIndex);
            lastGap.Dispose();

            if (_rtbMain.SelectionStart >= 2)
            {
                _rtbMain.Select(_rtbMain.SelectionStart - 2, 2);
                _rtbMain.SelectedText = "";
            }
            _totalPages--;
            _skippingGap = false;
        }

        private void RtbPage_TextChanged(object sender, EventArgs e)
        {
        }

        private void rtbPage_ContentsResized(object sender, ContentsResizedEventArgs e)
        {
            if (_skippingGap) return;

            RichTextBox rtb = (RichTextBox)sender;
            if (rtb == null || _pnlRtb == null) return;

            if (e.NewRectangle.Height > rtb.Height)
                IncreasePageSize();

            else if (_GapPanels.Count > 0 && KeyPressed == Keys.Back)
            {
                Panel lastGap = _GapPanels[_GapPanels.Count - 1];

                if ((e.NewRectangle.Height >= lastGap.Top - 10 && e.NewRectangle.Height <= lastGap.Bottom - 10) || e.NewRectangle.Height <= lastGap.Top - 10)
                {
                    DecreasePageSize();
                }
            }
        }


        private void rtbPage_MouseDown(object sender, EventArgs e)
        {
            _rtbMain = ((RichTextBox)sender);
        }

        private void btnStyle_Click(object sender, EventArgs e)
        {
            Font currentFont = _rtbMain.SelectionFont ?? _rtbMain.Font;
            FontStyle toggledStyle = currentFont.Style ^ (FontStyle)((Control)sender).Tag;

            _rtbMain.SelectionFont = new Font(currentFont, toggledStyle);
            _rtbMain.Focus();
        }

        private void frmWord_Resize(object sender, EventArgs e)
        {
            _middleX = Math.Max(0, (pnlMain.ClientSize.Width - PanelWidth) / 2);
            _pnlRtb.Location = new Point(_middleX, _pnlRtb.Location.Y);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSave sfd = new frmSave(3, _rtbMain, CreatedFile);
            if(sfd.ShowDialog() == DialogResult.OK)
                Saved = true;
        }

        private void btnFontColor_Click(object sender, EventArgs e)
        {
            if (cdFontColor.ShowDialog() == DialogResult.OK)
                _rtbMain.SelectionColor = cdFontColor.Color;
        }

        private void _Save()
        {

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(CreatedFile)
                saveAsToolStripMenuItem_Click(sender, e);

            else
            {
                if (thisType == enSaveTypes.Txt)
                    System.IO.File.WriteAllText(thisFilePath, _rtbMain.Text);
                else
                    _rtbMain.SaveFile(thisFilePath);
                Saved = true;
            }

        }

        private void _Restart()
        {
            _rtbMain.Clear();
            while(_GapPanels.Count != 0)
                DecreasePageSize();

            AddPage(null);
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(Saved)
                _Restart();

            else
            {
                if (MessageBox.Show("Are you sure the file you're using now hasn't been Saved", "Save File Before Exit", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    _Restart();

                else
                    return;

            }
        }
    }

}
