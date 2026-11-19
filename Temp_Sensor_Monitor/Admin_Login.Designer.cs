namespace Temp_Sensor_Monitor
{
    partial class Admin_Login
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(368, 224);
            this.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "Admin_Login";
            this.Text = "관리자 로그인";
            this.PNL_LOGIN = new System.Windows.Forms.Panel();
            this.PNL_LOGIN.Name = "PNL_LOGIN";
            this.PNL_LOGIN.Location = new System.Drawing.Point(24, 12);
            this.PNL_LOGIN.Size = new System.Drawing.Size(320, 200);
            this.PNL_LOGIN.Text = "";
            this.Controls.Add(this.PNL_LOGIN);
            this.LBL_TITLE = new System.Windows.Forms.Label();
            this.LBL_TITLE.Name = "LBL_TITLE";
            this.LBL_TITLE.Location = new System.Drawing.Point(0, 4);
            this.LBL_TITLE.Size = new System.Drawing.Size(320, 38);
            this.LBL_TITLE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LBL_TITLE.Text = "온도 센서 모니터";
            this.LBL_TITLE.Font = new System.Drawing.Font("Malgun Gothic", 19F, System.Drawing.FontStyle.Bold);
            this.PNL_LOGIN.Controls.Add(this.LBL_TITLE);
            this.LBL_ADMIN_CODE = new System.Windows.Forms.Label();
            this.LBL_ADMIN_CODE.Name = "LBL_ADMIN_CODE";
            this.LBL_ADMIN_CODE.Location = new System.Drawing.Point(0, 62);
            this.LBL_ADMIN_CODE.Size = new System.Drawing.Size(320, 24);
            this.LBL_ADMIN_CODE.Text = "관리자 인증번호";
            
            this.PNL_LOGIN.Controls.Add(this.LBL_ADMIN_CODE);
            this.TXT_ADMIN_CODE = new System.Windows.Forms.TextBox();
            this.TXT_ADMIN_CODE.Name = "TXT_ADMIN_CODE";
            this.TXT_ADMIN_CODE.Location = new System.Drawing.Point(0, 88);
            this.TXT_ADMIN_CODE.Size = new System.Drawing.Size(320, 26);
            this.TXT_ADMIN_CODE.TabIndex = 0;
            this.TXT_ADMIN_CODE.Text = "";
            this.TXT_ADMIN_CODE.UseSystemPasswordChar = true;
            this.PNL_LOGIN.Controls.Add(this.TXT_ADMIN_CODE);
            this.BTN_LOGIN = new System.Windows.Forms.Button();
            this.BTN_LOGIN.Name = "BTN_LOGIN";
            this.BTN_LOGIN.Location = new System.Drawing.Point(0, 126);
            this.BTN_LOGIN.Size = new System.Drawing.Size(320, 34);
            this.BTN_LOGIN.TabIndex = 1;
            this.BTN_LOGIN.UseVisualStyleBackColor = true;
            this.BTN_LOGIN.Text = "로그인";
            this.PNL_LOGIN.Controls.Add(this.BTN_LOGIN);
            this.LBL_LOGIN_ERROR = new System.Windows.Forms.Label();
            this.LBL_LOGIN_ERROR.Name = "LBL_LOGIN_ERROR";
            this.LBL_LOGIN_ERROR.Location = new System.Drawing.Point(0, 169);
            this.LBL_LOGIN_ERROR.Size = new System.Drawing.Size(320, 28);
            this.LBL_LOGIN_ERROR.Text = "";
            this.LBL_LOGIN_ERROR.ForeColor = System.Drawing.Color.Firebrick;
            this.PNL_LOGIN.Controls.Add(this.LBL_LOGIN_ERROR);
            this.AcceptButton = this.BTN_LOGIN;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel PNL_LOGIN;
        private System.Windows.Forms.Label LBL_TITLE;
        private System.Windows.Forms.Label LBL_ADMIN_CODE;
        private System.Windows.Forms.TextBox TXT_ADMIN_CODE;
        private System.Windows.Forms.Button BTN_LOGIN;
        private System.Windows.Forms.Label LBL_LOGIN_ERROR;
    }
}
