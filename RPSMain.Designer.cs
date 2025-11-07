namespace RPS
{
    partial class RPSMain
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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.beginGameBtn = new System.Windows.Forms.Button();
            this.title = new System.Windows.Forms.Label();
            this.rockBtn = new System.Windows.Forms.Button();
            this.paperBtn = new System.Windows.Forms.Button();
            this.scissorsBtn = new System.Windows.Forms.Button();
            this.gameText = new System.Windows.Forms.Label();
            this.resultText = new System.Windows.Forms.Label();
            this.settingsBtn = new System.Windows.Forms.Button();
            this.statsBtn = new System.Windows.Forms.Button();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // beginGameBtn
            // 
            this.beginGameBtn.Location = new System.Drawing.Point(181, 55);
            this.beginGameBtn.Name = "beginGameBtn";
            this.beginGameBtn.Size = new System.Drawing.Size(111, 23);
            this.beginGameBtn.TabIndex = 0;
            this.beginGameBtn.Text = "Begin Game";
            this.beginGameBtn.UseVisualStyleBackColor = true;
            this.beginGameBtn.Click += new System.EventHandler(this.beginGameBtn_Click);
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(115, 15);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(248, 24);
            this.title.TabIndex = 1;
            this.title.Text = "ROCK PAPER SCISSORS";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rockBtn
            // 
            this.rockBtn.Enabled = false;
            this.rockBtn.Location = new System.Drawing.Point(50, 325);
            this.rockBtn.Name = "rockBtn";
            this.rockBtn.Size = new System.Drawing.Size(75, 23);
            this.rockBtn.TabIndex = 2;
            this.rockBtn.Text = "ROCK";
            this.rockBtn.UseVisualStyleBackColor = true;
            this.rockBtn.Click += new System.EventHandler(this.rockBtn_Click);
            // 
            // paperBtn
            // 
            this.paperBtn.Enabled = false;
            this.paperBtn.Location = new System.Drawing.Point(200, 325);
            this.paperBtn.Name = "paperBtn";
            this.paperBtn.Size = new System.Drawing.Size(75, 23);
            this.paperBtn.TabIndex = 3;
            this.paperBtn.Text = "PAPER";
            this.paperBtn.UseVisualStyleBackColor = true;
            this.paperBtn.Click += new System.EventHandler(this.paperBtn_Click);
            // 
            // scissorsBtn
            // 
            this.scissorsBtn.Enabled = false;
            this.scissorsBtn.Location = new System.Drawing.Point(350, 325);
            this.scissorsBtn.Name = "scissorsBtn";
            this.scissorsBtn.Size = new System.Drawing.Size(75, 23);
            this.scissorsBtn.TabIndex = 4;
            this.scissorsBtn.Text = "SCISSORS";
            this.scissorsBtn.UseVisualStyleBackColor = true;
            this.scissorsBtn.Click += new System.EventHandler(this.scissorsBtn_Click);
            // 
            // gameText
            // 
            this.gameText.AutoSize = true;
            this.gameText.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gameText.Location = new System.Drawing.Point(134, 134);
            this.gameText.Name = "gameText";
            this.gameText.Size = new System.Drawing.Size(0, 24);
            this.gameText.TabIndex = 5;
            this.gameText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // resultText
            // 
            this.resultText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.resultText.AutoSize = true;
            this.resultText.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultText.Location = new System.Drawing.Point(158, 196);
            this.resultText.Name = "resultText";
            this.resultText.Size = new System.Drawing.Size(0, 31);
            this.resultText.TabIndex = 6;
            this.resultText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // settingsBtn
            // 
            this.settingsBtn.Location = new System.Drawing.Point(402, 12);
            this.settingsBtn.Name = "settingsBtn";
            this.settingsBtn.Size = new System.Drawing.Size(70, 23);
            this.settingsBtn.TabIndex = 7;
            this.settingsBtn.Text = "SETTINGS";
            this.settingsBtn.UseVisualStyleBackColor = true;
            this.settingsBtn.Click += new System.EventHandler(this.settingsBtn_Click);
            // 
            // statsBtn
            // 
            this.statsBtn.Location = new System.Drawing.Point(402, 41);
            this.statsBtn.Name = "statsBtn";
            this.statsBtn.Size = new System.Drawing.Size(70, 23);
            this.statsBtn.TabIndex = 8;
            this.statsBtn.Text = "STATS";
            this.statsBtn.UseVisualStyleBackColor = true;
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // RPSMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 361);
            this.Controls.Add(this.statsBtn);
            this.Controls.Add(this.settingsBtn);
            this.Controls.Add(this.resultText);
            this.Controls.Add(this.gameText);
            this.Controls.Add(this.scissorsBtn);
            this.Controls.Add(this.paperBtn);
            this.Controls.Add(this.rockBtn);
            this.Controls.Add(this.title);
            this.Controls.Add(this.beginGameBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "RPSMain";
            this.Text = "ROCK PAPER SCISSORS";
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button beginGameBtn;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Button rockBtn;
        private System.Windows.Forms.Button paperBtn;
        private System.Windows.Forms.Button scissorsBtn;
        private System.Windows.Forms.Label gameText;
        private System.Windows.Forms.Label resultText;
        private System.Windows.Forms.Button settingsBtn;
        private System.Windows.Forms.Button statsBtn;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
    }
}

