using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;

namespace Mini_OS_Project
{
    public partial class frmClock : Form
    {
        //__________________Alarm Variables__________________
        private int Hours;
        private int Minutes;
        private bool Am;
        private bool Once;
        private int WeekDays = 0;
        private string AlarmName = "";
        private enWeekDays FirstDay;
        private List<stAlarm> Alarms = new List<stAlarm>();
        private enum enWeekDays
        {
            Saturday = 1,
            Sunday = 2,
            Monday = 4,
            Tuseday = 8,
            Wednesday = 16,
            Thrusday = 32,
            Friday = 64
        }
        //_______________________________________________________

        //____________________Stopwatch Variables________________
        private Stopwatch Stopwatch = new Stopwatch();
        private TimeSpan ts = new TimeSpan();
        private bool IsRunning = false;
        private TimeSpan tsTimer = new TimeSpan();

        //_______________________________________________________
        //______________________Form Events______________________
        public frmClock()
        {
            InitializeComponent();
            btnAddAlarm.BringToFront();
        }
        private void frmClock_Load(object sender, EventArgs e)
        {
            int middlex = Math.Max(0, (flpAlarms.Size.Width - btnAddAlarm.Width) / 2);
            btnAddAlarm.Location = new Point(middlex, btnAddAlarm.Location.Y);
            
            lblClock.Text = DateTime.Now.ToString(@"hh\:mm\:ss");

            //stopwatch
            middlex = Math.Max(0, (tpStopwatch.Size.Width - lblStopwatch.Width) / 2);
            lblStopwatch.Location = new Point(middlex, lblStopwatch.Location.Y);

            middlex = Math.Max(0, (tpStopwatch.Size.Width - flpLaps.Width) / 2);
            flpLaps.Location = new Point(middlex, flpLaps.Location.Y);

            middlex = Math.Max(0, (tpStopwatch.Size.Width - btnStart.Width) / 2);
            btnStart.Location = new Point(middlex, btnStart.Location.Y);

            //Timer
            middlex = Math.Max(0, (tpTimer.Size.Width - btnTimer.Width) / 2);
            btnTimer.Location = new Point(middlex, btnStart.Location.Y);
            tmrClock.Enabled = true;


            middlex = Math.Max(0, (tpTimer.Size.Width - lblTimer.Width) / 2);
            lblTimer.Location = new Point(middlex, lblTimer.Location.Y);

            //Clock
            middlex = Math.Max(0, (tpClock.Size.Width - lblClock.Width) / 2);
            lblClock.Location = new Point(middlex, lblClock.Location.Y);

            //Taps
            foreach (Panel pnl in flpAlarms.Controls)
                pnl.Width = flpAlarms.Width - 25;
        }

        private void frmClock_Resize(object sender, EventArgs e)
        {
            if (!((tcClock.Width - 25) < 0))
            {
                int middlex = Math.Max(0, (flpAlarms.Size.Width - btnAddAlarm.Width) / 2);
                btnAddAlarm.Location = new Point(middlex, btnAddAlarm.Location.Y);
                if (tcClock.TabCount > 0)
                {
                    int tabWidth = (tcClock.Width - 25) / tcClock.TabCount;
                    tcClock.ItemSize = new Size(tabWidth, tcClock.ItemSize.Height);
                }
                flpAlarms.Width = tcClock.Width - 25;
                foreach (Panel pnl in flpAlarms.Controls)
                    pnl.Width = flpAlarms.Width - 25;

                //stopwatch
                middlex = Math.Max(0, (tpStopwatch.Size.Width - lblStopwatch.Width) / 2);
                lblStopwatch.Location = new Point(middlex, lblStopwatch.Location.Y);

                middlex = Math.Max(0, (tpStopwatch.Size.Width - flpLaps.Width) / 2);
                flpLaps.Location = new Point(middlex, flpLaps.Location.Y);

                middlex = Math.Max(0, (tpStopwatch.Size.Width - btnStart.Width) / 2);
                btnStart.Location = new Point(middlex, btnStart.Location.Y);

                //Timer
                middlex = Math.Max(0, (tpTimer.Size.Width - btnTimer.Width) / 2);
                btnTimer.Location = new Point(middlex, btnStart.Location.Y);


                middlex = Math.Max(0, (tpTimer.Size.Width - lblTimer.Width) / 2);
                lblTimer.Location = new Point(middlex, lblTimer.Location.Y);

                //Clock
                middlex = Math.Max(0, (tpClock.Size.Width - lblClock.Width) / 2);
                lblClock.Location = new Point(middlex, lblClock.Location.Y);
            }
        }

