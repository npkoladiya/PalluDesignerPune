using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.ComponentModel;

namespace GithubDEvelopedCode
{
    public class PartySelectForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedParty { get; private set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string DesignName { get; private set; } // Updated serialization visibility

        private ComboBox cmbParty;
        private TextBox txtDesignName;
        private Button btnOK;
        private Button btnCancel;

        public PartySelectForm(List<string> partyNames, string currentDesignName = "")
        {
            Text = "Select Party and Enter Design Name";
            Width = 350;
            Height = 180;

            Label lblParty = new Label { Text = "Party Name:", Left = 10, Top = 20, Width = 80 };
            cmbParty = new ComboBox { Left = 100, Top = 18, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbParty.Items.AddRange(partyNames.ToArray());
            if (partyNames.Count > 0) cmbParty.SelectedIndex = 0;

            Label lblDesign = new Label { Text = "Design Name:", Left = 10, Top = 60, Width = 80 };
            txtDesignName = new TextBox { Left = 100, Top = 58, Width = 200, Text = currentDesignName };

            btnOK = new Button { Text = "OK", Left = 100, Top = 100, Width = 80, DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Cancel", Left = 220, Top = 100, Width = 80, DialogResult = DialogResult.Cancel };

            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDesignName.Text))
                {
                    MessageBox.Show("Please enter a design name.");
                    DialogResult = DialogResult.None;
                    return;
                }
                SelectedParty = cmbParty.SelectedItem?.ToString();
                DesignName = txtDesignName.Text.Trim();
            };

            Controls.Add(lblParty);
            Controls.Add(cmbParty);
            Controls.Add(lblDesign);
            Controls.Add(txtDesignName);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);

            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }
    }
}