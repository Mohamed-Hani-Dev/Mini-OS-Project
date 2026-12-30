using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace Mini_OS_Project
{
    public partial class frmChrome : Form
    {
        private TabPage DeletedTab;
        private bool Filled = false;

        public frmChrome()
        {
            InitializeComponent();
            AddNewTab();
        }

        private bool _dragging;
        private Point _dragStart;

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragStart = e.Location;
                this.BringToFront();
            }
        }

        private void pnlTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                this.Left += e.X - _dragStart.X;
                this.Top += e.Y - _dragStart.Y;
            }
        }

        private void pnlTitleBar_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void AddNewTab()
        {
            TabPage newTab = new TabPage("New Tab");
            newTab.UseVisualStyleBackColor = false;
            newTab.BackColor = Color.Teal;

            // Search Bar
            TextBox txtSearchBar = new TextBox();
            txtSearchBar.Name = "txtSearchBar";
            txtSearchBar.Size = new Size(newTab.Width - 134, 26);
            txtSearchBar.Font = new Font(txtSearchBar.Font.FontFamily, 12f);
            txtSearchBar.Location = new Point(67, 20);
            txtSearchBar.BackColor = Color.White;
            txtSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchBar.KeyDown += txtSearchBar_KeyDown;
            newTab.Controls.Add(txtSearchBar);

            // Live Web Browser inside the tab
            WebView2 browser = new WebView2();
            browser.Name = "webBrowser";
            browser.Location = new Point(0, 65);
            browser.Size = new Size(newTab.Width, newTab.Height - 65);
            browser.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            newTab.Controls.Add(browser);

            // Add & Focus the New Tab
            newTab.ContextMenuStrip = contextMenuStrip1;
            tcChrome.TabPages.Add(newTab);
            tcChrome.SelectedTab = newTab;
            txtSearchBar.Focus();
        }

        private void txtSearchBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Search();
            }
        }

        private bool CheckDomain(string url)
        {
            if (url.Contains(" "))
            {
                return false;
            }

            string testUrl = url;
            if (!testUrl.StartsWith("http://") && !testUrl.StartsWith("https://"))
            {
                testUrl = "https://" + testUrl;
            }

            Uri uriResult;
            if (Uri.TryCreate(testUrl, UriKind.Absolute, out uriResult))
            {
                if (uriResult.Host.Contains(".") || uriResult.Host.ToLower() == "localhost")
                {
                    return true;
                }
            }

            return false;
        }

        private async void Search(bool AI = false)
        {
            if (tcChrome.SelectedTab == null)
                return;

            TextBox activeSearchBar = (TextBox)tcChrome.SelectedTab.Controls["txtSearchBar"];
            if (!string.IsNullOrWhiteSpace(activeSearchBar.Text))
            {
                string url = activeSearchBar.Text.Trim();
                if (!CheckDomain(url))
                {
                    url = Uri.EscapeDataString(url);
                    url = url.Insert(0, "https://google.com");
                    if (AI == true)
                        url += "&udm=50";
                }
                else if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                    url = url.Insert(0, "https://");


                WebView2 activeBrowser = (WebView2)tcChrome.SelectedTab.Controls["webBrowser"];
                await activeBrowser.EnsureCoreWebView2Async();
                tcChrome.SelectedTab.Text = activeSearchBar.Text;
                activeBrowser.CoreWebView2.Navigate(url);
            }
        }

        private void btnNewTab_Click(object sender, EventArgs e)
        {
            AddNewTab();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void btnCloseTab_Click(object sender, EventArgs e)
        {
            if (tcChrome.SelectedTab != null)
            {
                if (DeletedTab != null)
                    DeletedTab.Dispose();

                DeletedTab = tcChrome.SelectedTab;
                tcChrome.TabPages.Remove(DeletedTab);
            }

            if (tcChrome.TabPages.Count == 0)
            {
                if (DeletedTab != null)
                    DeletedTab.Dispose();

                this.Close();
            }
        }

        private void btnSearchAI_Click(object sender, EventArgs e)
        {
            Search(true);
        }

        private void Bookmark_Click(object sender, EventArgs e)
        {
            Button clickedBtn = (Button)sender;
            if (tcChrome.SelectedTab == null)
            {
                AddNewTab();
            }

            TextBox activeSearchBar = (TextBox)tcChrome.SelectedTab.Controls["txtSearchBar"];
            activeSearchBar.Text = clickedBtn.Text;
            Search();
        }

        private void restoreLastTapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DeletedTab != null && !DeletedTab.IsDisposed)
            {
                tcChrome.TabPages.Add(DeletedTab);
                tcChrome.SelectedTab = DeletedTab;
                tcChrome.SelectedTab.Focus();
                DeletedTab = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (DeletedTab != null)
            {
                DeletedTab.Dispose();
            }
            this.Close();
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            if (Filled == false)
            {
                if (this.Parent != null)
                {
                    this.Size = this.Parent.ClientSize;
                }
                else
                {
                    this.Size = Screen.FromControl(this).WorkingArea.Size;
                }
                this.Location = new Point(0, 0);
            }
            else
            {
                this.Size = new Size(850, 450);
            }
            Filled = !Filled;
        }

        private void btnMinimaize_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void tcChrome_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void frmChrome_Load(object sender, EventArgs e)
        {
            // Search Button
            Button btnSearch = new Button();
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(90, 35);
            btnSearch.BackColor = Color.White;
            btnSearch.Click += btnSearch_Click;
            pnlTittleBar.Controls.Add(btnSearch);
            btnSearch.Location = new Point(23, 5);

            // New Tab Button
            Button btnNewTab = new Button();
            btnNewTab.FlatStyle = FlatStyle.Flat;
            btnNewTab.FlatAppearance.BorderSize = 1;
            btnNewTab.Text = "New Tab";
            btnNewTab.Size = new Size(90, 35);
            btnNewTab.BackColor = Color.White;
            btnNewTab.Click += btnNewTab_Click;
            pnlTittleBar.Controls.Add(btnNewTab);
            btnNewTab.Location = new Point(245, 5);

            // Close Tab Button
            Button btnCloseTab = new Button();
            btnCloseTab.FlatStyle = FlatStyle.Flat;
            btnCloseTab.FlatAppearance.BorderSize = 1;
            btnCloseTab.Text = "Close Tab";
            btnCloseTab.Size = new Size(90, 35);
            btnCloseTab.BackColor = Color.White;
            btnCloseTab.Click += btnCloseTab_Click;
            pnlTittleBar.Controls.Add(btnCloseTab);
            btnCloseTab.Location = new Point(347, 5);

            // AI Mode Button
            Button btnSearchAI = new Button();
            btnSearchAI.FlatStyle = FlatStyle.Flat;
            btnSearchAI.FlatAppearance.BorderSize = 1;
            btnSearchAI.Text = "AI Mode";
            btnSearchAI.Size = new Size(90, 35);
            btnSearchAI.BackColor = Color.White;
            btnSearchAI.Click += btnSearchAI_Click;
            pnlTittleBar.Controls.Add(btnSearchAI);
            btnSearchAI.Location = new Point(130, 5);
        }
    }
}
