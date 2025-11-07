using System.Text;

namespace RPS
{
    partial class SettingsForm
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
            this.roundCount = new System.Windows.Forms.NumericUpDown();
            this.roundCountLabel = new System.Windows.Forms.Label();
            this.cheatLabel = new System.Windows.Forms.Label();
            this.cheatCheck = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.roundCount)).BeginInit();
            this.SuspendLayout();
            // 
            // roundCount
            // 
            this.roundCount.Location = new System.Drawing.Point(173, 50);
            this.roundCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.roundCount.Name = "roundCount";
            this.roundCount.Size = new System.Drawing.Size(45, 20);
            this.roundCount.TabIndex = 0;
            this.roundCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // roundCountLabel
            // 
            this.roundCountLabel.AutoSize = true;
            this.roundCountLabel.Location = new System.Drawing.Point(13, 50);
            this.roundCountLabel.Name = "roundCountLabel";
            this.roundCountLabel.Size = new System.Drawing.Size(102, 13);
            this.roundCountLabel.TabIndex = 1;
            this.roundCountLabel.Text = "Number of Rounds: ";
            // 
            // cheatLabel
            // 
            this.cheatLabel.AutoSize = true;
            this.cheatLabel.Location = new System.Drawing.Point(13, 21);
            this.cheatLabel.Name = "cheatLabel";
            this.cheatLabel.Size = new System.Drawing.Size(152, 13);
            this.cheatLabel.TabIndex = 2;
            this.cheatLabel.Text = "Cheat (see computer choice)? ";
            // 
            // cheatCheck
            // 
            this.cheatCheck.AutoSize = true;
            this.cheatCheck.Location = new System.Drawing.Point(173, 21);
            this.cheatCheck.Name = "cheatCheck";
            this.cheatCheck.Size = new System.Drawing.Size(15, 14);
            this.cheatCheck.TabIndex = 3;
            this.cheatCheck.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(230, 82);
            this.Controls.Add(this.cheatCheck);
            this.Controls.Add(this.cheatLabel);
            this.Controls.Add(this.roundCountLabel);
            this.Controls.Add(this.roundCount);
            this.Name = "SettingsForm";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.roundCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown roundCount;
        private System.Windows.Forms.Label roundCountLabel;
        private System.Windows.Forms.Label cheatLabel;
        private System.Windows.Forms.CheckBox cheatCheck;
    }
}