using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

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

        }

        private void AddFiles_Click(object sender, EventArgs e)
        {

        }

        private void fileSystemWatcher1_Changed(object sender, FileSystemEventArgs e)
        {

        }
    }
}
