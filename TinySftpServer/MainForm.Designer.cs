namespace Rebex.TinySftpServer
{
    partial class MainForm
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
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.StartStopButton = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuClearLog = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutBox = new System.Windows.Forms.RichTextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.LogLevelCombo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LinkToHomepage = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.LinkToBuruServer = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LinkToDrive = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.menuItemShow = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemExit = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.NotifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.LogRichTextBox = new Rebex.TinySftpServer.RichTextBoxExtra();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // StartStopButton
            // 
            this.StartStopButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.StartStopButton.Location = new System.Drawing.Point(4, 202);
            this.StartStopButton.Name = "StartStopButton";
            this.StartStopButton.Size = new System.Drawing.Size(208, 32);
            this.StartStopButton.TabIndex = 0;
            this.StartStopButton.Text = "Start";
            this.StartStopButton.UseVisualStyleBackColor = true;
            this.StartStopButton.Click += new System.EventHandler(this.StartStopButton_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuClearLog});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(102, 26);
            // 
            // menuClearLog
            // 
            this.menuClearLog.Name = "menuClearLog";
            this.menuClearLog.Size = new System.Drawing.Size(101, 22);
            this.menuClearLog.Text = "Clear";
            this.menuClearLog.Click += new System.EventHandler(this.menuClearLog_Click);
            // 
            // AboutBox
            // 
            this.AboutBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AboutBox.Location = new System.Drawing.Point(216, 4);
            this.AboutBox.Name = "AboutBox";
            this.AboutBox.ReadOnly = true;
            this.AboutBox.Size = new System.Drawing.Size(516, 230);
            this.AboutBox.TabIndex = 5;
            this.AboutBox.Text = "";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.ErrorImage = null;
            this.pictureBox2.Location = new System.Drawing.Point(34, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(141, 37);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 17);
            this.label1.TabIndex = 6;
            this.label1.Text = "Rebex Tiny SFTP Server";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LogLevelCombo
            // 
            this.LogLevelCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LogLevelCombo.FormattingEnabled = true;
            this.LogLevelCombo.Location = new System.Drawing.Point(74, 177);
            this.LogLevelCombo.Name = "LogLevelCombo";
            this.LogLevelCombo.Size = new System.Drawing.Size(138, 21);
            this.LogLevelCombo.TabIndex = 7;
            this.LogLevelCombo.SelectionChangeCommitted += new System.EventHandler(this.LogLevelCombo_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Log level:";
            // 
            // LinkToHomepage
            // 
            this.LinkToHomepage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LinkToHomepage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.LinkToHomepage.ForeColor = System.Drawing.Color.Blue;
            this.LinkToHomepage.Location = new System.Drawing.Point(0, 57);
            this.LinkToHomepage.Name = "LinkToHomepage";
            this.LinkToHomepage.Size = new System.Drawing.Size(208, 17);
            this.LinkToHomepage.TabIndex = 9;
            this.LinkToHomepage.Text = "www.rebex.net/tiny-sftp-server";
            this.LinkToHomepage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.LinkToHomepage.Click += new System.EventHandler(this.LinkToHomepage_Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(0, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(208, 28);
            this.label3.TabIndex = 10;
            this.label3.Text = "Want something more powerful?\r\nGet full-featured SFTP/SSH/FTP server:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LinkToBuruServer
            // 
            this.LinkToBuruServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LinkToBuruServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.LinkToBuruServer.ForeColor = System.Drawing.Color.Blue;
            this.LinkToBuruServer.Location = new System.Drawing.Point(0, 106);
            this.LinkToBuruServer.Name = "LinkToBuruServer";
            this.LinkToBuruServer.Size = new System.Drawing.Size(208, 17);
            this.LinkToBuruServer.TabIndex = 11;
            this.LinkToBuruServer.Text = "www.rebex.net/buru-sftp-server";
            this.LinkToBuruServer.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.LinkToBuruServer.Click += new System.EventHandler(this.LinkToBuruServer_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.LinkToDrive);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.LinkToBuruServer);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.LinkToHomepage);
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(208, 168);
            this.panel1.TabIndex = 12;
            // 
            // LinkToDrive
            // 
            this.LinkToDrive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LinkToDrive.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.LinkToDrive.ForeColor = System.Drawing.Color.Blue;
            this.LinkToDrive.Location = new System.Drawing.Point(0, 148);
            this.LinkToDrive.Name = "LinkToDrive";
            this.LinkToDrive.Size = new System.Drawing.Size(208, 17);
            this.LinkToDrive.TabIndex = 13;
            this.LinkToDrive.Text = "www.rebex.net/drive";
            this.LinkToDrive.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.LinkToDrive.Click += new System.EventHandler(this.LinkToDrive_Click);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(0, 133);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(208, 17);
            this.label5.TabIndex = 12;
            this.label5.Text = "Access SFTP server as a Windows drive:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // menuItemShow
            // 
            this.menuItemShow.Name = "menuItemShow";
            this.menuItemShow.Size = new System.Drawing.Size(195, 22);
            this.menuItemShow.Text = "Rebex Tiny &SFTP Server";
            this.menuItemShow.Click += new System.EventHandler(this.menuItemShow_Click);
            // 
            // menuItemExit
            // 
            this.menuItemExit.Name = "menuItemExit";
            this.menuItemExit.Size = new System.Drawing.Size(195, 22);
            this.menuItemExit.Text = "E&xit";
            this.menuItemExit.Click += new System.EventHandler(this.menuItemExit_Click);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemShow,
            this.menuItemExit});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(196, 48);
            // 
            // NotifyIcon
            // 
            this.NotifyIcon.ContextMenuStrip = this.contextMenuStrip2;
            this.NotifyIcon.Text = "Rebex Tiny SFTP Server";
            this.NotifyIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.NotifyIcon_Click);
            // 
            // LogRichTextBox
            // 
            this.LogRichTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LogRichTextBox.ContextMenuStrip = this.contextMenuStrip1;
            this.LogRichTextBox.Location = new System.Drawing.Point(4, 238);
            this.LogRichTextBox.MaxCharsCount = 20000;
            this.LogRichTextBox.Name = "LogRichTextBox";
            this.LogRichTextBox.ReadOnly = true;
            this.LogRichTextBox.Size = new System.Drawing.Size(728, 257);
            this.LogRichTextBox.TabIndex = 3;
            this.LogRichTextBox.Text = "";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 499);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LogLevelCombo);
            this.Controls.Add(this.LogRichTextBox);
            this.Controls.Add(this.StartStopButton);
            this.Controls.Add(this.AboutBox);
            this.MinimumSize = new System.Drawing.Size(600, 300);
            this.Name = "MainForm";
            this.Text = "Rebex Tiny SFTP Server";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.contextMenuStrip2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.RichTextBox AboutBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LinkToBuruServer;
        private System.Windows.Forms.Label LinkToHomepage;
        private System.Windows.Forms.ComboBox LogLevelCombo;
        private TinySftpServer.RichTextBoxExtra LogRichTextBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button StartStopButton;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuClearLog;
        private System.Windows.Forms.NotifyIcon NotifyIcon;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem menuItemShow;
        private System.Windows.Forms.ToolStripMenuItem menuItemExit;
        private System.Windows.Forms.Label LinkToDrive;
        private System.Windows.Forms.Label label5;

        #endregion
    }
}

