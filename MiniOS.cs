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
    public partial class frmWindows : Form
    {
        private bool Moving = false;
        public frmWindows()
        {
            InitializeComponent();
        }
        public void OpenApp(Form App)
        {
            App.TopLevel = false;
            App.FormBorderStyle = FormBorderStyle.FixedSingle;// can I make a custom title bar and border style
            App.Font = new Font("Segoe UI", 10F);
            App.LocationChanged += App_LocationChanged;
            pnlDesktop.Controls.Add(App);
            App.BringToFront();
            App.Show();
        }

        private void App_LocationChanged(object sender, EventArgs e)
        {

            if (Moving)
                return;

            Form App = ((Form)sender);
            App.BringToFront();
            if (App.Location.X < 0 || App.Location.X + App.Width > pnlDesktop.Width)
            {
                Moving = true;
                App.Location = new Point(0,0);
                Moving = false;
            }

            if(App.Location.Y < 0 || App.Location.Y + App.Height > pnlDesktop.Height)// Above || Below
            {
                Moving = true;
                App.Location = new Point(0,0);
                Moving = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            File_Explorer file = new File_Explorer();
            OpenApp(file);

            // Example: hook a custom title bar panel (pnlTitleBar) inside frmChrome
            // Make sure pnlTitleBar is public or internal, or wire it inside frmChrome


        }

        private void pnlDesktop_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnFileExplorer_Click(object sender, EventArgs e)
        {
            File_Explorer App = new File_Explorer();
            OpenApp(App);
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            frmWord App = new frmWord(NewFile: true);
            OpenApp(App);
        }

        private void btnPaint_Click(object sender, EventArgs e)
        {
            frmPaint App = new frmPaint(NewImage: true);
            OpenApp(App);
        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            frmChrome App = new frmChrome();
            OpenApp(App);
        }

        private void btnClock_Click(object sender, EventArgs e)
        {
            frmClock App = new frmClock();
            OpenApp(App);
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            frmCalculator App = new frmCalculator();
            OpenApp(App);
        }
    }
}
