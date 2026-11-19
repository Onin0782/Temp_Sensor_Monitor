namespace Temp_Sensor_Monitor
{
    partial class Admin_Setting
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
            this.TAB_ADMIN_SETTINGS = new System.Windows.Forms.TabControl();
            this.TAB_MY_PAGE = new System.Windows.Forms.TabPage();
            this.GRP_MY_PROFILE = new System.Windows.Forms.GroupBox();
            this.LBL_MY_NAME_TITLE = new System.Windows.Forms.Label();
            this.LBL_MY_NAME = new System.Windows.Forms.Label();
            this.LBL_MY_REGISTERED_AT_TITLE = new System.Windows.Forms.Label();
            this.LBL_MY_REGISTERED_AT = new System.Windows.Forms.Label();
            this.BTN_REISSUE_MY_CODE = new System.Windows.Forms.Button();
            this.TAB_ADMIN_REGISTER = new System.Windows.Forms.TabPage();
            this.GRP_ADMIN_REGISTER = new System.Windows.Forms.GroupBox();
            this.LBL_NEW_ADMIN_NAME = new System.Windows.Forms.Label();
            this.TXT_NEW_ADMIN_NAME = new System.Windows.Forms.TextBox();
            this.BTN_REGISTER_ADMIN = new System.Windows.Forms.Button();
            this.LBL_ISSUED_ADMIN_CODE = new System.Windows.Forms.Label();
            this.TXT_ISSUED_ADMIN_CODE = new System.Windows.Forms.TextBox();
            this.BTN_COPY_ADMIN_CODE = new System.Windows.Forms.Button();
            this.TAB_ADMIN_SETTINGS.SuspendLayout();
            this.TAB_MY_PAGE.SuspendLayout();
            this.GRP_MY_PROFILE.SuspendLayout();
            this.TAB_ADMIN_REGISTER.SuspendLayout();
            this.GRP_ADMIN_REGISTER.SuspendLayout();
            this.SuspendLayout();
            // 
            // TAB_ADMIN_SETTINGS
            // 
            this.TAB_ADMIN_SETTINGS.Controls.Add(this.TAB_MY_PAGE);
            this.TAB_ADMIN_SETTINGS.Controls.Add(this.TAB_ADMIN_REGISTER);
            this.TAB_ADMIN_SETTINGS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TAB_ADMIN_SETTINGS.Location = new System.Drawing.Point(0, 0);
            this.TAB_ADMIN_SETTINGS.Name = "TAB_ADMIN_SETTINGS";
            this.TAB_ADMIN_SETTINGS.SelectedIndex = 0;
            this.TAB_ADMIN_SETTINGS.Size = new System.Drawing.Size(512, 244);
            this.TAB_ADMIN_SETTINGS.TabIndex = 0;
            // 
            // TAB_MY_PAGE
            // 
            this.TAB_MY_PAGE.Controls.Add(this.GRP_MY_PROFILE);
            this.TAB_MY_PAGE.Location = new System.Drawing.Point(4, 32);
            this.TAB_MY_PAGE.Name = "TAB_MY_PAGE";
            this.TAB_MY_PAGE.Size = new System.Drawing.Size(504, 208);
            this.TAB_MY_PAGE.TabIndex = 0;
            this.TAB_MY_PAGE.Text = "마이페이지";
            // 
            // GRP_MY_PROFILE
            // 
            this.GRP_MY_PROFILE.Controls.Add(this.LBL_MY_NAME_TITLE);
            this.GRP_MY_PROFILE.Controls.Add(this.LBL_MY_NAME);
            this.GRP_MY_PROFILE.Controls.Add(this.LBL_MY_REGISTERED_AT_TITLE);
            this.GRP_MY_PROFILE.Controls.Add(this.LBL_MY_REGISTERED_AT);
            this.GRP_MY_PROFILE.Controls.Add(this.BTN_REISSUE_MY_CODE);
            this.GRP_MY_PROFILE.Location = new System.Drawing.Point(14, 12);
            this.GRP_MY_PROFILE.Name = "GRP_MY_PROFILE";
            this.GRP_MY_PROFILE.Size = new System.Drawing.Size(476, 158);
            this.GRP_MY_PROFILE.TabIndex = 0;
            this.GRP_MY_PROFILE.TabStop = false;
            this.GRP_MY_PROFILE.Text = "내 관리자 정보";
            // 
            // LBL_MY_NAME_TITLE
            // 
            this.LBL_MY_NAME_TITLE.Location = new System.Drawing.Point(32, 29);
            this.LBL_MY_NAME_TITLE.Name = "LBL_MY_NAME_TITLE";
            this.LBL_MY_NAME_TITLE.Size = new System.Drawing.Size(66, 24);
            this.LBL_MY_NAME_TITLE.TabIndex = 0;
            this.LBL_MY_NAME_TITLE.Text = "이름 : ";
            // 
            // LBL_MY_NAME
            // 
            this.LBL_MY_NAME.Location = new System.Drawing.Point(92, 29);
            this.LBL_MY_NAME.Name = "LBL_MY_NAME";
            this.LBL_MY_NAME.Size = new System.Drawing.Size(290, 24);
            this.LBL_MY_NAME.TabIndex = 1;
            this.LBL_MY_NAME.Text = "—";
            // 
            // LBL_MY_REGISTERED_AT_TITLE
            // 
            this.LBL_MY_REGISTERED_AT_TITLE.Location = new System.Drawing.Point(16, 61);
            this.LBL_MY_REGISTERED_AT_TITLE.Name = "LBL_MY_REGISTERED_AT_TITLE";
            this.LBL_MY_REGISTERED_AT_TITLE.Size = new System.Drawing.Size(115, 24);
            this.LBL_MY_REGISTERED_AT_TITLE.TabIndex = 2;
            this.LBL_MY_REGISTERED_AT_TITLE.Text = "등록일 : ";
            // 
            // LBL_MY_REGISTERED_AT
            // 
            this.LBL_MY_REGISTERED_AT.Location = new System.Drawing.Point(102, 61);
            this.LBL_MY_REGISTERED_AT.Name = "LBL_MY_REGISTERED_AT";
            this.LBL_MY_REGISTERED_AT.Size = new System.Drawing.Size(280, 24);
            this.LBL_MY_REGISTERED_AT.TabIndex = 3;
            this.LBL_MY_REGISTERED_AT.Text = "—";
            // 
            // BTN_REISSUE_MY_CODE
            // 
            this.BTN_REISSUE_MY_CODE.Location = new System.Drawing.Point(96, 108);
            this.BTN_REISSUE_MY_CODE.Name = "BTN_REISSUE_MY_CODE";
            this.BTN_REISSUE_MY_CODE.Size = new System.Drawing.Size(286, 32);
            this.BTN_REISSUE_MY_CODE.TabIndex = 4;
            this.BTN_REISSUE_MY_CODE.Text = "인증번호 재발급";
            this.BTN_REISSUE_MY_CODE.UseVisualStyleBackColor = true;
            // 
            // TAB_ADMIN_REGISTER
            // 
            this.TAB_ADMIN_REGISTER.Controls.Add(this.GRP_ADMIN_REGISTER);
            this.TAB_ADMIN_REGISTER.Location = new System.Drawing.Point(4, 32);
            this.TAB_ADMIN_REGISTER.Name = "TAB_ADMIN_REGISTER";
            this.TAB_ADMIN_REGISTER.Size = new System.Drawing.Size(504, 208);
            this.TAB_ADMIN_REGISTER.TabIndex = 1;
            this.TAB_ADMIN_REGISTER.Text = "관리자 등록";
            // 
            // GRP_ADMIN_REGISTER
            // 
            this.GRP_ADMIN_REGISTER.Controls.Add(this.LBL_NEW_ADMIN_NAME);
            this.GRP_ADMIN_REGISTER.Controls.Add(this.TXT_NEW_ADMIN_NAME);
            this.GRP_ADMIN_REGISTER.Controls.Add(this.BTN_REGISTER_ADMIN);
            this.GRP_ADMIN_REGISTER.Controls.Add(this.LBL_ISSUED_ADMIN_CODE);
            this.GRP_ADMIN_REGISTER.Controls.Add(this.TXT_ISSUED_ADMIN_CODE);
            this.GRP_ADMIN_REGISTER.Controls.Add(this.BTN_COPY_ADMIN_CODE);
            this.GRP_ADMIN_REGISTER.Location = new System.Drawing.Point(14, 12);
            this.GRP_ADMIN_REGISTER.Name = "GRP_ADMIN_REGISTER";
            this.GRP_ADMIN_REGISTER.Size = new System.Drawing.Size(476, 174);
            this.GRP_ADMIN_REGISTER.TabIndex = 0;
            this.GRP_ADMIN_REGISTER.TabStop = false;
            this.GRP_ADMIN_REGISTER.Text = "새 관리자 정보";
            // 
            // LBL_NEW_ADMIN_NAME
            // 
            this.LBL_NEW_ADMIN_NAME.Location = new System.Drawing.Point(16, 34);
            this.LBL_NEW_ADMIN_NAME.Name = "LBL_NEW_ADMIN_NAME";
            this.LBL_NEW_ADMIN_NAME.Size = new System.Drawing.Size(125, 24);
            this.LBL_NEW_ADMIN_NAME.TabIndex = 0;
            this.LBL_NEW_ADMIN_NAME.Text = "관리자 이름 : ";
            // 
            // TXT_NEW_ADMIN_NAME
            // 
            this.TXT_NEW_ADMIN_NAME.Location = new System.Drawing.Point(140, 31);
            this.TXT_NEW_ADMIN_NAME.Name = "TXT_NEW_ADMIN_NAME";
            this.TXT_NEW_ADMIN_NAME.Size = new System.Drawing.Size(318, 30);
            this.TXT_NEW_ADMIN_NAME.TabIndex = 1;
            // 
            // BTN_REGISTER_ADMIN
            // 
            this.BTN_REGISTER_ADMIN.Location = new System.Drawing.Point(140, 69);
            this.BTN_REGISTER_ADMIN.Name = "BTN_REGISTER_ADMIN";
            this.BTN_REGISTER_ADMIN.Size = new System.Drawing.Size(318, 32);
            this.BTN_REGISTER_ADMIN.TabIndex = 2;
            this.BTN_REGISTER_ADMIN.Text = "등록 및 인증번호 발급";
            this.BTN_REGISTER_ADMIN.UseVisualStyleBackColor = true;
            // 
            // LBL_ISSUED_ADMIN_CODE
            // 
            this.LBL_ISSUED_ADMIN_CODE.Location = new System.Drawing.Point(41, 120);
            this.LBL_ISSUED_ADMIN_CODE.Name = "LBL_ISSUED_ADMIN_CODE";
            this.LBL_ISSUED_ADMIN_CODE.Size = new System.Drawing.Size(90, 24);
            this.LBL_ISSUED_ADMIN_CODE.TabIndex = 3;
            this.LBL_ISSUED_ADMIN_CODE.Text = "인증번호 : ";
            // 
            // TXT_ISSUED_ADMIN_CODE
            // 
            this.TXT_ISSUED_ADMIN_CODE.Font = new System.Drawing.Font("Consolas", 9F);
            this.TXT_ISSUED_ADMIN_CODE.Location = new System.Drawing.Point(140, 122);
            this.TXT_ISSUED_ADMIN_CODE.Name = "TXT_ISSUED_ADMIN_CODE";
            this.TXT_ISSUED_ADMIN_CODE.ReadOnly = true;
            this.TXT_ISSUED_ADMIN_CODE.Size = new System.Drawing.Size(234, 25);
            this.TXT_ISSUED_ADMIN_CODE.TabIndex = 4;
            // 
            // BTN_COPY_ADMIN_CODE
            // 
            this.BTN_COPY_ADMIN_CODE.Enabled = false;
            this.BTN_COPY_ADMIN_CODE.Location = new System.Drawing.Point(387, 120);
            this.BTN_COPY_ADMIN_CODE.Name = "BTN_COPY_ADMIN_CODE";
            this.BTN_COPY_ADMIN_CODE.Size = new System.Drawing.Size(70, 30);
            this.BTN_COPY_ADMIN_CODE.TabIndex = 5;
            this.BTN_COPY_ADMIN_CODE.Text = "복사";
            this.BTN_COPY_ADMIN_CODE.UseVisualStyleBackColor = true;
            // 
            // Admin_Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 244);
            this.Controls.Add(this.TAB_ADMIN_SETTINGS);
            this.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.MinimumSize = new System.Drawing.Size(528, 283);
            this.Name = "Admin_Setting";
            this.Text = "관리자 설정";
            this.TAB_ADMIN_SETTINGS.ResumeLayout(false);
            this.TAB_MY_PAGE.ResumeLayout(false);
            this.GRP_MY_PROFILE.ResumeLayout(false);
            this.TAB_ADMIN_REGISTER.ResumeLayout(false);
            this.GRP_ADMIN_REGISTER.ResumeLayout(false);
            this.GRP_ADMIN_REGISTER.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl TAB_ADMIN_SETTINGS;
        private System.Windows.Forms.TabPage TAB_MY_PAGE;
        private System.Windows.Forms.TabPage TAB_ADMIN_REGISTER;
        private System.Windows.Forms.GroupBox GRP_MY_PROFILE;
        private System.Windows.Forms.Label LBL_MY_NAME_TITLE;
        private System.Windows.Forms.Label LBL_MY_NAME;
        private System.Windows.Forms.Label LBL_MY_REGISTERED_AT_TITLE;
        private System.Windows.Forms.Label LBL_MY_REGISTERED_AT;
        private System.Windows.Forms.Button BTN_REISSUE_MY_CODE;
        private System.Windows.Forms.GroupBox GRP_ADMIN_REGISTER;
        private System.Windows.Forms.Label LBL_NEW_ADMIN_NAME;
        private System.Windows.Forms.TextBox TXT_NEW_ADMIN_NAME;
        private System.Windows.Forms.Button BTN_REGISTER_ADMIN;
        private System.Windows.Forms.Label LBL_ISSUED_ADMIN_CODE;
        private System.Windows.Forms.TextBox TXT_ISSUED_ADMIN_CODE;
        private System.Windows.Forms.Button BTN_COPY_ADMIN_CODE;
    }
}