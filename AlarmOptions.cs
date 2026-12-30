using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_OS_Project
{
    public partial class frmAlarmOptions : Form
    {
        public int Hours;
        public int Minutes;
        public bool Am;
        public bool Once;
        public int WeekDays;
        public string AlarmName;

        public frmAlarmOptions(int Hours = 1, int Minutes = 0, bool Am = true, bool Once = true, int WeekDays = 0, string AlarmName = "")
        {
            InitializeComponent();
            
            this.Hours = Hours;
            this.Minutes = Minutes;
            this.Am = Am;
            this.Once = Once;
            this.WeekDays = WeekDays;
            this.AlarmName = AlarmName;

            cbSat.Tag = 1;
            cbSun.Tag = 2;
            cbMon.Tag = 4;
            cbTue.Tag = 8;
            cbWed.Tag = 16;
            cbThr.Tag = 32;
            cbFri.Tag = 64;
        }

        private void rbCustom_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCustom.Checked)
            {
                pnlDays.Visible = true;
                Once = false;
            }
        }

        private void rbOnce_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOnce.Checked)
            {
                pnlDays.Visible = false;
                Once = true;
            }
        }

        private void rbAM_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAM.Checked)
            {
                lblMidday.Text = "AM";
                Am = true;
            }
        }

        private void rbPM_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPM.Checked)
            {
                lblMidday.Text = "PM";
                Am = false;
            }
        }
        private bool CheckedAnyBoxes()
        {
            if(Once == false)
                foreach (CheckBox cb in pnlDays.Controls)
                {
                    if(cb.Checked == true)
                    {
                        return true;
                    }
                }
            return false;
        }
        private void btnDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAlarmName.Text))
            {
                errorProvider1.SetError(txtAlarmName, "Alarm Name Is Requried");
                return;
            }
            else if(CheckedAnyBoxes() == false && Once == false)
            {
                errorProvider1.SetError(pnlDays, "You Must Choose At Least One Day");
                return;
            }
            else
            {
                AlarmName = txtAlarmName.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void cbCheckedChanged(object sender, EventArgs e)
        {
            WeekDays = WeekDays ^ (int)((CheckBox)sender).Tag;
        }

        private void nudHours_ValueChanged(object sender, EventArgs e)
        {
            Hours = (int)nudHours.Value;
        }

        private void nudMinutes_ValueChanged(object sender, EventArgs e)
        {
            Minutes = (int)nudMinutes.Value;
        }

        private void frmAlarmOptions_Load(object sender, EventArgs e)
        {
            if (Hours <= 12)
                nudHours.Value = Hours;
            else
                nudHours.Value = (Hours - 12);
            nudMinutes.Value = Minutes;
            txtAlarmName.Text = AlarmName;
            if (!Am)
                rbPM.Checked = true;
            if(!Once)
            {
                rbCustom.Checked = true;
                foreach(CheckBox cb in pnlDays.Controls)
                {
                    if ((((int)cb.Tag) & WeekDays) != 0)
                        cb.Checked = true;
                }
            }
        }
    }
}
