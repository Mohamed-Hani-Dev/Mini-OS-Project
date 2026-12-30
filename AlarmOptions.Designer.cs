    namespace Mini_OS_Project
    {
        partial class frmAlarmOptions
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
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.nudMinutes = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbPM = new System.Windows.Forms.RadioButton();
            this.rbAM = new System.Windows.Forms.RadioButton();
            this.lblMidday = new System.Windows.Forms.Label();
            this.txtAlarmName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnDone = new System.Windows.Forms.Button();
            this.pnlDays = new System.Windows.Forms.Panel();
            this.cbThr = new System.Windows.Forms.CheckBox();
            this.cbWed = new System.Windows.Forms.CheckBox();
            this.cbFri = new System.Windows.Forms.CheckBox();
            this.cbTue = new System.Windows.Forms.CheckBox();
            this.cbMon = new System.Windows.Forms.CheckBox();
            this.cbSun = new System.Windows.Forms.CheckBox();
            this.cbSat = new System.Windows.Forms.CheckBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbCustom = new System.Windows.Forms.RadioButton();
            this.rbOnce = new System.Windows.Forms.RadioButton();
            this.lblRing = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pnlDays.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // nudHours
            // 
            this.nudHours.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudHours.Location = new System.Drawing.Point(68, 36);
            this.nudHours.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudHours.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(92, 80);
            this.nudHours.TabIndex = 0;
            this.nudHours.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHours.ValueChanged += new System.EventHandler(this.nudHours_ValueChanged);
            // 
            // nudMinutes
            // 
            this.nudMinutes.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudMinutes.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudMinutes.Location = new System.Drawing.Point(166, 36);
            this.nudMinutes.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nudMinutes.Name = "nudMinutes";
            this.nudMinutes.Size = new System.Drawing.Size(92, 80);
            this.nudMinutes.TabIndex = 1;
            this.nudMinutes.ValueChanged += new System.EventHandler(this.nudMinutes_ValueChanged);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.Controls.Add(this.rbPM);
            this.panel1.Controls.Add(this.rbAM);
            this.panel1.Location = new System.Drawing.Point(278, 112);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(106, 30);
            this.panel1.TabIndex = 2;
            // 
            // rbPM
            // 
            this.rbPM.AutoSize = true;
            this.rbPM.Location = new System.Drawing.Point(50, 12);
            this.rbPM.Margin = new System.Windows.Forms.Padding(0);
            this.rbPM.Name = "rbPM";
            this.rbPM.Size = new System.Drawing.Size(41, 17);
            this.rbPM.TabIndex = 1;
            this.rbPM.Text = "PM";
            this.rbPM.UseVisualStyleBackColor = true;
            this.rbPM.CheckedChanged += new System.EventHandler(this.rbPM_CheckedChanged);
            // 
            // rbAM
            // 
            this.rbAM.AutoSize = true;
            this.rbAM.Checked = true;
            this.rbAM.Location = new System.Drawing.Point(3, 12);
            this.rbAM.Margin = new System.Windows.Forms.Padding(0);
            this.rbAM.Name = "rbAM";
            this.rbAM.Size = new System.Drawing.Size(41, 17);
            this.rbAM.TabIndex = 0;
            this.rbAM.TabStop = true;
            this.rbAM.Text = "AM";
            this.rbAM.UseVisualStyleBackColor = true;
            this.rbAM.CheckedChanged += new System.EventHandler(this.rbAM_CheckedChanged);
            // 
            // lblMidday
            // 
            this.lblMidday.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblMidday.AutoSize = true;
            this.lblMidday.Font = new System.Drawing.Font("Microsoft Sans Serif", 52F);
            this.lblMidday.Location = new System.Drawing.Point(264, 33);
            this.lblMidday.Name = "lblMidday";
            this.lblMidday.Size = new System.Drawing.Size(139, 79);
            this.lblMidday.TabIndex = 2;
            this.lblMidday.Text = "AM";
            // 
            // txtAlarmName
            // 
            this.txtAlarmName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAlarmName.Location = new System.Drawing.Point(97, 148);
            this.txtAlarmName.Name = "txtAlarmName";
            this.txtAlarmName.Size = new System.Drawing.Size(335, 20);
            this.txtAlarmName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 149);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Alarm Name";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnDone
            // 
            this.btnDone.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnDone.Location = new System.Drawing.Point(178, 338);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(91, 35);
            this.btnDone.TabIndex = 5;
            this.btnDone.Text = "Done";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // pnlDays
            // 
            this.pnlDays.Controls.Add(this.cbThr);
            this.pnlDays.Controls.Add(this.cbWed);
            this.pnlDays.Controls.Add(this.cbFri);
            this.pnlDays.Controls.Add(this.cbTue);
            this.pnlDays.Controls.Add(this.cbMon);
            this.pnlDays.Controls.Add(this.cbSun);
            this.pnlDays.Controls.Add(this.cbSat);
            this.pnlDays.Location = new System.Drawing.Point(97, 222);
            this.pnlDays.Name = "pnlDays";
            this.pnlDays.Size = new System.Drawing.Size(335, 28);
            this.pnlDays.TabIndex = 6;
            this.pnlDays.Visible = false;
            // 
            // cbThr
            // 
            this.cbThr.AutoSize = true;
            this.cbThr.Location = new System.Drawing.Point(238, 3);
            this.cbThr.Name = "cbThr";
            this.cbThr.Size = new System.Drawing.Size(42, 17);
            this.cbThr.TabIndex = 5;
            this.cbThr.Tag = "32";
            this.cbThr.Text = "Thr";
            this.cbThr.UseVisualStyleBackColor = true;
            this.cbThr.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // cbWed
            // 
            this.cbWed.AutoSize = true;
            this.cbWed.Location = new System.Drawing.Point(188, 3);
            this.cbWed.Name = "cbWed";
            this.cbWed.Size = new System.Drawing.Size(49, 17);
            this.cbWed.TabIndex = 4;
            this.cbWed.Tag = "16";
            this.cbWed.Text = "Wed";
            this.cbWed.UseVisualStyleBackColor = true;
            this.cbWed.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // cbFri
            // 
            this.cbFri.AutoSize = true;
            this.cbFri.Location = new System.Drawing.Point(281, 3);
            this.cbFri.Name = "cbFri";
            this.cbFri.Size = new System.Drawing.Size(37, 17);
            this.cbFri.TabIndex = 4;
            this.cbFri.Tag = "64";
            this.cbFri.Text = "Fri";
            this.cbFri.UseVisualStyleBackColor = true;
            this.cbFri.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // cbTue
            // 
            this.cbTue.AutoSize = true;
            this.cbTue.Location = new System.Drawing.Point(142, 3);
            this.cbTue.Name = "cbTue";
            this.cbTue.Size = new System.Drawing.Size(45, 17);
            this.cbTue.TabIndex = 3;
            this.cbTue.Tag = "8";
            this.cbTue.Text = "Tue";
            this.cbTue.UseVisualStyleBackColor = true;
            this.cbTue.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // cbMon
            // 
            this.cbMon.AutoSize = true;
            this.cbMon.Location = new System.Drawing.Point(94, 3);
            this.cbMon.Name = "cbMon";
            this.cbMon.Size = new System.Drawing.Size(47, 17);
            this.cbMon.TabIndex = 2;
            this.cbMon.Tag = "4";
            this.cbMon.Text = "Mon";
            this.cbMon.UseVisualStyleBackColor = true;
            this.cbMon.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // cbSun
            // 
            this.cbSun.AutoSize = true;
            this.cbSun.Location = new System.Drawing.Point(48, 3);
            this.cbSun.Name = "cbSun";
            this.cbSun.Size = new System.Drawing.Size(45, 17);
            this.cbSun.TabIndex = 1;
            this.cbSun.Tag = "2";
            this.cbSun.Text = "Sun";
            this.cbSun.UseVisualStyleBackColor = true;
            this.cbSun.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // cbSat
            // 
            this.cbSat.AutoSize = true;
            this.cbSat.Location = new System.Drawing.Point(5, 3);
            this.cbSat.Name = "cbSat";
            this.cbSat.Size = new System.Drawing.Size(42, 17);
            this.cbSat.TabIndex = 0;
            this.cbSat.Tag = "1";
            this.cbSat.Text = "Sat";
            this.cbSat.UseVisualStyleBackColor = true;
            this.cbSat.CheckedChanged += new System.EventHandler(this.cbCheckedChanged);
            // 
            // panel3
            // 
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel3.Controls.Add(this.rbCustom);
            this.panel3.Controls.Add(this.rbOnce);
            this.panel3.Location = new System.Drawing.Point(97, 174);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(335, 42);
            this.panel3.TabIndex = 3;
            // 
            // rbCustom
            // 
            this.rbCustom.AutoSize = true;
            this.rbCustom.Location = new System.Drawing.Point(258, 11);
            this.rbCustom.Margin = new System.Windows.Forms.Padding(0);
            this.rbCustom.Name = "rbCustom";
            this.rbCustom.Size = new System.Drawing.Size(60, 17);
            this.rbCustom.TabIndex = 1;
            this.rbCustom.Text = "Custom";
            this.rbCustom.UseVisualStyleBackColor = true;
            this.rbCustom.CheckedChanged += new System.EventHandler(this.rbCustom_CheckedChanged);
            // 
            // rbOnce
            // 
            this.rbOnce.AutoSize = true;
            this.rbOnce.Checked = true;
            this.rbOnce.Location = new System.Drawing.Point(5, 11);
            this.rbOnce.Margin = new System.Windows.Forms.Padding(0);
            this.rbOnce.Name = "rbOnce";
            this.rbOnce.Size = new System.Drawing.Size(51, 17);
            this.rbOnce.TabIndex = 0;
            this.rbOnce.TabStop = true;
            this.rbOnce.Text = "Once";
            this.rbOnce.UseVisualStyleBackColor = true;
            this.rbOnce.CheckedChanged += new System.EventHandler(this.rbOnce_CheckedChanged);
            // 
            // lblRing
            // 
            this.lblRing.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRing.AutoSize = true;
            this.lblRing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRing.Location = new System.Drawing.Point(56, 186);
            this.lblRing.Name = "lblRing";
            this.lblRing.Size = new System.Drawing.Size(35, 16);
            this.lblRing.TabIndex = 7;
            this.lblRing.Text = "Ring";
            // 
            // frmAlarmOptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 381);
            this.Controls.Add(this.lblRing);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pnlDays);
            this.Controls.Add(this.btnDone);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAlarmName);
            this.Controls.Add(this.lblMidday);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.nudMinutes);
            this.Controls.Add(this.nudHours);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.MaximumSize = new System.Drawing.Size(460, 420);
            this.MinimumSize = new System.Drawing.Size(460, 420);
            this.Name = "frmAlarmOptions";
            this.Text = "AlarmOptions";
            this.Load += new System.EventHandler(this.frmAlarmOptions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.pnlDays.ResumeLayout(false);
            this.pnlDays.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudHours;
        private System.Windows.Forms.NumericUpDown nudMinutes;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbPM;
        private System.Windows.Forms.RadioButton rbAM;
        private System.Windows.Forms.Label lblMidday;
        private System.Windows.Forms.TextBox txtAlarmName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Label lblRing;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbCustom;
        private System.Windows.Forms.RadioButton rbOnce;
        private System.Windows.Forms.Panel pnlDays;
        private System.Windows.Forms.CheckBox cbThr;
        private System.Windows.Forms.CheckBox cbWed;
        private System.Windows.Forms.CheckBox cbFri;
        private System.Windows.Forms.CheckBox cbTue;
        private System.Windows.Forms.CheckBox cbMon;
        private System.Windows.Forms.CheckBox cbSun;
        private System.Windows.Forms.CheckBox cbSat;
    }
}