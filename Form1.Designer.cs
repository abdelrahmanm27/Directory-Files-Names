
namespace Directory_Files_Names
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnGetFiles = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtFilesNames = new System.Windows.Forms.TextBox();
            this.btnCopyNames = new System.Windows.Forms.Button();
            this.lblFilesNumber = new System.Windows.Forms.Label();
            this.btnSaveNames = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtPath);
            this.panel1.Controls.Add(this.btnGetFiles);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(621, 105);
            this.panel1.TabIndex = 0;
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(17, 38);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(459, 27);
            this.txtPath.TabIndex = 1;
            // 
            // btnGetFiles
            // 
            this.btnGetFiles.BackColor = System.Drawing.Color.Teal;
            this.btnGetFiles.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnGetFiles.FlatAppearance.BorderSize = 3;
            this.btnGetFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetFiles.ForeColor = System.Drawing.Color.White;
            this.btnGetFiles.Location = new System.Drawing.Point(494, 31);
            this.btnGetFiles.Name = "btnGetFiles";
            this.btnGetFiles.Size = new System.Drawing.Size(107, 40);
            this.btnGetFiles.TabIndex = 0;
            this.btnGetFiles.Text = "Get Files";
            this.btnGetFiles.UseVisualStyleBackColor = false;
            this.btnGetFiles.Click += new System.EventHandler(this.btnGetFiles_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.txtFilesNames);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 160);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(621, 240);
            this.panel2.TabIndex = 0;
            // 
            // txtFilesNames
            // 
            this.txtFilesNames.BackColor = System.Drawing.Color.White;
            this.txtFilesNames.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFilesNames.Location = new System.Drawing.Point(0, 0);
            this.txtFilesNames.Multiline = true;
            this.txtFilesNames.Name = "txtFilesNames";
            this.txtFilesNames.ReadOnly = true;
            this.txtFilesNames.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFilesNames.Size = new System.Drawing.Size(619, 238);
            this.txtFilesNames.TabIndex = 0;
            // 
            // btnCopyNames
            // 
            this.btnCopyNames.BackColor = System.Drawing.Color.Teal;
            this.btnCopyNames.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnCopyNames.FlatAppearance.BorderSize = 3;
            this.btnCopyNames.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyNames.ForeColor = System.Drawing.Color.White;
            this.btnCopyNames.Location = new System.Drawing.Point(450, 112);
            this.btnCopyNames.Name = "btnCopyNames";
            this.btnCopyNames.Size = new System.Drawing.Size(159, 40);
            this.btnCopyNames.TabIndex = 2;
            this.btnCopyNames.Text = "Copy Names";
            this.btnCopyNames.UseVisualStyleBackColor = false;
            this.btnCopyNames.Click += new System.EventHandler(this.btnCopyNames_Click);
            // 
            // lblFilesNumber
            // 
            this.lblFilesNumber.AutoSize = true;
            this.lblFilesNumber.Location = new System.Drawing.Point(12, 122);
            this.lblFilesNumber.Name = "lblFilesNumber";
            this.lblFilesNumber.Size = new System.Drawing.Size(140, 19);
            this.lblFilesNumber.TabIndex = 3;
            this.lblFilesNumber.Text = "Number Of Files : ";
            // 
            // btnSaveNames
            // 
            this.btnSaveNames.BackColor = System.Drawing.Color.Teal;
            this.btnSaveNames.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnSaveNames.FlatAppearance.BorderSize = 3;
            this.btnSaveNames.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveNames.ForeColor = System.Drawing.Color.White;
            this.btnSaveNames.Location = new System.Drawing.Point(211, 112);
            this.btnSaveNames.Name = "btnSaveNames";
            this.btnSaveNames.Size = new System.Drawing.Size(159, 40);
            this.btnSaveNames.TabIndex = 4;
            this.btnSaveNames.Text = "Save Names";
            this.btnSaveNames.UseVisualStyleBackColor = false;
            this.btnSaveNames.Click += new System.EventHandler(this.btnSaveNames_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(621, 400);
            this.Controls.Add(this.btnSaveNames);
            this.Controls.Add(this.lblFilesNumber);
            this.Controls.Add(this.btnCopyNames);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Tahoma", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Directory Files Names";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnGetFiles;
        private System.Windows.Forms.TextBox txtFilesNames;
        private System.Windows.Forms.Button btnCopyNames;
        private System.Windows.Forms.Label lblFilesNumber;
        private System.Windows.Forms.Button btnSaveNames;
    }
}

