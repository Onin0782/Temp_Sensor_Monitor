namespace Temp_Sensor_Monitor
{
    partial class Main
    {
        private void InitializeComponent()
        {
            this.MENU_MAIN = new System.Windows.Forms.MenuStrip();
            this.MI_TEMPERATURE_MONITOR = new System.Windows.Forms.ToolStripMenuItem();
            this.MI_TEMPERATURE_LOG = new System.Windows.Forms.ToolStripMenuItem();
            this.MI_ADMIN_SETTINGS = new System.Windows.Forms.ToolStripMenuItem();
            this.MENU_MAIN.SuspendLayout();
            this.SuspendLayout();

            this.MENU_MAIN.Name = "MENU_MAIN";
            this.MENU_MAIN.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.MI_TEMPERATURE_MONITOR, this.MI_TEMPERATURE_LOG, this.MI_ADMIN_SETTINGS
            });
            this.MI_TEMPERATURE_MONITOR.Name = "MI_TEMPERATURE_MONITOR";
            this.MI_TEMPERATURE_MONITOR.Text = "온도측정";
            this.MI_TEMPERATURE_MONITOR.Click += new System.EventHandler(this.OpenTemperatureMonitor);
            this.MI_TEMPERATURE_LOG.Name = "MI_TEMPERATURE_LOG";
            this.MI_TEMPERATURE_LOG.Text = "온도로그";
            this.MI_TEMPERATURE_LOG.Click += new System.EventHandler(this.OpenTemperatureLog);
            this.MI_ADMIN_SETTINGS.Name = "MI_ADMIN_SETTINGS";
            this.MI_ADMIN_SETTINGS.Text = "관리자 관련";
            this.MI_ADMIN_SETTINGS.Click += new System.EventHandler(this.OpenAdminSettings);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 710);
            this.Controls.Add(this.MENU_MAIN);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.MENU_MAIN;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "온도 센서 모니터";

            this.MENU_MAIN.ResumeLayout(false);
            this.MENU_MAIN.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip MENU_MAIN;
        private System.Windows.Forms.ToolStripMenuItem MI_TEMPERATURE_MONITOR;
        private System.Windows.Forms.ToolStripMenuItem MI_TEMPERATURE_LOG;
        private System.Windows.Forms.ToolStripMenuItem MI_ADMIN_SETTINGS;
    }
}
