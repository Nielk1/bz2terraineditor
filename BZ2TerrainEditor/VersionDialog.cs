using System;
using System.Windows.Forms;

namespace BZ2TerrainEditor
{
    /// <summary>
    /// Which set of TER versions a <see cref="VersionDialog"/> offers.
    /// </summary>
    public enum VersionScope
    {
        /// <summary>Versions in the same family as the current terrain (a lossless save/re-tag).</summary>
        SameFamily,
        /// <summary>Versions in the other family (a lossy conversion, used for export).</summary>
        OtherFamily,

        AnyFamily,
    }

    /// <summary>
    /// Modal dialog that lets the user choose the TER version to write. Depending on
    /// <paramref name="scope"/> it offers either the versions in the current
    /// terrain's family (a lossless save) or the versions in the other family (a lossy
    /// conversion for export). The pre-selected entry is the current version for same-family,
    /// or the newest version of the target family for cross-family.
    /// </summary>
    public partial class VersionDialog : Form
    {
        private uint version;
        private uint maxVersion;

        /// <summary>The version the user chose (valid after <see cref="Form.DialogResult"/> is OK).</summary>
        public uint TargetVersion => this.version;

        /// <summary>
        /// Creates the dialog offering versions according to <paramref name="scope"/> relative to
        /// <paramref name="currentVersion"/> (clamped to 0-6).
        /// </summary>
        public VersionDialog(uint currentVersion, VersionScope scope)
        {
            this.InitializeComponent();
            if (currentVersion > 6)
                currentVersion = 6;
            bool curBz2 = currentVersion < 4;

            uint minVersion, maxVersion;
            if (scope != VersionScope.AnyFamily)
            {
                if (scope == VersionScope.SameFamily)
                {
                    minVersion = curBz2 ? 0u : 4u;
                    maxVersion = curBz2 ? 3u : 6u;
                }
                else
                {
                    minVersion = curBz2 ? 4u : 0u;
                    maxVersion = curBz2 ? 6u : 3u;
                }
            }
            else
            {
                minVersion = 0u;
                maxVersion = 6u;
            }
            this.maxVersion = maxVersion;

            if (scope != VersionScope.AnyFamily)
            {
                bool targetIsBzcc = (scope == VersionScope.SameFamily) ? !curBz2 : curBz2;
                string familyName = targetIsBzcc ? "BZCC" : "BZ2";
                this.infoLabel.Text = (scope == VersionScope.SameFamily)
                    ? string.Format("Choose the {0} version to save this terrain as.", familyName)
                    : string.Format("Choose the {0} version to export as.\r\nThis is a lossy conversion and is saved as a copy; the current file is left unchanged.", familyName);
                this.versionDescription.Text = targetIsBzcc
                    ? "6 - BZCC (latest)\r\n5 - BZCC\r\n4 - BZCC (no \"compression\")"
                    : "3 - BZ2\r\n2 - Old\r\n1 - Old\r\n0 - Ancient";

                // Rebuild the dropdown from maxVersion down to minVersion.
                this.versionSelector.Items.Clear();
                for (uint v = maxVersion; v >= minVersion && v <= maxVersion; v--)
                    this.versionSelector.Items.Add(v.ToString());

                // Pre-select: the current version (same family) or the newest of the target family.
                uint initial = (scope == VersionScope.SameFamily) ? currentVersion : maxVersion;
                if (!this.versionSelector.Items.Contains(initial.ToString()))
                    initial = maxVersion;
                this.versionSelector.SelectedIndex = (int)(maxVersion - initial);
            }
            else
            {
                // leave text and mission list alone

                // Pre-select: the current version.
                uint initial = currentVersion;
                if (!this.versionSelector.Items.Contains(initial.ToString()))
                    initial = maxVersion;
                this.versionSelector.SelectedIndex = (int)(maxVersion - initial);
            }
        }

        private void versionSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.version = (uint)(this.maxVersion - this.versionSelector.SelectedIndex);
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.version = (uint)(this.maxVersion - this.versionSelector.SelectedIndex);
            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}