        //______________________Alarm Events And Functions________
        private void UpdateTimer()
        {
            tmrAlarm.Enabled = false;
            if (Alarms.Count != 0)
            {
                double ms = (Alarms[0].RingDate - DateTime.Now).TotalMilliseconds;
                tmrAlarm.Interval = Math.Max(1, (int)Math.Min(ms, int.MaxValue));
                tmrAlarm.Enabled = true;
                tmrAlarm.Tag = Alarms[0];
            }
        }

        private void AddAlarmToList(stAlarm Alarm, int low = 0, int high = -2)
        {
            if (high == -2)
                high = Alarms.Count - 1;

            if (low > high)
            {
                Alarms.Insert(low, Alarm);
                UpdateTimer();

                return;
            }


            int mid = (low + high) / 2;

            if (Alarms[mid].RingDate > Alarm.RingDate)
                AddAlarmToList(Alarm, low, mid - 1);

            else if (Alarms[mid].RingDate < Alarm.RingDate)
                AddAlarmToList(Alarm, mid + 1, high);

            else if (Alarms[mid].RingDate == Alarm.RingDate)
                return;//no dup alarms
        }
        
        private void AddAlarm(bool Once, bool Am, int Hours, int Minutes, string AlarmName, int WeekDays, Panel ParentPanel, Button btn)
        {
            int Hours24;
            if (Hours == 12)
            {
                if (Am == true)
                    Hours24 = 0;
                else
                    Hours24 = 12;
            }

            else
                Hours24 = Am == true ? Hours : Hours + 12;

            DateTime dt = new DateTime();
            TimeSpan ts = new TimeSpan(Hours24,Minutes,0);
            dt = DateTime.Today.Add(ts);
            
            if (dt <= DateTime.Now &&  Once == true)
            {
                ts = new TimeSpan(Hours24 + 24, Minutes, 0);
                dt = DateTime.Today.Add(ts);
            }


            stAlarm Alarm;
            Alarm.RingDate = dt;
            Alarm.Name = AlarmName;
            Alarm.Days = WeekDays;
            Alarm.Once = Once;
            Alarm.Enabled = true;
            Alarm.ParentPanel = ParentPanel;
            btn.Tag = Alarm;

            if(Once == false)
                UpdateRepetitiveAlarm(Alarm);
            else
                AddAlarmToList(Alarm);
        }

        private string GetStringAlarm()
        {
            string str = "";
            if (Hours.ToString().Length == 1)
                str = "0" + Hours.ToString();
            else
                str = Hours.ToString();

            if (Minutes.ToString().Length == 1)
                str += ":0" + Minutes.ToString();
            else
                str += ":" + Minutes.ToString();

            return str;
        }

        private string GetStringDays()
        {
            if(WeekDays == 127)
                return "Daily";

            int From = 0;
            int To = 0;
            bool Chain = true;
            int UnCalcedDays = WeekDays;
            string StringDays = "";

            for (int i = 0; i < 7; i++)
            {
                enWeekDays day = ((enWeekDays)(1 << i));
                if ((WeekDays & (int)day) != 0)
                {
                    if (From == 0)
                        From = (int)(day);

                    To = (int)(day);
                    UnCalcedDays -= (int)day;
                    StringDays += (day).ToString() + " ";
                }
                else if (To != 0)
                {
                    if (UnCalcedDays == 0 && Chain == true && From != To)
                    {
                        FirstDay = (enWeekDays)From;
                        enWeekDays ToName = (enWeekDays)To;
                        return (FirstDay).ToString() + " To " + (ToName).ToString();
                    }
                    else
                        Chain = false;
                }
            }
            return StringDays;
        }

