using System;
using System.Windows.Forms;

namespace BZ2TerrainEditor
{
    /// <summary>
    /// Modal dialog that lets the user choose the TER version (0-6) to write, mirroring the
    /// version selector used when creating a new terrain. The version currently in memory is
    /// pre-selected so the dialog doubles as a "confirm current version" prompt.
    /// </summary>
    public partial class VersionDialog : Form
    {
        private uint version;

        /// <summary>The version the user chose (valid after <see cref="Form.DialogResult"/> is OK).</summary>
        public uint TargetVersion => this.version;

        /// <summary>Creates the dialog with <paramref name="currentVersion"/> pre-selected (clamped to 0-6).</summary>
        public VersionDialog(uint currentVersion = 6)
        {
            this.InitializeComponent();
            if (currentVersion > 6)
                currentVersion = 6;
            // versionSelector is ordered 6,5,4,3,2,1,0 -> index = 6 - version.
            this.versionSelector.SelectedIndex = 6 - (int)currentVersion;
        }

        private void versionSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.version = (uint)(6 - this.versionSelector.SelectedIndex);
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.version = (uint)(6 - this.versionSelector.SelectedIndex);
            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}