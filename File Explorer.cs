using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Mini_OS_Project
{
    public partial class File_Explorer : Form
    {
        private readonly string StoragePath = Path.Combine(Application.StartupPath, "Storage");
        private readonly string ImageStoragePath = Path.Combine(Application.StartupPath, @"Storage\Images");

        private string ThisPC = "\\This PC.txt";
        private string Position = "";// Virtual Position | Have Virtual Folders Text Properties File Pathes
        private string CurrentFolder;
        private bool GettingBack = false;
        private enum enTypes 
        {
            Folder = 0,
            Txt,
            PNG,
            Rtb
         }
        public File_Explorer()
        {
            InitializeComponent();
        }
        private string _GetTxtFromFile(string filepath)
        {
            return File.Exists(filepath) ? File.ReadAllText(filepath) : string.Empty;
        }

        private void _OpenApp(Form App)
        {
            frmWindows Parent = (frmWindows) this.Parent.Parent;
            Parent.OpenApp(App);
        }
        private void _OpenFolder(string FolderTextProperties)
        {
            if(GettingBack)
                Position = Position.Substring(0, Position.LastIndexOf("#//#"));

            lvExplorer.Items.Clear();
            //File.WriteAllText("D:\\C# Projects\\Level 1\\Mini OS Project\\txest.txt", "Is that working");
            //Properties File #//# File Name In The virtual explorer #//# its type
            string line;
            StreamReader sr = new StreamReader(FolderTextProperties);
            line = sr.ReadLine();
            CurrentFolder = FolderTextProperties;
            while (line != null)
            {
                string[] Properties = line.Split(new string[] { "#//#" }, StringSplitOptions.None);
                ListViewItem Item = new ListViewItem(Properties[1]);
                Item.Tag = Properties[0];
                Item.ImageIndex = 0;// if png || bmp if txt or rtb
                Item.SubItems.Add(Properties[2]);
                lvExplorer.Items.Add(Item);
                line = sr.ReadLine();
            }
            sr.Close();
        }

        private void _OpenFile(ListViewItem File, string Type)
        {

            if (Type == "Png" || Type == "Bmp")
            {
                enSaveTypes SaveType = Type == "Png" ? enSaveTypes.Png : enSaveTypes.Bmp;
                frmPaint Paint = new frmPaint((ImageStoragePath + @"\"+(string)File.Tag), false, SaveType);
                _OpenApp(Paint);
            }
            else if(Type == "Txt" || Type == "Rtb")
            {
                string text = _GetTxtFromFile((StoragePath+@"\"+(string)File.Tag));
                enSaveTypes type = Type == "Txt" ? enSaveTypes.Txt : enSaveTypes.Rtb;
                frmWord Word = new frmWord(text, false, StoragePath + @"\" + (string)File.Tag, type);
                _OpenApp(Word);
            }
        }
        public void Refresh()
        {
            _OpenFolder(CurrentFolder);
        }

        private void File_Explorer_Load(object sender, EventArgs e)
        {
            Position = "This PC"+ ".txt";
            _OpenFolder(StoragePath + ThisPC);
            lvExplorer.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void lvExplorer_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ListViewItem clickedItem = lvExplorer.GetItemAt(e.X, e.Y);
            string Type;
            Type = clickedItem.SubItems[1].ToString();
            Match match = Regex.Match(Type, @"ListViewSubItem:\s*\{([^}]+)\}");
            Type = match.Groups[1].Value;

            if (Type == "Folder")
            {
                _OpenFolder((StoragePath + "\\" + (string)clickedItem.Tag));
                if (GettingBack == false)
                    Position += "#//#" + (string)clickedItem.Tag;
                return;
            }

            // else if not if
            if (clickedItem != null && e.Button == MouseButtons.Left)
                _OpenFile(clickedItem, Type);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (Position.Length != 11)
            {
                string[] BackPosition;
                BackPosition = Position.Split(new string[] { "#//#" }, StringSplitOptions.None);
                GettingBack = true;
                _OpenFolder((StoragePath + "//" + BackPosition[BackPosition.Length - 2]));
                GettingBack = false;
            }
        }

        private void btnForward_Click(object sender, EventArgs e)
        {

        }

        private void _SaveFilePathInStorage()
        {
            StreamWriter sr = new StreamWriter(CurrentFolder, append: true);

            sr.WriteLine("NewFolder" + "#//#" + "NewFolder" + "#//#Folder");//vfilename stored twice for scalability (future feature)
            sr.Close();
        }
        private void _SaveNewFolder()
        {
            string FolderPath = StoragePath + @"\NewFolder";

            //FilePath is a real file path
            System.IO.File.WriteAllText(FolderPath, "");
            _SaveFilePathInStorage();
            Refresh();
        }
        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Refresh();
        }

        private void folderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SaveNewFolder();
        }

        private void textFileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
