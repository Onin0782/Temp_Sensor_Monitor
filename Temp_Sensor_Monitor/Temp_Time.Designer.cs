namespace Temp_Sensor_Monitor
{
    partial class Temp_Time
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(980, 630);
            this.MinimumSize = new System.Drawing.Size(720, 530);
            this.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "Temp_Time";
            this.Text = "실시간 측정";
            this.GRP_SENSOR_CONNECTION = new System.Windows.Forms.GroupBox();
            this.GRP_SENSOR_CONNECTION.Name = "GRP_SENSOR_CONNECTION";
            this.GRP_SENSOR_CONNECTION.Location = new System.Drawing.Point(20, 14);
            this.GRP_SENSOR_CONNECTION.Size = new System.Drawing.Size(940, 100);
            this.GRP_SENSOR_CONNECTION.Text = "센서 연결";
            this.GRP_SENSOR_CONNECTION.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.GRP_SENSOR_CONNECTION);
            this.LBL_SENSOR_IP = new System.Windows.Forms.Label();
            this.LBL_SENSOR_IP.Name = "LBL_SENSOR_IP";
            this.LBL_SENSOR_IP.Location = new System.Drawing.Point(18, 34);
            this.LBL_SENSOR_IP.Size = new System.Drawing.Size(62, 24);
            this.LBL_SENSOR_IP.Text = "센서 IP";
            
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.LBL_SENSOR_IP);
            this.TXT_SENSOR_IP = new System.Windows.Forms.TextBox();
            this.TXT_SENSOR_IP.Name = "TXT_SENSOR_IP";
            this.TXT_SENSOR_IP.Location = new System.Drawing.Point(83, 30);
            this.TXT_SENSOR_IP.Size = new System.Drawing.Size(180, 28);
            this.TXT_SENSOR_IP.Text = "192.168.18.138";
            this.TXT_SENSOR_IP.ReadOnly = true;
            
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.TXT_SENSOR_IP);
            this.LBL_SENSOR_PORT = new System.Windows.Forms.Label();
            this.LBL_SENSOR_PORT.Name = "LBL_SENSOR_PORT";
            this.LBL_SENSOR_PORT.Location = new System.Drawing.Point(282, 34);
            this.LBL_SENSOR_PORT.Size = new System.Drawing.Size(42, 24);
            this.LBL_SENSOR_PORT.Text = "포트";
            
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.LBL_SENSOR_PORT);
            this.TXT_SENSOR_PORT = new System.Windows.Forms.TextBox();
            this.TXT_SENSOR_PORT.Name = "TXT_SENSOR_PORT";
            this.TXT_SENSOR_PORT.Location = new System.Drawing.Point(333, 30);
            this.TXT_SENSOR_PORT.Size = new System.Drawing.Size(82, 28);
            this.TXT_SENSOR_PORT.Text = "502";
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.TXT_SENSOR_PORT);
            this.BTN_CONNECT = new System.Windows.Forms.Button();
            this.BTN_CONNECT.Name = "BTN_CONNECT";
            this.BTN_CONNECT.Location = new System.Drawing.Point(433, 27);
            this.BTN_CONNECT.Size = new System.Drawing.Size(88, 34);
            this.BTN_CONNECT.UseVisualStyleBackColor = true;
            this.BTN_CONNECT.Text = "연결";
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.BTN_CONNECT);
            this.BTN_STOP_MONITORING = new System.Windows.Forms.Button();
            this.BTN_STOP_MONITORING.Name = "BTN_STOP_MONITORING";
            this.BTN_STOP_MONITORING.Location = new System.Drawing.Point(529, 27);
            this.BTN_STOP_MONITORING.Size = new System.Drawing.Size(104, 34);
            this.BTN_STOP_MONITORING.UseVisualStyleBackColor = true;
            this.BTN_STOP_MONITORING.Text = "측정 중지";
            this.BTN_STOP_MONITORING.Enabled = false;
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.BTN_STOP_MONITORING);
            this.LBL_CONNECTION_STATUS = new System.Windows.Forms.Label();
            this.LBL_CONNECTION_STATUS.Name = "LBL_CONNECTION_STATUS";
            this.LBL_CONNECTION_STATUS.Location = new System.Drawing.Point(18, 69);
            this.LBL_CONNECTION_STATUS.Size = new System.Drawing.Size(890, 24);
            this.LBL_CONNECTION_STATUS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.LBL_CONNECTION_STATUS.Text = "연결 안 됨";
            
            this.GRP_SENSOR_CONNECTION.Controls.Add(this.LBL_CONNECTION_STATUS);
            this.GRP_CURRENT_TEMPERATURE = new System.Windows.Forms.GroupBox();
            this.GRP_CURRENT_TEMPERATURE.Name = "GRP_CURRENT_TEMPERATURE";
            this.GRP_CURRENT_TEMPERATURE.Location = new System.Drawing.Point(20, 126);
            this.GRP_CURRENT_TEMPERATURE.Size = new System.Drawing.Size(940, 94);
            this.GRP_CURRENT_TEMPERATURE.Text = "현재 온도";
            this.GRP_CURRENT_TEMPERATURE.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.GRP_CURRENT_TEMPERATURE);
            this.LBL_CURRENT_TEMPERATURE = new System.Windows.Forms.Label();
            this.LBL_CURRENT_TEMPERATURE.Name = "LBL_CURRENT_TEMPERATURE";
            this.LBL_CURRENT_TEMPERATURE.Location = new System.Drawing.Point(18, 19);
            this.LBL_CURRENT_TEMPERATURE.Size = new System.Drawing.Size(260, 64);
            this.LBL_CURRENT_TEMPERATURE.Text = "-- ℃";
            this.LBL_CURRENT_TEMPERATURE.Font = new System.Drawing.Font("Malgun Gothic", 32F, System.Drawing.FontStyle.Bold);
            this.GRP_CURRENT_TEMPERATURE.Controls.Add(this.LBL_CURRENT_TEMPERATURE);
            this.LBL_LAST_MEASURED_AT = new System.Windows.Forms.Label();
            this.LBL_LAST_MEASURED_AT.Name = "LBL_LAST_MEASURED_AT";
            this.LBL_LAST_MEASURED_AT.Location = new System.Drawing.Point(290, 40);
            this.LBL_LAST_MEASURED_AT.Size = new System.Drawing.Size(360, 24);
            this.LBL_LAST_MEASURED_AT.Text = "마지막 측정 시각  —";
            
            this.GRP_CURRENT_TEMPERATURE.Controls.Add(this.LBL_LAST_MEASURED_AT);
            this.GRP_TEMPERATURE_GRAPH = new System.Windows.Forms.GroupBox();
            this.GRP_TEMPERATURE_GRAPH.Name = "GRP_TEMPERATURE_GRAPH";
            this.GRP_TEMPERATURE_GRAPH.Location = new System.Drawing.Point(20, 232);
            this.GRP_TEMPERATURE_GRAPH.Size = new System.Drawing.Size(940, 268);
            this.GRP_TEMPERATURE_GRAPH.Text = "온도 추이";
            this.GRP_TEMPERATURE_GRAPH.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.GRP_TEMPERATURE_GRAPH);
            this.PNL_TEMPERATURE_GRAPH = new System.Windows.Forms.Panel();
            this.PNL_TEMPERATURE_GRAPH.Name = "PNL_TEMPERATURE_GRAPH";
            this.PNL_TEMPERATURE_GRAPH.Location = new System.Drawing.Point(0, 0);
            this.PNL_TEMPERATURE_GRAPH.Size = new System.Drawing.Size(0, 0);
            this.PNL_TEMPERATURE_GRAPH.Text = "";
            this.PNL_TEMPERATURE_GRAPH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GRP_TEMPERATURE_GRAPH.Controls.Add(this.PNL_TEMPERATURE_GRAPH);
            this.LBL_GRAPH_PLACEHOLDER = new System.Windows.Forms.Label();
            this.LBL_GRAPH_PLACEHOLDER.Name = "LBL_GRAPH_PLACEHOLDER";
            this.LBL_GRAPH_PLACEHOLDER.Location = new System.Drawing.Point(0, 0);
            this.LBL_GRAPH_PLACEHOLDER.Size = new System.Drawing.Size(0, 0);
            this.LBL_GRAPH_PLACEHOLDER.Text = "측정 시각 · 온도(℃)";
            this.LBL_GRAPH_PLACEHOLDER.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LBL_GRAPH_PLACEHOLDER.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.PNL_TEMPERATURE_GRAPH.Controls.Add(this.LBL_GRAPH_PLACEHOLDER);
            this.GRP_KAKAO_ALERT = new System.Windows.Forms.GroupBox();
            this.GRP_KAKAO_ALERT.Name = "GRP_KAKAO_ALERT";
            this.GRP_KAKAO_ALERT.Location = new System.Drawing.Point(20, 512);
            this.GRP_KAKAO_ALERT.Size = new System.Drawing.Size(940, 100);
            this.GRP_KAKAO_ALERT.Text = "카카오톡 알림";
            this.GRP_KAKAO_ALERT.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.GRP_KAKAO_ALERT);
            this.CHK_ENABLE_KAKAO_ALERT = new System.Windows.Forms.CheckBox();
            this.CHK_ENABLE_KAKAO_ALERT.Name = "CHK_ENABLE_KAKAO_ALERT";
            this.CHK_ENABLE_KAKAO_ALERT.Location = new System.Drawing.Point(18, 25);
            this.CHK_ENABLE_KAKAO_ALERT.Size = new System.Drawing.Size(112, 28);
            this.CHK_ENABLE_KAKAO_ALERT.Text = "알림 사용";
            
            this.GRP_KAKAO_ALERT.Controls.Add(this.CHK_ENABLE_KAKAO_ALERT);
            this.LBL_ALERT_THRESHOLD = new System.Windows.Forms.Label();
            this.LBL_ALERT_THRESHOLD.Name = "LBL_ALERT_THRESHOLD";
            this.LBL_ALERT_THRESHOLD.Location = new System.Drawing.Point(145, 29);
            this.LBL_ALERT_THRESHOLD.Size = new System.Drawing.Size(100, 24);
            this.LBL_ALERT_THRESHOLD.Text = "기준 온도(℃)";
            
            this.GRP_KAKAO_ALERT.Controls.Add(this.LBL_ALERT_THRESHOLD);
            this.NUD_ALERT_THRESHOLD = new System.Windows.Forms.NumericUpDown();
            this.NUD_ALERT_THRESHOLD.Name = "NUD_ALERT_THRESHOLD";
            this.NUD_ALERT_THRESHOLD.Location = new System.Drawing.Point(250, 25);
            this.NUD_ALERT_THRESHOLD.Size = new System.Drawing.Size(80, 28);
            this.NUD_ALERT_THRESHOLD.Text = "";
            this.NUD_ALERT_THRESHOLD.Minimum = -200;
            this.NUD_ALERT_THRESHOLD.Maximum = 850;
            this.NUD_ALERT_THRESHOLD.DecimalPlaces = 1;
            this.NUD_ALERT_THRESHOLD.Value = 40;
            this.GRP_KAKAO_ALERT.Controls.Add(this.NUD_ALERT_THRESHOLD);
            this.LBL_ALERT_DURATION_SECONDS = new System.Windows.Forms.Label();
            this.LBL_ALERT_DURATION_SECONDS.Name = "LBL_ALERT_DURATION_SECONDS";
            this.LBL_ALERT_DURATION_SECONDS.Location = new System.Drawing.Point(350, 29);
            this.LBL_ALERT_DURATION_SECONDS.Size = new System.Drawing.Size(100, 24);
            this.LBL_ALERT_DURATION_SECONDS.Text = "유지 시간(초)";
            
            this.GRP_KAKAO_ALERT.Controls.Add(this.LBL_ALERT_DURATION_SECONDS);
            this.NUD_ALERT_DURATION_SECONDS = new System.Windows.Forms.NumericUpDown();
            this.NUD_ALERT_DURATION_SECONDS.Name = "NUD_ALERT_DURATION_SECONDS";
            this.NUD_ALERT_DURATION_SECONDS.Location = new System.Drawing.Point(455, 25);
            this.NUD_ALERT_DURATION_SECONDS.Size = new System.Drawing.Size(75, 28);
            this.NUD_ALERT_DURATION_SECONDS.Text = "";
            this.NUD_ALERT_DURATION_SECONDS.Maximum = 3600;
            this.GRP_KAKAO_ALERT.Controls.Add(this.NUD_ALERT_DURATION_SECONDS);
            this.LBL_ALERT_STATUS = new System.Windows.Forms.Label();
            this.LBL_ALERT_STATUS.Name = "LBL_ALERT_STATUS";
            this.LBL_ALERT_STATUS.Location = new System.Drawing.Point(18, 63);
            this.LBL_ALERT_STATUS.Size = new System.Drawing.Size(890, 24);
            this.LBL_ALERT_STATUS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.LBL_ALERT_STATUS.Text = "전송 기록 없음";
            
            this.GRP_KAKAO_ALERT.Controls.Add(this.LBL_ALERT_STATUS);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox GRP_SENSOR_CONNECTION;
        private System.Windows.Forms.Label LBL_SENSOR_IP;
        private System.Windows.Forms.TextBox TXT_SENSOR_IP;
        private System.Windows.Forms.Label LBL_SENSOR_PORT;
        private System.Windows.Forms.TextBox TXT_SENSOR_PORT;
        private System.Windows.Forms.Button BTN_CONNECT;
        private System.Windows.Forms.Button BTN_STOP_MONITORING;
        private System.Windows.Forms.Label LBL_CONNECTION_STATUS;
        private System.Windows.Forms.GroupBox GRP_CURRENT_TEMPERATURE;
        private System.Windows.Forms.Label LBL_CURRENT_TEMPERATURE;
        private System.Windows.Forms.Label LBL_LAST_MEASURED_AT;
        private System.Windows.Forms.GroupBox GRP_TEMPERATURE_GRAPH;
        private System.Windows.Forms.Panel PNL_TEMPERATURE_GRAPH;
        private System.Windows.Forms.Label LBL_GRAPH_PLACEHOLDER;
        private System.Windows.Forms.GroupBox GRP_KAKAO_ALERT;
        private System.Windows.Forms.CheckBox CHK_ENABLE_KAKAO_ALERT;
        private System.Windows.Forms.Label LBL_ALERT_THRESHOLD;
        private System.Windows.Forms.NumericUpDown NUD_ALERT_THRESHOLD;
        private System.Windows.Forms.Label LBL_ALERT_DURATION_SECONDS;
        private System.Windows.Forms.NumericUpDown NUD_ALERT_DURATION_SECONDS;
        private System.Windows.Forms.Label LBL_ALERT_STATUS;
    }
}
