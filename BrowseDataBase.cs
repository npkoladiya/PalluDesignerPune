using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GithubDEvelopedCode
{
    public partial class OpenDatabaseWindow : Form
    {
        private TextBox txtFilePath;
        private Button btnBrowse;
        private Button btnOk;
        private Button btnCancel;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DatabaseFilePath { get; private set; }

        public OpenDatabaseWindow()
        {
            this.Text = "Select Database File";
            this.Width = 400;
            this.Height = 150;

            txtFilePath = new TextBox() { Left = 10, Top = 20, Width = 250 };
            btnBrowse = new Button() { Text = "Browse...", Left = 270, Top = 18, Width = 80 };
            btnBrowse.Click += BtnBrowse_Click;

            btnOk = new Button() { Text = "OK", Left = 200, Top = 60, Width = 75 };
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button() { Text = "Cancel", Left = 285, Top = 60, Width = 75 };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(txtFilePath);
            this.Controls.Add(btnBrowse);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Database Files (*.db;*.sqlite;*.mdf)|*.db;*.sqlite;*.mdf|All Files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = ofd.FileName;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a database file path.");
                return;
            }
            DatabaseFilePath = txtFilePath.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
