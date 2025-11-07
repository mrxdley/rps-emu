using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RPS
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            this.FormClosing += SettingsForm_FormClose;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {

        }

        public bool cheating()
        {
            return cheatCheck.Checked;
        }

        public int numberOfRounds()
        {
            return Convert.ToInt16(roundCount.Value);
        }

        private void SettingsForm_FormClose(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }
    }
}
