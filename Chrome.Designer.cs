namespace Mini_OS_Project
{
    partial class frmChrome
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
            this.components = new System.ComponentModel.Container();
            this.tcChrome = new System.Windows.Forms.TabControl();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openInANewTabToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openLinkInANewWindowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restoreLastTapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnNewTab = new System.Windows.Forms.Button();
            this.txtSearchBar = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnCloseTab = new System.Windows.Forms.Button();
            this.btnSearchAI = new System.Windows.Forms.Button();
            this.btnYoutube = new System.Windows.Forms.Button();
            this.btnGithub = new System.Windows.Forms.Button();
            this.btnFacebook = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimaize = new System.Windows.Forms.Button();
            this.pnlTittleBar = new System.Windows.Forms.Panel();
            this.btnFill = new System.Windows.Forms.Button();
            this.contextMenuStrip1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcChrome
            // 
            this.tcChrome.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tcChrome.Location = new System.Drawing.Point(0, 40);
            this.tcChrome.Margin = new System.Windows.Forms.Padding(0);
            this.tcChrome.Name = "tcChrome";
            this.tcChrome.SelectedIndex = 0;
            this.tcChrome.Size = new System.Drawing.Size(850, 441);
            this.tcChrome.TabIndex = 0;
            this.tcChrome.SelectedIndexChanged += new System.EventHandler(this.tcChrome_SelectedIndexChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openInANewTabToolStripMenuItem,
            this.openLinkInANewWindowToolStripMenuItem,
            this.restoreLastTapToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(218, 70);
            // 
            // openInANewTabToolStripMenuItem
            // 
            this.openInANewTabToolStripMenuItem.Name = "openInANewTabToolStripMenuItem";
            this.openInANewTabToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.openInANewTabToolStripMenuItem.Text = "Open link in a new tab";
            // 
            // openLinkInANewWindowToolStripMenuItem
            // 
            this.openLinkInANewWindowToolStripMenuItem.Name = "openLinkInANewWindowToolStripMenuItem";
            this.openLinkInANewWindowToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.openLinkInANewWindowToolStripMenuItem.Text = "Open link in a new window";
            // 
            // restoreLastTapToolStripMenuItem
            // 
            this.restoreLastTapToolStripMenuItem.Name = "restoreLastTapToolStripMenuItem";
            this.restoreLastTapToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.restoreLastTapToolStripMenuItem.Text = "Restore Last Tab";
            this.restoreLastTapToolStripMenuItem.Click += new System.EventHandler(this.restoreLastTapToolStripMenuItem_Click);
            // 
            // btnNewTab
            // 
            this.btnNewTab.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewTab.Location = new System.Drawing.Point(742, 414);
            this.btnNewTab.Name = "btnNewTab";
            this.btnNewTab.Size = new System.Drawing.Size(75, 23);
            this.btnNewTab.TabIndex = 0;
            this.btnNewTab.Text = "New Tab";
            this.btnNewTab.UseVisualStyleBackColor = true;
            this.btnNewTab.Click += new System.EventHandler(this.btnNewTab_Click);
            // 
            // txtSearchBar
            // 
            this.txtSearchBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchBar.Location = new System.Drawing.Point(67, 31);
            this.txtSearchBar.Name = "txtSearchBar";
            this.txtSearchBar.Size = new System.Drawing.Size(716, 20);
            this.txtSearchBar.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.Location = new System.Drawing.Point(717, 57);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(66, 20);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnCloseTab
            // 
            this.btnCloseTab.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseTab.Location = new System.Drawing.Point(742, 385);
            this.btnCloseTab.Name = "btnCloseTab";
            this.btnCloseTab.Size = new System.Drawing.Size(75, 23);
            this.btnCloseTab.TabIndex = 3;
            this.btnCloseTab.Text = "Close Tab";
            this.btnCloseTab.UseVisualStyleBackColor = true;
            this.btnCloseTab.Click += new System.EventHandler(this.btnCloseTab_Click);
            // 
            // btnSearchAI
            // 
            this.btnSearchAI.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchAI.Location = new System.Drawing.Point(645, 57);
            this.btnSearchAI.Name = "btnSearchAI";
            this.btnSearchAI.Size = new System.Drawing.Size(66, 20);
            this.btnSearchAI.TabIndex = 4;
            this.btnSearchAI.Text = "AI Mode";
            this.btnSearchAI.UseVisualStyleBackColor = true;
            this.btnSearchAI.Click += new System.EventHandler(this.btnSearchAI_Click);
            // 
            // btnYoutube
            // 
            this.btnYoutube.Location = new System.Drawing.Point(186, 210);
            this.btnYoutube.Name = "btnYoutube";
            this.btnYoutube.Size = new System.Drawing.Size(63, 38);
            this.btnYoutube.TabIndex = 5;
            this.btnYoutube.Tag = "https://youtube.com";
            this.btnYoutube.Text = "Youtube";
            this.btnYoutube.UseVisualStyleBackColor = true;
            this.btnYoutube.Click += new System.EventHandler(this.Bookmark_Click);
            // 
            // btnGithub
            // 
            this.btnGithub.Location = new System.Drawing.Point(391, 210);
            this.btnGithub.Name = "btnGithub";
            this.btnGithub.Size = new System.Drawing.Size(63, 38);
            this.btnGithub.TabIndex = 6;
            this.btnGithub.Tag = "https://github,com";
            this.btnGithub.Text = "Github";
            this.btnGithub.UseVisualStyleBackColor = true;
            this.btnGithub.Click += new System.EventHandler(this.Bookmark_Click);
            // 
            // btnFacebook
            // 
            this.btnFacebook.Location = new System.Drawing.Point(591, 210);
            this.btnFacebook.Name = "btnFacebook";
            this.btnFacebook.Size = new System.Drawing.Size(63, 38);
            this.btnFacebook.TabIndex = 7;
            this.btnFacebook.Tag = "https://Facebook.com";
            this.btnFacebook.Text = "Facebook";
            this.btnFacebook.UseVisualStyleBackColor = true;
            this.btnFacebook.Click += new System.EventHandler(this.Bookmark_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Teal;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.btnFacebook);
            this.tabPage1.Controls.Add(this.btnGithub);
            this.tabPage1.Controls.Add(this.btnYoutube);
            this.tabPage1.Controls.Add(this.btnSearchAI);
            this.tabPage1.Controls.Add(this.btnCloseTab);
            this.tabPage1.Controls.Add(this.btnSearch);
            this.tabPage1.Controls.Add(this.txtSearchBar);
            this.tabPage1.Controls.Add(this.btnNewTab);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(842, 446);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "New Tab";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.Control;
            this.btnClose.Location = new System.Drawing.Point(792, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(25, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMinimaize
            // 
            this.btnMinimaize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimaize.BackColor = System.Drawing.Color.Lime;
            this.btnMinimaize.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnMinimaize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimaize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimaize.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnMinimaize.Location = new System.Drawing.Point(730, 5);
            this.btnMinimaize.Name = "btnMinimaize";
            this.btnMinimaize.Size = new System.Drawing.Size(25, 23);
            this.btnMinimaize.TabIndex = 4;
            this.btnMinimaize.UseVisualStyleBackColor = false;
            this.btnMinimaize.Click += new System.EventHandler(this.btnMinimaize_Click);
            // 
            // pnlTittleBar
            // 
            this.pnlTittleBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTittleBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlTittleBar.Location = new System.Drawing.Point(0, -1);
            this.pnlTittleBar.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTittleBar.Name = "pnlTittleBar";
            this.pnlTittleBar.Size = new System.Drawing.Size(834, 41);
            this.pnlTittleBar.TabIndex = 6;
            this.pnlTittleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseDown);
            this.pnlTittleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseMove);
            this.pnlTittleBar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseUp);
            // 
            // btnFill
            // 
            this.btnFill.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFill.BackColor = System.Drawing.Color.Yellow;
            this.btnFill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFill.Location = new System.Drawing.Point(761, 5);
            this.btnFill.Name = "btnFill";
            this.btnFill.Size = new System.Drawing.Size(25, 23);
            this.btnFill.TabIndex = 3;
            this.btnFill.UseVisualStyleBackColor = false;
            this.btnFill.Click += new System.EventHandler(this.btnFill_Click);
            // 
            // frmChrome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 481);
            this.Controls.Add(this.btnMinimaize);
            this.Controls.Add(this.btnFill);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tcChrome);
            this.Controls.Add(this.pnlTittleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmChrome";
            this.Text = "Chrome";
            this.Load += new System.EventHandler(this.frmChrome_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcChrome;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem openInANewTabToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openLinkInANewWindowToolStripMenuItem;
        private System.Windows.Forms.Button btnNewTab;
        private System.Windows.Forms.TextBox txtSearchBar;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnCloseTab;
        private System.Windows.Forms.Button btnSearchAI;
        private System.Windows.Forms.Button btnYoutube;
        private System.Windows.Forms.Button btnGithub;
        private System.Windows.Forms.Button btnFacebook;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ToolStripMenuItem restoreLastTapToolStripMenuItem;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMinimaize;
        private System.Windows.Forms.Panel pnlTittleBar;
        private System.Windows.Forms.Button btnFill;
    }
}