        private void DeleteAlarm(stAlarm Alarm)
        {
            Panel pnl = Alarm.ParentPanel;
            pnl.Dispose();
            RemoveAlarmFromList(Alarm);
        }
        private void EditAlarm(EventArgs e, stAlarm Alarm)
        {
            bool Am = Alarm.RingDate.Hour > 12 ? false : true;// Make it >=
            frmAlarmOptions AlarmOptions = new frmAlarmOptions(Alarm.RingDate.Hour, Alarm.RingDate.Minute, Am, Alarm.Once, Alarm.Days, Alarm.Name);
            if(AlarmOptions.ShowDialog() == DialogResult.OK)
            {
                DeleteAlarm(Alarm);

                Hours = AlarmOptions.Hours;
                Minutes = AlarmOptions.Minutes;
                Am = AlarmOptions.Am;
                Once = AlarmOptions.Once;
                WeekDays = AlarmOptions.WeekDays;
                AlarmName = AlarmOptions.AlarmName;
                Button btn = new Button();

                foreach (Control ctrl in Alarm.ParentPanel.Controls)
                    if(ctrl is Button)
                        btn = ((Button)(ctrl));

                PaintAlarmPanel(e, Alarm.Enabled);
            }
        }
        private void PaintAlarmPanel(EventArgs e, bool Enabeld = true)
        {
            Panel pnlAlarm = new Panel();
            Label lblTime = new Label();
            Label lblDays = new Label();
            Label lblMidday = new Label();
            Button btnEnable = new Button();

            pnlAlarm.Width = flpAlarms.ClientSize.Width - 10;
            pnlAlarm.Height = 70;
            pnlAlarm.BorderStyle = BorderStyle.FixedSingle;
            pnlAlarm.Margin = new Padding(10, 10, 10, 10);
            pnlAlarm.Click += PnlAlarm_Click;
            pnlAlarm.ContextMenuStrip = cms;

            lblTime.Text = GetStringAlarm();
            lblTime.Font = new Font(lblTime.Font.FontFamily, 18);
            lblTime.Location = new Point(11, 11);
            lblTime.AutoSize = true;

            lblMidday.Text = Am == true ? "AM" : "PM";
            lblMidday.Location = new Point(lblTime.Location.X + 75, lblTime.Location.Y + 15);

            lblDays.Text = Once == true ? "Once" + " | " : GetStringDays() + " | ";
            lblDays.Text += " " + AlarmName;
            lblDays.Location = new Point(lblTime.Location.X + 3, lblTime.Location.Y + 32);
            lblDays.AutoSize = true;

            btnEnable.Text = "Turn Off";
            btnEnable.Width = 73;
            btnEnable.Location = new Point(lblTime.Location.X + 322, lblTime.Location.Y + 9);
            btnEnable.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEnable.Click += btnEnable_Click;

            pnlAlarm.Controls.Add(lblTime);
            pnlAlarm.Controls.Add(lblMidday);
            pnlAlarm.Controls.Add(lblDays);
            pnlAlarm.Controls.Add(btnEnable);

            flpAlarms.Controls.Add(pnlAlarm);
            AddAlarm(Once, Am, Hours, Minutes, AlarmName, WeekDays, pnlAlarm, btnEnable);
            frmClock_Resize(this, e);

            if (Enabeld == false)
                foreach (Control ctrl in pnlAlarm.Controls)
                    if (ctrl is Button)
                        Disable(((Button)ctrl));
        }
        private void btnAddAlarm_Click(object sender, EventArgs e)
        {
            frmAlarmOptions AlarmOptions = new frmAlarmOptions();

            if (AlarmOptions.ShowDialog() == DialogResult.OK)
            {
                Hours = AlarmOptions.Hours;
                Minutes = AlarmOptions.Minutes;
                Am = AlarmOptions.Am;
                Once = AlarmOptions.Once;
                WeekDays = AlarmOptions.WeekDays;
                AlarmName = AlarmOptions.AlarmName;

                PaintAlarmPanel(e);
            }
        }
        private void PnlAlarm_Click(object sender, EventArgs e)
        {
            Panel pnl = ((Panel)sender);
            Button btn = new Button();
            foreach(Control ctrl in pnl.Controls)
                if(ctrl is Button)
                    btn = ((Button)ctrl);

            stAlarm Alarm = ((stAlarm)btn.Tag);
            EditAlarm(e, Alarm);
        }

        private void RemoveAlarmFromList(stAlarm Alarm)
        {
            Alarms.Remove(Alarm);
            UpdateTimer();
        }

        private void Enable(Button btn)
        {
            Panel pnl = new Panel();
            pnl = ((stAlarm)(btn.Tag)).ParentPanel;
            foreach (Control ctrl in pnl.Controls)
                if (!(ctrl is Button))
                    ctrl.Enabled = true;
            btn.Text = "Turn Off";
            stAlarm Alarm = ((stAlarm)(btn.Tag));
            Alarm.Enabled = true;
            btn.Tag = Alarm;
            if(Alarm.RingDate <= DateTime.Now)
            {
                if (Alarm.Once == true)
                {
                    TimeSpan ts = Alarm.RingDate.TimeOfDay;
                    Alarm.RingDate = DateTime.Today;
                    Alarm.RingDate = Alarm.RingDate.Add(ts);
                }
                else
                {
                    UpdateRepetitiveAlarm(Alarm);
                    return;
                }
            }
            AddAlarmToList(Alarm);
        }

