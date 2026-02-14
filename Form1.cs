using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Directory_Files_Names
{
   
    public partial class Form1 : Form
    {
        FolderBrowserDialog fb;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGetFiles_Click(object sender, EventArgs e)
        {
            getFiles();
        }

        private void btnCopyNames_Click(object sender, EventArgs e)
        {
            copyNames();
        }

        private void btnSaveNames_Click(object sender, EventArgs e)
        {
            saveNames();
        }

        private void getFiles()
        {
            try
            {              
                fb = new FolderBrowserDialog();
                fb.RootFolder = Environment.SpecialFolder.Desktop;
                if (fb.ShowDialog() == DialogResult.OK)
                {
                    txtFilesNames.Clear();
                    txtPath.Clear();
                    txtPath.Text = fb.SelectedPath;                    
                    string[] files = Directory.GetFiles(fb.SelectedPath);              
                 
                    for(int i=0; i<files.Length; i++)
                    {
                        string fileName = Path.GetFileName(files[i]);
                        txtFilesNames.Text += fileName+Environment.NewLine;                        
                    }
                    lblFilesNumber.Text = "Number Of Files : ";
                    lblFilesNumber.Text += files.Length;
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }         
        }

        private void copyNames()
        {
            try
            {
                Clipboard.SetText(txtFilesNames.Text);
                MessageBox.Show("Names copied successfully !", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void saveNames()
        {

            if (txtFilesNames.Text != "" && txtPath.Text !="")
            {
                try
                {                    
                    SaveFileDialog sf = new SaveFileDialog();
                    sf.Filter = "Text Files|*.txt";
                    sf.FileName = Path.GetFileName(fb.SelectedPath);            
                    if (sf.ShowDialog() == DialogResult.OK)
                    {
                        StreamWriter sw = new StreamWriter(sf.FileName);
                        sw.WriteLine(txtFilesNames.Text);
                        sw.Close();
                        MessageBox.Show("Names saved in file !","Done",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    }                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("No Items To Save !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }           
    }
}

