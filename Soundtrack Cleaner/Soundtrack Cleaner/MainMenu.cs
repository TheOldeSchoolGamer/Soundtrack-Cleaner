using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Soundtrack_Cleaner
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void SaveSettings_Click(object sender, EventArgs e)
        {

        }

        private void AutoConfig_CheckedChanged(object sender, EventArgs e)
        {
            if (AutoConfig.Checked == true)
            {
                CutStartSilence.Enabled = false;
                CutEndSilence.Enabled = false;
                LoopFlag.Enabled = false;
                LoopCount.Enabled = false;
                LoopCountUnit.Enabled = false;
                FadeFlag.Enabled = false;
                FadeGroup.Enabled = false;

            }
            if (AutoConfig.Checked == false)
            {
                CutStartSilence.Enabled = true;
                CutEndSilence.Enabled = true;
                LoopFlag.Enabled = true;
                LoopCount.Enabled = true;
                LoopCountUnit.Enabled = true;
                FadeFlag.Enabled = true;
                FadeGroup.Enabled = true;
            }
        }

        private void CutStartSilence_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CutEndSilence_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void LoopFlag_CheckedChanged(object sender, EventArgs e)
        {
            if (LoopFlag.Checked == false)
            {
                LoopCount.Enabled = false;
                LoopCount.Visible = false;
                LoopCountUnit.Visible = false;
            }
            else
            {
                LoopCount.Enabled = true;
                LoopCount.Visible = true;
                LoopCountUnit.Visible = true;
            }
        }

        private void LoopCount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void LoopCountUnit_Click(object sender, EventArgs e)
        {

        }

        private void FadeFlag_CheckedChanged(object sender, EventArgs e)
        {
            if (FadeFlag.Checked == true)
            {
                FadeGroup.Enabled = true;
            }
            else
            {
                FadeGroup.Enabled = false;
            }
        }

        private void FadeGroup_Enter(object sender, EventArgs e)
        {

        }

        private void SetTimeFlag_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void SetTimeCount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void SetTimeCountUnit_Click(object sender, EventArgs e)
        {

        }

        private void PropTimeFlag_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void AutoFadeFlag_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void AutoMeasuresCount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void AutoMeasuresCountUnit_Click(object sender, EventArgs e)
        {

        }

        private void StartButton_Click(object sender, EventArgs e)
        {

            List<string> Tasks = new List<string>();

            foreach (ListViewItem item in JobQueueView.Items)
            {
                Tasks.Add(item.Tag.ToString());
            }

            if (Tasks.Count == 0) //Prevents Null related errors in AudioProccessor
            {
                MessageBox.Show(
                    "There are no files to format.", // Message text
                    "File Error",                     // Window title
                    MessageBoxButtons.OK,                   // Button(s) to display
                    MessageBoxIcon.Error                    // Red 'X' error icon
                );

            } else
            {
                bool[] flags = {
                    AutoConfig.Checked,
                    CutStartSilence.Checked,
                    CutEndSilence.Checked,
                    LoopFlag.Checked,
                    FadeFlag.Checked,
                    SetTimeFlag.Checked,
                    PropTimeFlag.Checked,
                    AutoFadeFlag.Checked
                };
                decimal[] counts =
                {
                    LoopCount.Value,
                    SetTimeCount.Value,
                    AutoMeasuresCount.Value
                };
                AudioProcessor.JobQueue(Tasks, flags, counts);

                JobQueueView.Items.Clear();
            }
        }

        private void AddFiles_Click(object sender, EventArgs e)
        {
            var fileContent = string.Empty;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "c:\\";
                openFileDialog.Filter = "Waveform files (*.wav)|*.wav|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        FileInfo fileInfo = new FileInfo(filePath);

                        string fileName = fileInfo.Name;
                        decimal sizeInMBytes = fileInfo.Length / 1000.0M;


                        ListViewItem item = new ListViewItem(
                            fileName.Substring(0,
                            fileName.LastIndexOf("."))); //Col. 1: File Name


                        //Col. 2: File Size
                        if (sizeInMBytes >= 1000M)
                        {
                            item.SubItems.Add(Math.Round(sizeInMBytes/1000, 2) + " MB");
                        } else
                        {
                            item.SubItems.Add(Math.Round(sizeInMBytes, 2) + " kB");

                        }
                        

                        item.SubItems.Add(fileName.Substring(
                            fileName.LastIndexOf(".")+1)); //Col. 3: File Type

                        item.Tag = filePath; //Full File Path for Referencing

                        List<string> tags = AudioProcessor.MetaSampler(filePath);
                        foreach (string tag in tags)
                        {
                            item.SubItems.Add(tag);
                        }


                        JobQueueView.Items.Add(item);
                    }
                }
            }
        }

        private void fileSystemWatcher1_Changed(object sender, FileSystemEventArgs e)
        {

        }

        private void JobQueueView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