        private void Disable(Button btn)
        {
            Panel pnl = new Panel();
            pnl = ((stAlarm)(btn.Tag)).ParentPanel;
            foreach (Control ctrl in pnl.Controls)
                if (!(ctrl is Button))
                    ctrl.Enabled = false;
            btn.Text = "Turn On";

            stAlarm Alarm = ((stAlarm)(btn.Tag));
            RemoveAlarmFromList(Alarm);
            Alarm.Enabled = false;
            btn.Tag = Alarm;
        }

        private void btnEnable_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            Panel ParentPanel = ((stAlarm)(btn.Tag)).ParentPanel;
            if (btn.Text == "Turn Off")
                Disable(btn);

            else
                Enable(btn);
        }

        private void UpdateRepetitiveAlarm(stAlarm sAlarm)
        {
            int Today = (((int)DateTime.Now.DayOfWeek + 1) % 7);
            int Days = 1;

            if (1 << Today == sAlarm.Days)
            {
                DateTime DT = sAlarm.RingDate.AddDays(7);
                stAlarm NewAlarm = sAlarm;
                NewAlarm.RingDate = DT;
                Alarms.Remove(sAlarm);
                AddAlarmToList(NewAlarm); 
                return;
            }

            for (int i = (Today + 1) % 7; i < 7; i++)
            {
                enWeekDays day = ((enWeekDays)(1 << i));
                if ((sAlarm.Days & (int)day) != 0)
                    break;

                if (i == 6)
                    i = -1;

                Days++;
            }
            Alarms.Remove(sAlarm);
            DateTime dt = sAlarm.RingDate.AddDays(Days);
            stAlarm Alarm = sAlarm;
            Alarm.RingDate = dt;
            AddAlarmToList(Alarm);
            foreach (Control ctrl in sAlarm.ParentPanel.Controls)
                if (ctrl is Button)
                    ((Button)ctrl).Tag = sAlarm;
        }

        private void tmrAlarm_Tick(object sender, EventArgs e)
        {
            // IMPORTANT: ADD GO TO THE NEXT ALARM
            tmrAlarm.Enabled = false;
            ntfAlarm.Icon = SystemIcons.Application;
            ntfAlarm.BalloonTipIcon = ToolTipIcon.None;
            ntfAlarm.BalloonTipTitle = "Alarm";//same as windows alarms I don't have a thing to put here tbh
            ntfAlarm.BalloonTipText = ((stAlarm)tmrAlarm.Tag).Name;// I know I can use alarms[0] but idk why I want to do that
            ntfAlarm.ShowBalloonTip(1000);
            if (Alarms[0].Once == false)
                UpdateRepetitiveAlarm(Alarms[0]);
            else
            {
                Button btn = new Button();
                foreach (Control ctrl in Alarms[0].ParentPanel.Controls)
                    if(ctrl is Button)
                        btn = (Button)ctrl;

                Disable(btn);
            }
        }

        private void flpAlarms_ControlAdded(object sender, ControlEventArgs e)
        {

        }
        //__________________________________________________
        //_____________Stopwatch Events And Functions_______
        private void btnStart_Click(object sender, EventArgs e)
        {
            if(!Stopwatch.IsRunning)
            { 
                Stopwatch.Start();
                tmrStopwatch.Enabled = true;
                btnStart.Text = "Stop";
                btnReset.Visible = true;
                btnReset.Enabled = false;
                btnLap.Visible = true;
                btnLap.Enabled = true;
            }
            else
            {
                Stopwatch.Stop();
                tmrStopwatch.Enabled = false;
                btnStart.Text = "Stop";
                btnReset.Enabled = true;
                btnLap.Enabled = false;
            }

        }

        private void tmrStopwatch_Tick(object sender, EventArgs e)
        {
            ts = Stopwatch.Elapsed;
            if(ts <= TimeSpan.FromHours(1))
                lblStopwatch.Text = ts.ToString(@"mm\:ss\.ff");
            else
                lblStopwatch.Text = ts.ToString(@"hh\:mm\:ss");

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblStopwatch.Text = "00:00.00";
            Stopwatch.Reset();
            tmrStopwatch.Enabled = false;
            btnReset.Enabled = false;
            btnReset.Visible = false;
            btnLap.Visible = false;
            btnStart.Text = "Start";
            flpLaps.Controls.Clear();
        }

        private void btnLap_Click(object sender, EventArgs e)
        {
            Label lblLab = new Label();
            ts = Stopwatch.Elapsed;
            if (ts <= TimeSpan.FromHours(1))
                lblLab.Text = ts.ToString(@"mm\:ss\.ff");
            else
                lblLab.Text = ts.ToString(@"hh\:mm\:ss");

            flpLaps.Controls.Add(lblLab);
            
        }

