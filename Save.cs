using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using Mini_OS_Project.Properties;
using System.Drawing.Imaging;

namespace Mini_OS_Project
{
    public enum enSaveTypes
    {
        Txt = 1,
        Rtb = 2,
        Png = 4,
        Bmp = 8,
        //alarm = 32,
    }
    public partial class frmSave : Form
    {
        private int Types;
        private bool NewFile;
        public string vFileName = ""; //virtual file name
        public int Type = 0;
        private string vPath = "";//virtual path
        private dynamic SavedFile;
        private bool GettingBack = false;
        private readonly string StoragePath = Path.Combine(Application.StartupPath, "Storage");
        private readonly string ImageStoragePath = Path.Combine(Application.StartupPath, @"Storage\Images");

        private string ThisPC = @"\This PC.txt";
        private void fillcbTypes(int SaveType)
        {
            for (int i = 0; i < 6; i++)
            {
                if((SaveType & (1<< i)) != 0)
                {
                    enSaveTypes Type = ((enSaveTypes)(1 << i));
                    cbTypes.Items.Add(Type.ToString());
                    cbTypes.SelectedIndex = 0;
                }
            }
        }

        public frmSave(int SaveTypes, dynamic File, bool NewFile)
        {
            InitializeComponent();
            fillcbTypes(SaveTypes);
            Types = SaveTypes;
            if (SaveTypes >= 4)
                this.Text = "Save Drawing";
            
            else
                this.Text = "Save Text";
            SavedFile = File;
            this.NewFile = NewFile;
        }
        bool HaveValidExt(string File)
        {
            if(File.Length < 5 )
                return false;

            string ext = File.Substring(File.Length - 4);
            
            for (int i = 0; i < 6; i++)
            {
                if ((Types & (1 << i)) == 0) continue;

                enSaveTypes Type = ((enSaveTypes)(1 << i));
                if (ext == ('.' + Type.ToString()))
                {
                    this.Type = ((int)Type);
                    return true;
                }
            }

            return false;
        }

        private void cbTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HaveValidExt(txtFile.Text))
                txtFile.Text = txtFile.Text.Remove(txtFile.Text.Length - 4);

            txtFile.Text += '.' + cbTypes.Text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (HaveValidExt(txtFile.Text) == true)
            {
                string FilePath = (Type & 3) != 0 ? StoragePath : ImageStoragePath;
                FilePath += @"\" + txtFile.Text;
                _Save(SavedFile, FilePath, (enSaveTypes)Type, NewFile);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

            else
                errExt.SetError(txtFile, "You must choose a valid extension");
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
                _OpenFolder((StoragePath + @"\" + (string)clickedItem.Tag));
                if (GettingBack == false)
                    vPath += "#//#" + (string)clickedItem.Tag;
                return;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void _OpenFolder(string FolderTextProperties)
        {
            if (GettingBack)
                vPath = vPath.Substring(0, vPath.LastIndexOf("#//#"));

            lvExplorer.Items.Clear();
            //File.WriteAllText("D:\\C# Projects\\Level 1\\Mini OS Project\\txest.txt", "Is that working");
            //Properties File #//# File Name In The virtual explorer #//# its type
            string line;
            StreamReader sr = new StreamReader(FolderTextProperties);
            line = sr.ReadLine();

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
        private void lvExplorer_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void frmSave_Load(object sender, EventArgs e)
        {
            vPath = "This PC" + ".txt";
            _OpenFolder(StoragePath + ThisPC);
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (vPath.Length != 11)//At This PC.txt; I know that's so bad, and the readability is horrible but I won't making a whole architicture for that
            {
                string[] BackPosition;
                BackPosition = vPath.Split(new string[] { "#//#" }, StringSplitOptions.None);
                GettingBack = true;
                _OpenFolder((StoragePath + @"\" + BackPosition[BackPosition.Length - 2]));
                GettingBack = false;
            }
        }
        //file path = images place or the storage

        private void _SaveFilePathInStorage(string Type)
        {
            vFileName = txtFile.Text;
            string SaveFolder = vPath.Substring(vPath.LastIndexOf("#//#") + 4);
            string StorageFile = StoragePath + @"\" + SaveFolder;

            StreamWriter sr = new StreamWriter(StorageFile, append: true);
            
            sr.WriteLine(vFileName + "#//#" + vFileName.Substring(0, vFileName.Length - Type.ToString().Length-1) + "#//#" + Type);//vfilename stored twice for scalability (future feature)
            sr.Close();
        }
        private void _Save(dynamic File, string FilePath, enSaveTypes SaveType, bool NewFile = true)
        {
            //FilePath is a real file path
            if (System.IO.File.Exists(FilePath) && NewFile)
            {
                errExt.SetError(txtFile, (vFileName + " Already Exists. Choose Another Name"));
                return;
            }

            if (SaveType == enSaveTypes.Png || SaveType == enSaveTypes.Bmp)
            {
                ImageFormat format = SaveType == enSaveTypes.Png ? ImageFormat.Png : ImageFormat.Bmp;
                Bitmap Image = (Bitmap)File;
                Image.Save(FilePath, format);
                _SaveFilePathInStorage(SaveType.ToString());
            }

            else
            {
                RichTextBox rtb = (RichTextBox)File;

                if (SaveType == enSaveTypes.Rtb)
                {
                    rtb.SaveFile(FilePath);
                }
                else
                {
                    Text = rtb.Text;
                    System.IO.File.WriteAllText(FilePath, rtb.Text);
                }
                _SaveFilePathInStorage(SaveType.ToString());
            }

        }
    }
}
