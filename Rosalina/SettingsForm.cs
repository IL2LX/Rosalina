using Rosalina.ext;
using System;
using System.Windows.Forms;

namespace Rosalina
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            ConfManager.SaveConfig();
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkEnableLogging_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(chkEnableLogging.Checked);
            ConfManager.Destination_Logs = chkEnableLogging.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox3.Checked);
            ConfManager.Entering_Room_Logs = checkBox3.Checked;
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox5.Checked);
            ConfManager.OSC_Logs = checkBox5.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox1.Checked);
            ConfManager.OnPlayerJoined_Logs = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox2.Checked);
            ConfManager.OnPlayerLeft_Logs = checkBox2.Checked;
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox6.Checked);
            ConfManager.Video_PlayBack_Logs = checkBox6.Checked;
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox7.Checked);
            ConfManager.UdonDownloads_Logs = checkBox7.Checked;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox4.Checked);
            ConfManager.VRCCamera_Logs = checkBox4.Checked;
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox8.Checked);
            ConfManager.VRCItem_Logs = checkBox8.Checked;
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox9.Checked);
            ConfManager.Discord_Logs = checkBox9.Checked;
        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox11.Checked);
            ConfManager.OnPlayerJoined_Logs_OSC = checkBox11.Checked;
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox10.Checked);
            ConfManager.OnPlayerLeft_Logs_OSC = checkBox10.Checked;
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox13.Checked);
            ConfManager.VRCItem_Logs_OSC = checkBox13.Checked;
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox12.Checked);
            ConfManager.AvatarManager_Logs = checkBox12.Checked;
        }


        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox14.Checked);
            ConfManager.AvatarManager_Logs_OSC = checkBox14.Checked;
        }

        private void checkBox15_CheckedChanged(object sender, EventArgs e)
        {
            AudioHelper.Toggle(checkBox15.Checked);
            ConfManager.CustomLoadingMusic = checkBox15.Checked;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            chkEnableLogging.Checked = ConfManager.Destination_Logs;
            checkBox3.Checked = ConfManager.Entering_Room_Logs;
            checkBox5.Checked = ConfManager.OSC_Logs;
            checkBox1.Checked = ConfManager.OnPlayerJoined_Logs;
            checkBox2.Checked = ConfManager.OnPlayerLeft_Logs;
            checkBox6.Checked = ConfManager.Video_PlayBack_Logs;
            chkEnableLogging.Checked = ConfManager.Destination_Logs;
            checkBox7.Checked = ConfManager.UdonDownloads_Logs;
            checkBox4.Checked = ConfManager.VRCCamera_Logs;
            checkBox8.Checked = ConfManager.VRCItem_Logs;
            checkBox9.Checked = ConfManager.Discord_Logs;
            checkBox11.Checked = ConfManager.OnPlayerJoined_Logs_OSC;
            checkBox10.Checked = ConfManager.OnPlayerLeft_Logs_OSC;
            checkBox13.Checked = ConfManager.VRCItem_Logs_OSC;
            checkBox12.Checked = ConfManager.AvatarManager_Logs;
            checkBox14.Checked = ConfManager.AvatarManager_Logs_OSC;
            checkBox15.Checked = ConfManager.CustomLoadingMusic;
        }
    }
}
