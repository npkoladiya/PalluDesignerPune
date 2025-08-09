using System;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Data.SQLite; // Requires System.Data.SQLite NuGet package
using System.Windows.Forms;

namespace GithubDEvelopedCode
{
    public partial class SQLiteConn : Form
    {
        // Move control declarations to class scope so you can access them in event handlers.
        private DataGridView dataGridView;
        private Button writeButton;
        private Button readButton;

        // Update dbPath to include a filename
        string dbPath = @"C:\Users\Lenovo\Downloads\DBPathPalluDesigner\demo.db";
        string connString;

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
        /// Required method for Designer support - do not modify the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {

            
            connString = $"Data Source={dbPath};Version=3;";
            InitializeDatabase();


            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);

            // UI Elements - assign to fields to be accessible in event handlers
            dataGridView = new DataGridView { Left = 10, Top = 10, Width = 400, Height = 200, AllowUserToAddRows = true };
            writeButton = new Button { Text = "Write", Left = 420, Top = 10 };
            readButton = new Button { Text = "Read", Left = 500, Top = 10 };

            this.Controls.Add(dataGridView);
            this.Controls.Add(writeButton);
            this.Controls.Add(readButton);

            writeButton.Click += WriteButton_Click;
            readButton.Click += ReadButton_Click;

            this.Text = "SQLite DataGridView Demo";
            this.Width = 650;
            this.Height = 300;

            // Setup DataGridView columns (example: 2 columns)
            dataGridView.Columns.Add("col1", "Column 1");
            dataGridView.Columns.Add("col2", "Column 2");
        }

        private void WriteButton_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.IsNewRow) continue;
                    string insertCmd = "INSERT INTO demo (col1, col2) VALUES (@col1, @col2)";
                    using (var cmd = new SQLiteCommand(insertCmd, conn))
                    {
                        cmd.Parameters.AddWithValue("@col1", row.Cells[0].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@col2", row.Cells[1].Value?.ToString() ?? "");
                            cmd.ExecuteNonQuery();
                    }
                }
            }
            MessageBox.Show("DataGridView data written to database.");
        }

        private void ReadButton_Click(object sender, EventArgs e)
        {
            dataGridView.Rows.Clear();
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string selectCmd = "SELECT col1, col2 FROM demo";
                using (var cmd = new SQLiteCommand(selectCmd, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dataGridView.Rows.Add(reader["col1"].ToString(), reader["col2"].ToString());
                    }
                }
            }
        }

        private void InitializeDatabase()
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string tableCmd = "CREATE TABLE IF NOT EXISTS demo (id INTEGER PRIMARY KEY, col1 TEXT, col2 TEXT)";
                using (var cmd = new SQLiteCommand(tableCmd, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Execute PRAGMA table_info(demo);
                string pragmaCmd = "PRAGMA table_info(demo);";
                using (var cmd = new SQLiteCommand(pragmaCmd, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"Column: {reader["name"]}, Type: {reader["type"]}");
                    }
                }
            }
        }

        #endregion
    }
}