        //___________________________________________________
        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString(@"hh\:mm\:ss");
            lblClock.Left = (lblClock.Parent.ClientSize.Width - lblClock.Width) / 2;
            if (tmrTimer.Enabled)
            {
                tsTimer = tsTimer.Subtract(TimeSpan.FromSeconds(1));
                if (tsTimer < TimeSpan.Zero)
                    tsTimer = TimeSpan.Zero;
                lblTimer.Text = tsTimer.ToString(@"hh\:mm\:ss");
                lblTimer.Left = (lblTimer.Parent.ClientSize.Width - lblTimer.Width) / 2;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!tmrTimer.Enabled)
            {
                btnTimer.Text = "Stop";
                nudHours.Visible = false;
                nudMinutes.Visible = false;
                nudSeconds.Visible = false;
                label1.Visible = false;
                label2.Visible = false;

                lblTimer.Visible = true;

                TimeSpan ts = new TimeSpan((int)nudHours.Value, (int)nudMinutes.Value, (int)nudSeconds.Value);
                tsTimer = ts;
                lblTimer.Text = tsTimer.ToString(@"hh\:mm\:ss");
                lblTimer.Left = (lblTimer.Parent.ClientSize.Width - lblTimer.Width) / 2;
                btnTimer.Left = (btnTimer.Parent.ClientSize.Width - btnTimer.Width) / 2;
                tmrTimer.Interval = (int)ts.TotalMilliseconds;
                tmrTimer.Enabled = true;
            }
            else
            {
                tmrTimer.Enabled = false;
                btnTimer.Text = "Start";
                nudHours.Visible = true;
                nudMinutes.Visible = true;
                nudSeconds.Visible = true;
                label1.Visible = true;
                label2.Visible = true;
                lblTimer.Visible = false;

                btnTimer.Left = (btnTimer.Parent.ClientSize.Width - btnTimer.Width) / 2;
                nudMinutes.Left = (nudMinutes.Parent.ClientSize.Width - nudMinutes.Width) / 2;
                label1.Left = nudMinutes.Left - label1.Width;
                nudHours.Left = label1.Left - nudHours.Width;
                label2.Left = nudMinutes.Right;
                nudSeconds.Left = label2.Right;
            }
        }

        private void nudMinutes_ValueChanged(object sender, EventArgs e)
        {
            if (nudHours.Value != 0 || nudMinutes.Value != 0)
                nudSeconds.Minimum = 0;
            else
                nudSeconds.Minimum = 1;
        }

        private void nudHours_ValueChanged(object sender, EventArgs e)
        {
            if (nudHours.Value != 0 || nudMinutes.Value != 0)
                nudSeconds.Minimum = 0;
            else
                nudSeconds.Minimum = 1;
        }

        private void nudSeconds_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tmrTimer_Tick(object sender, EventArgs e)
        {
            tmrTimer.Enabled = false;
            btnTimer.Text = "Start";
            nudHours.Visible = true;
            nudMinutes.Visible = true;
            nudSeconds.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            lblTimer.Visible = false;

            btnTimer.Left = (btnTimer.Parent.ClientSize.Width - btnTimer.Width) / 2;
            nudMinutes.Left = (nudMinutes.Parent.ClientSize.Width - nudMinutes.Width) / 2;
            label1.Left = nudMinutes.Left - label1.Width;
            nudHours.Left = label1.Left - nudHours.Width;
            label2.Left = nudMinutes.Right;
            nudSeconds.Left = label2.Right;

            NotifyIcon ntfTimer = new NotifyIcon();
            ntfTimer.Icon = SystemIcons.Application;
            ntfTimer.Visible = true;
            ntfTimer.BalloonTipIcon = ToolTipIcon.Info;
            ntfTimer.BalloonTipTitle = "Timer";
            ntfTimer.BalloonTipText = "Time is up!";
            ntfTimer.ShowBalloonTip(1000);
        }


        private void deleteAlarmToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void deleteAlaarmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach(Control ctrl in ((Panel)cms.SourceControl).Controls)
            {
                if (ctrl is Button)
                {
                    stAlarm Alarm = (stAlarm)ctrl.Tag;
                    DeleteAlarm(Alarm);
                }
            }
        }
    }
    public struct stAlarm
    {
        public DateTime RingDate;
        public string Name;
        public int Days;
        public bool Once;
        public bool Enabled;
        public Panel ParentPanel;
    }
}