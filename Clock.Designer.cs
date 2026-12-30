namespace Mini_OS_Project
{
    partial class frmClock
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
            this.tcClock = new System.Windows.Forms.TabControl();
            this.tpClock = new System.Windows.Forms.TabPage();
            this.lblClock = new System.Windows.Forms.Label();
            this.tbAlarm = new System.Windows.Forms.TabPage();
            this.btnAddAlarm = new System.Windows.Forms.Button();
            this.flpAlarms = new System.Windows.Forms.FlowLayoutPanel();
            this.tpStopwatch = new System.Windows.Forms.TabPage();
            this.flpLaps = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLap = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblStopwatch = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.tmrAlarm = new System.Windows.Forms.Timer(this.components);
            this.ntfAlarm = new System.Windows.Forms.NotifyIcon(this.components);
            this.tmrStopwatch = new System.Windows.Forms.Timer(this.components);
            this.tmrClock = new System.Windows.Forms.Timer(this.components);
            this.tmrTimer = new System.Windows.Forms.Timer(this.components);
            this.cms = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.deleteAlaarmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTimer = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.nudMinutes = new System.Windows.Forms.NumericUpDown();
            this.nudSeconds = new System.Windows.Forms.NumericUpDown();
            this.btnTimer = new System.Windows.Forms.Button();
            this.tpTimer = new System.Windows.Forms.TabPage();
            this.tcClock.SuspendLayout();
            this.tpClock.SuspendLayout();
            this.tbAlarm.SuspendLayout();
            this.tpStopwatch.SuspendLayout();
            this.cms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeconds)).BeginInit();
            this.tpTimer.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcClock
            // 
            this.tcClock.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tcClock.Controls.Add(this.tpClock);
            this.tcClock.Controls.Add(this.tbAlarm);
            this.tcClock.Controls.Add(this.tpStopwatch);
            this.tcClock.Controls.Add(this.tpTimer);
            this.tcClock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcClock.ItemSize = new System.Drawing.Size(109, 19);
            this.tcClock.Location = new System.Drawing.Point(0, 0);
            this.tcClock.Multiline = true;
            this.tcClock.Name = "tcClock";
            this.tcClock.SelectedIndex = 0;
            this.tcClock.Size = new System.Drawing.Size(464, 401);
            this.tcClock.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tcClock.TabIndex = 0;
            // 
            // tpClock
            // 
            this.tpClock.Controls.Add(this.lblClock);
            this.tpClock.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tpClock.Location = new System.Drawing.Point(4, 4);
            this.tpClock.Name = "tpClock";
            this.tpClock.Padding = new System.Windows.Forms.Padding(3);
            this.tpClock.Size = new System.Drawing.Size(436, 354);
            this.tpClock.TabIndex = 0;
            this.tpClock.Text = "Clock";
            this.tpClock.UseVisualStyleBackColor = true;
            // 
            // lblClock
            // 
            this.lblClock.AutoSize = true;
            this.lblClock.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClock.Location = new System.Drawing.Point(26, 56);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(381, 85);
            this.lblClock.TabIndex = 0;
            this.lblClock.Text = "00:00:00";
            // 
            // tbAlarm
            // 
            this.tbAlarm.Controls.Add(this.btnAddAlarm);
            this.tbAlarm.Controls.Add(this.flpAlarms);
            this.tbAlarm.Location = new System.Drawing.Point(4, 4);
            this.tbAlarm.Name = "tbAlarm";
            this.tbAlarm.Padding = new System.Windows.Forms.Padding(3);
            this.tbAlarm.Size = new System.Drawing.Size(436, 354);
            this.tbAlarm.TabIndex = 1;
            this.tbAlarm.Text = "Alarms";
            this.tbAlarm.UseVisualStyleBackColor = true;
            // 
            // btnAddAlarm
            // 
            this.btnAddAlarm.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAddAlarm.Location = new System.Drawing.Point(183, 282);
            this.btnAddAlarm.Name = "btnAddAlarm";
            this.btnAddAlarm.Size = new System.Drawing.Size(48, 50);
            this.btnAddAlarm.TabIndex = 0;
            this.btnAddAlarm.Text = "+";
            this.btnAddAlarm.UseVisualStyleBackColor = true;
            this.btnAddAlarm.Click += new System.EventHandler(this.btnAddAlarm_Click);
            // 
            // flpAlarms
            // 
            this.flpAlarms.AutoScroll = true;
            this.flpAlarms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAlarms.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpAlarms.Location = new System.Drawing.Point(3, 3);
            this.flpAlarms.Name = "flpAlarms";
            this.flpAlarms.Size = new System.Drawing.Size(430, 348);
            this.flpAlarms.TabIndex = 1;
            this.flpAlarms.WrapContents = false;
            this.flpAlarms.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.flpAlarms_ControlAdded);
            // 
            // tpStopwatch
            // 
            this.tpStopwatch.Controls.Add(this.flpLaps);
            this.tpStopwatch.Controls.Add(this.btnLap);
            this.tpStopwatch.Controls.Add(this.btnReset);
            this.tpStopwatch.Controls.Add(this.lblStopwatch);
            this.tpStopwatch.Controls.Add(this.btnStart);
            this.tpStopwatch.Location = new System.Drawing.Point(4, 4);
            this.tpStopwatch.Name = "tpStopwatch";
            this.tpStopwatch.Size = new System.Drawing.Size(436, 354);
            this.tpStopwatch.TabIndex = 2;
            this.tpStopwatch.Text = "Stopwatch";
            this.tpStopwatch.UseVisualStyleBackColor = true;
            // 
            // flpLaps
            // 
            this.flpLaps.Location = new System.Drawing.Point(28, 111);
            this.flpLaps.Name = "flpLaps";
            this.flpLaps.Size = new System.Drawing.Size(385, 165);
            this.flpLaps.TabIndex = 5;
            // 
            // btnLap
            // 
            this.btnLap.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnLap.Font = new System.Drawing.Font("Monocraft", 6.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLap.Location = new System.Drawing.Point(65, 282);
            this.btnLap.Name = "btnLap";
            this.btnLap.Size = new System.Drawing.Size(48, 50);
            this.btnLap.TabIndex = 4;
            this.btnLap.Text = "Lap";
            this.btnLap.UseVisualStyleBackColor = true;
            this.btnLap.Visible = false;
            this.btnLap.Click += new System.EventHandler(this.btnLap_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnReset.Font = new System.Drawing.Font("Monocraft", 6.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(305, 282);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(48, 50);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Visible = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblStopwatch
            // 
            this.lblStopwatch.AutoSize = true;
            this.lblStopwatch.Font = new System.Drawing.Font("Monocraft", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStopwatch.Location = new System.Drawing.Point(89, 28);
            this.lblStopwatch.Name = "lblStopwatch";
            this.lblStopwatch.Size = new System.Drawing.Size(283, 64);
            this.lblStopwatch.TabIndex = 2;
            this.lblStopwatch.Text = "00:00.00";
            // 
            // btnStart
            // 
            this.btnStart.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnStart.Font = new System.Drawing.Font("Monocraft", 6.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(185, 282);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(48, 50);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // tmrAlarm
            // 
            this.tmrAlarm.Tick += new System.EventHandler(this.tmrAlarm_Tick);
            // 
            // ntfAlarm
            // 
            this.ntfAlarm.Text = "notifyIcon1";
            this.ntfAlarm.Visible = true;
            // 
            // tmrStopwatch
            // 
            this.tmrStopwatch.Interval = 10;
            this.tmrStopwatch.Tick += new System.EventHandler(this.tmrStopwatch_Tick);
            // 
            // tmrClock
            // 
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);
            // 
            // tmrTimer
            // 
            this.tmrTimer.Interval = 1000;
            this.tmrTimer.Tick += new System.EventHandler(this.tmrTimer_Tick);
            // 
            // cms
            // 
            this.cms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deleteAlaarmToolStripMenuItem});
            this.cms.Name = "contextMenuStrip1";
            this.cms.Size = new System.Drawing.Size(147, 26);
            // 
            // deleteAlaarmToolStripMenuItem
            // 
            this.deleteAlaarmToolStripMenuItem.Name = "deleteAlaarmToolStripMenuItem";
            this.deleteAlaarmToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.deleteAlaarmToolStripMenuItem.Text = "Delete Alarrm";
            this.deleteAlaarmToolStripMenuItem.Click += new System.EventHandler(this.deleteAlaarmToolStripMenuItem_Click);
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.Location = new System.Drawing.Point(89, 64);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(0, 85);
            this.lblTimer.TabIndex = 6;
            this.lblTimer.Visible = false;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(156, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 85);
            this.label2.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(251, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 85);
            this.label1.TabIndex = 3;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // nudHours
            // 
            this.nudHours.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudHours.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudHours.Location = new System.Drawing.Point(104, 72);
            this.nudHours.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(69, 77);
            this.nudHours.TabIndex = 0;
            this.nudHours.ValueChanged += new System.EventHandler(this.nudHours_ValueChanged);
            // 
            // nudMinutes
            // 
            this.nudMinutes.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudMinutes.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudMinutes.Location = new System.Drawing.Point(200, 72);
            this.nudMinutes.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudMinutes.Name = "nudMinutes";
            this.nudMinutes.Size = new System.Drawing.Size(69, 77);
            this.nudMinutes.TabIndex = 1;
            this.nudMinutes.ValueChanged += new System.EventHandler(this.nudMinutes_ValueChanged);
            // 
            // nudSeconds
            // 
            this.nudSeconds.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudSeconds.Font = new System.Drawing.Font("Monocraft", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSeconds.Location = new System.Drawing.Point(296, 72);
            this.nudSeconds.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudSeconds.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSeconds.Name = "nudSeconds";
            this.nudSeconds.Size = new System.Drawing.Size(69, 77);
            this.nudSeconds.TabIndex = 2;
            this.nudSeconds.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSeconds.ValueChanged += new System.EventHandler(this.nudSeconds_ValueChanged);
            // 
            // btnTimer
            // 
            this.btnTimer.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnTimer.Font = new System.Drawing.Font("Monocraft", 6.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimer.Location = new System.Drawing.Point(208, 308);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.Size = new System.Drawing.Size(48, 50);
            this.btnTimer.TabIndex = 5;
            this.btnTimer.Text = "Start";
            this.btnTimer.UseVisualStyleBackColor = true;
            this.btnTimer.Click += new System.EventHandler(this.button1_Click);
            // 
            // tpTimer
            // 
            this.tpTimer.Controls.Add(this.btnTimer);
            this.tpTimer.Controls.Add(this.nudSeconds);
            this.tpTimer.Controls.Add(this.nudMinutes);
            this.tpTimer.Controls.Add(this.nudHours);
            this.tpTimer.Controls.Add(this.label1);
            this.tpTimer.Controls.Add(this.label2);
            this.tpTimer.Controls.Add(this.lblTimer);
            this.tpTimer.Location = new System.Drawing.Point(4, 4);
            this.tpTimer.Name = "tpTimer";
            this.tpTimer.Size = new System.Drawing.Size(456, 374);
            this.tpTimer.TabIndex = 3;
            this.tpTimer.Text = "Timer";
            this.tpTimer.UseVisualStyleBackColor = true;
            // 
            // frmClock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 401);
            this.Controls.Add(this.tcClock);
            this.Font = new System.Drawing.Font("Monocraft", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(460, 420);
            this.Name = "frmClock";
            this.Text = "Clock";
            this.Load += new System.EventHandler(this.frmClock_Load);
            this.Resize += new System.EventHandler(this.frmClock_Resize);
            this.tcClock.ResumeLayout(false);
            this.tpClock.ResumeLayout(false);
            this.tpClock.PerformLayout();
            this.tbAlarm.ResumeLayout(false);
            this.tpStopwatch.ResumeLayout(false);
            this.tpStopwatch.PerformLayout();
            this.cms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeconds)).EndInit();
            this.tpTimer.ResumeLayout(false);
            this.tpTimer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcClock;
        private System.Windows.Forms.TabPage tpClock;
        private System.Windows.Forms.TabPage tbAlarm;
        private System.Windows.Forms.TabPage tpStopwatch;
        private System.Windows.Forms.FlowLayoutPanel flpAlarms;
        private System.Windows.Forms.Button btnAddAlarm;
        private System.Windows.Forms.Timer tmrAlarm;
        private System.Windows.Forms.NotifyIcon ntfAlarm;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblStopwatch;
        private System.Windows.Forms.Timer tmrStopwatch;
        private System.Windows.Forms.Button btnLap;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.FlowLayoutPanel flpLaps;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Timer tmrClock;
        private System.Windows.Forms.Timer tmrTimer;
        private System.Windows.Forms.ContextMenuStrip cms;
        private System.Windows.Forms.ToolStripMenuItem deleteAlaarmToolStripMenuItem;
        private System.Windows.Forms.TabPage tpTimer;
        private System.Windows.Forms.Button btnTimer;
        private System.Windows.Forms.NumericUpDown nudSeconds;
        private System.Windows.Forms.NumericUpDown nudMinutes;
        private System.Windows.Forms.NumericUpDown nudHours;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTimer;
    }
}