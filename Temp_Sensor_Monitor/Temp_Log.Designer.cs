namespace Temp_Sensor_Monitor
{
    partial class Temp_Log
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(980, 630);
            this.MinimumSize = new System.Drawing.Size(700, 480);
            this.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "Temp_Log";
            this.Text = "온도 로그";
            this.GRP_LOG_FILTER = new System.Windows.Forms.GroupBox();
            this.GRP_LOG_FILTER.Name = "GRP_LOG_FILTER";
            this.GRP_LOG_FILTER.Location = new System.Drawing.Point(20, 14);
            this.GRP_LOG_FILTER.Size = new System.Drawing.Size(940, 118);
            this.GRP_LOG_FILTER.Text = "조회 조건";
            this.GRP_LOG_FILTER.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.GRP_LOG_FILTER);
            this.LBL_FROM = new System.Windows.Forms.Label();
            this.LBL_FROM.Name = "LBL_FROM";
            this.LBL_FROM.Location = new System.Drawing.Point(18, 34);
            this.LBL_FROM.Size = new System.Drawing.Size(70, 24);
            this.LBL_FROM.Text = "조회 시작";
            
            this.GRP_LOG_FILTER.Controls.Add(this.LBL_FROM);
            this.LBL_TO = new System.Windows.Forms.Label();
            this.LBL_TO.Name = "LBL_TO";
            this.LBL_TO.Location = new System.Drawing.Point(304, 34);
            this.LBL_TO.Size = new System.Drawing.Size(70, 24);
            this.LBL_TO.Text = "조회 종료";
            
            this.GRP_LOG_FILTER.Controls.Add(this.LBL_TO);
            this.DTP_FROM = new System.Windows.Forms.DateTimePicker();
            this.DTP_FROM.Name = "DTP_FROM";
            this.DTP_FROM.Location = new System.Drawing.Point(91, 31);
            this.DTP_FROM.Size = new System.Drawing.Size(192, 28);
            this.DTP_FROM.Text = "";
            this.DTP_FROM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DTP_FROM.CustomFormat = "yyyy-MM-dd HH:mm";
            this.GRP_LOG_FILTER.Controls.Add(this.DTP_FROM);
            this.DTP_TO = new System.Windows.Forms.DateTimePicker();
            this.DTP_TO.Name = "DTP_TO";
            this.DTP_TO.Location = new System.Drawing.Point(377, 31);
            this.DTP_TO.Size = new System.Drawing.Size(192, 28);
            this.DTP_TO.Text = "";
            this.DTP_TO.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DTP_TO.CustomFormat = "yyyy-MM-dd HH:mm";
            this.GRP_LOG_FILTER.Controls.Add(this.DTP_TO);
            this.CHK_USE_TEMPERATURE_FILTER = new System.Windows.Forms.CheckBox();
            this.CHK_USE_TEMPERATURE_FILTER.Name = "CHK_USE_TEMPERATURE_FILTER";
            this.CHK_USE_TEMPERATURE_FILTER.Location = new System.Drawing.Point(18, 71);
            this.CHK_USE_TEMPERATURE_FILTER.Size = new System.Drawing.Size(166, 28);
            this.CHK_USE_TEMPERATURE_FILTER.Text = "기준 온도 이상만 보기";
            
            this.GRP_LOG_FILTER.Controls.Add(this.CHK_USE_TEMPERATURE_FILTER);
            this.NUD_FILTER_TEMPERATURE = new System.Windows.Forms.NumericUpDown();
            this.NUD_FILTER_TEMPERATURE.Name = "NUD_FILTER_TEMPERATURE";
            this.NUD_FILTER_TEMPERATURE.Location = new System.Drawing.Point(196, 70);
            this.NUD_FILTER_TEMPERATURE.Size = new System.Drawing.Size(86, 28);
            this.NUD_FILTER_TEMPERATURE.Text = "";
            this.NUD_FILTER_TEMPERATURE.Minimum = -200;
            this.NUD_FILTER_TEMPERATURE.Maximum = 850;
            this.NUD_FILTER_TEMPERATURE.DecimalPlaces = 1;
            this.NUD_FILTER_TEMPERATURE.Value = 40;
            this.GRP_LOG_FILTER.Controls.Add(this.NUD_FILTER_TEMPERATURE);
            this.BTN_SEARCH_HISTORY = new System.Windows.Forms.Button();
            this.BTN_SEARCH_HISTORY.Name = "BTN_SEARCH_HISTORY";
            this.BTN_SEARCH_HISTORY.Location = new System.Drawing.Point(792, 62);
            this.BTN_SEARCH_HISTORY.Size = new System.Drawing.Size(128, 34);
            this.BTN_SEARCH_HISTORY.UseVisualStyleBackColor = true;
            this.BTN_SEARCH_HISTORY.Text = "조회";
            this.BTN_SEARCH_HISTORY.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.GRP_LOG_FILTER.Controls.Add(this.BTN_SEARCH_HISTORY);
            this.DGV_TEMPERATURE_HISTORY = new System.Windows.Forms.DataGridView();
            this.DGV_TEMPERATURE_HISTORY.Name = "DGV_TEMPERATURE_HISTORY";
            this.DGV_TEMPERATURE_HISTORY.Location = new System.Drawing.Point(20, 146);
            this.DGV_TEMPERATURE_HISTORY.Size = new System.Drawing.Size(940, 428);
            this.DGV_TEMPERATURE_HISTORY.ColumnHeadersHeight = 32;
            this.DGV_TEMPERATURE_HISTORY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DGV_TEMPERATURE_HISTORY.RowTemplate.Height = 28;
            this.DGV_TEMPERATURE_HISTORY.Text = "";
            this.DGV_TEMPERATURE_HISTORY.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.DGV_TEMPERATURE_HISTORY.ReadOnly = true;
            this.DGV_TEMPERATURE_HISTORY.AllowUserToAddRows = false;
            this.DGV_TEMPERATURE_HISTORY.AllowUserToDeleteRows = false;
            this.DGV_TEMPERATURE_HISTORY.RowHeadersVisible = false;
            this.DGV_TEMPERATURE_HISTORY.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_TEMPERATURE_HISTORY.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(this.DGV_TEMPERATURE_HISTORY);
            this.LBL_HISTORY_RESULT_COUNT = new System.Windows.Forms.Label();
            this.LBL_HISTORY_RESULT_COUNT.Name = "LBL_HISTORY_RESULT_COUNT";
            this.LBL_HISTORY_RESULT_COUNT.Location = new System.Drawing.Point(20, 586);
            this.LBL_HISTORY_RESULT_COUNT.Size = new System.Drawing.Size(940, 26);
            this.LBL_HISTORY_RESULT_COUNT.Text = "조회 결과 0건";
            this.LBL_HISTORY_RESULT_COUNT.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.LBL_HISTORY_RESULT_COUNT);
            this.DGV_TEMPERATURE_HISTORY.Columns.Add("COL_MEASURED_AT", "측정 시각");
            this.DGV_TEMPERATURE_HISTORY.Columns.Add("COL_TEMPERATURE", "온도(℃)");
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox GRP_LOG_FILTER;
        private System.Windows.Forms.Label LBL_FROM;
        private System.Windows.Forms.Label LBL_TO;
        private System.Windows.Forms.DateTimePicker DTP_FROM;
        private System.Windows.Forms.DateTimePicker DTP_TO;
        private System.Windows.Forms.CheckBox CHK_USE_TEMPERATURE_FILTER;
        private System.Windows.Forms.NumericUpDown NUD_FILTER_TEMPERATURE;
        private System.Windows.Forms.Button BTN_SEARCH_HISTORY;
        private System.Windows.Forms.DataGridView DGV_TEMPERATURE_HISTORY;
        private System.Windows.Forms.Label LBL_HISTORY_RESULT_COUNT;
    }
}
