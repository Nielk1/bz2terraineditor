namespace BZ2TerrainEditor
{
    partial class VersionDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            infoLabel = new Label();
            versionSelector = new ComboBox();
            okButton = new Button();
            cancelButton = new Button();
            versionDescription = new Label();
            SuspendLayout();
            // 
            // infoLabel
            // 
            infoLabel.AutoSize = true;
            infoLabel.Location = new Point(14, 10);
            infoLabel.Margin = new Padding(4, 0, 4, 0);
            infoLabel.Name = "infoLabel";
            infoLabel.Size = new Size(250, 15);
            infoLabel.TabIndex = 0;
            infoLabel.Text = "Choose the TER version to write this terrain as.";
            // 
            // versionSelector
            // 
            versionSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            versionSelector.FormattingEnabled = true;
            versionSelector.Items.AddRange(new object[] { "6", "5", "4", "3", "2", "1", "0" });
            versionSelector.Location = new Point(14, 39);
            versionSelector.Margin = new Padding(4, 3, 4, 3);
            versionSelector.Name = "versionSelector";
            versionSelector.Size = new Size(139, 23);
            versionSelector.TabIndex = 1;
            versionSelector.SelectedIndexChanged += versionSelector_SelectedIndexChanged;
            // 
            // okButton
            // 
            okButton.Location = new Point(163, 38);
            okButton.Margin = new Padding(4, 3, 4, 3);
            okButton.Name = "okButton";
            okButton.Size = new Size(88, 27);
            okButton.TabIndex = 2;
            okButton.Text = "&OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(258, 38);
            cancelButton.Margin = new Padding(4, 3, 4, 3);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(88, 27);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "&Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // versionDescription
            // 
            versionDescription.AutoSize = true;
            versionDescription.Location = new Point(14, 72);
            versionDescription.Margin = new Padding(4, 0, 4, 0);
            versionDescription.Name = "versionDescription";
            versionDescription.Size = new Size(160, 105);
            versionDescription.TabIndex = 4;
            versionDescription.Text = "6 - BZCC (latest)\r\n5 - BZCC\r\n4 - BZCC (no \"compression\")\r\n3 - BZ2\r\n2 - Old\r\n1 - Old\r\n0 - Ancient";
            // 
            // VersionDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(359, 189);
            Controls.Add(versionDescription);
            Controls.Add(cancelButton);
            Controls.Add(okButton);
            Controls.Add(versionSelector);
            Controls.Add(infoLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "VersionDialog";
            Text = "Choose TER version";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.ComboBox versionSelector;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label versionDescription;
    }
}