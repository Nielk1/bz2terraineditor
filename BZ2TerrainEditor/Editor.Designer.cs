namespace BZ2TerrainEditor
{
	partial class Editor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Editor));
            menu = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuFileNew = new ToolStripMenuItem();
            menuFileOpen = new ToolStripMenuItem();
            menuFileSave = new ToolStripMenuItem();
            menuFileSaveAs = new ToolStripMenuItem();
            menuFileExportAsVersion = new ToolStripMenuItem();
            menuFileSeperator1 = new ToolStripSeparator();
            menuFileExit = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuHelpForums = new ToolStripMenuItem();
            menuHelpAbout = new ToolStripMenuItem();
            tools = new ToolStrip();
            toolsNew = new ToolStripButton();
            toolsOpen = new ToolStripButton();
            toolsSave = new ToolStripButton();
            toolsSaveAs = new ToolStripButton();
            toolsAbout = new ToolStripButton();
            heightMapGroup = new GroupBox();
            heightMapOverlay = new PictureBox();
            heightMapToolbar = new ToolStrip();
            heightMapImport = new ToolStripButton();
            heightMapExport = new ToolStripButton();
            heightMapSeparator1 = new ToolStripSeparator();
            heightMapTranslatePan = new ToolStripButton();
            heightMapTranslate = new ToolStripButton();
            heightMapNormalize = new ToolStripButton();
            heightMapOverlayCheck = new ToolStripButton();
            heightMapMinMaxLabel = new ToolStripLabel();
            heightMapPreview = new PictureBox();
            colorMapGroup = new GroupBox();
            colorMapToolbar = new ToolStrip();
            colorMapImport = new ToolStripButton();
            colorMapExport = new ToolStripButton();
            colorMapPreview = new PictureBox();
            normalMapGroup = new GroupBox();
            normalMapToolbar = new ToolStrip();
            normalMapImport = new ToolStripButton();
            normalMapExport = new ToolStripButton();
            normalMapPreview = new PictureBox();
            cellMapGroup = new GroupBox();
            cellMapToolbar = new ToolStrip();
            cellMapImportCliff = new ToolStripButton();
            cellMapExportCliff = new ToolStripButton();
            cellMapSeparator1 = new ToolStripSeparator();
            cellMapImportWater = new ToolStripButton();
            cellMapExportWater = new ToolStripButton();
            cellMapSeparator2 = new ToolStripSeparator();
            cellMapImportBuilding = new ToolStripButton();
            cellMapExportBuilding = new ToolStripButton();
            cellMapSeparator3 = new ToolStripSeparator();
            cellMapImportLava = new ToolStripButton();
            cellMapExportLava = new ToolStripButton();
            cellMapSeparator4 = new ToolStripSeparator();
            cellMapImportSloped = new ToolStripButton();
            cellMapExportSloped = new ToolStripButton();
            cellMapPreview = new PictureBox();
            alphaMap1Group = new GroupBox();
            alphaMap1Toolbar = new ToolStrip();
            alphaMap1Import = new ToolStripButton();
            alphaMap1Export = new ToolStripButton();
            alphaMap1Preview = new PictureBox();
            alphaMap2Group = new GroupBox();
            alphaMap2Toolbar = new ToolStrip();
            alphaMap2Import = new ToolStripButton();
            alphaMap2Export = new ToolStripButton();
            alphaMap2Preview = new PictureBox();
            alphaMap3Group = new GroupBox();
            alphaMap3Toolbar = new ToolStrip();
            alphaMap3Import = new ToolStripButton();
            alphaMap3Export = new ToolStripButton();
            alphaMap3Preview = new PictureBox();
            flowLayout = new FlowLayoutPanel();
            tileMapGroup = new GroupBox();
            tileMap3Preview = new PictureBox();
            tileMap2Preview = new PictureBox();
            tileMap1Preview = new PictureBox();
            tileMapToolbar = new ToolStrip();
            tileMap0Import = new ToolStripButton();
            tileMap0Export = new ToolStripButton();
            tileMapSeparator1 = new ToolStripSeparator();
            tileMap1Import = new ToolStripButton();
            tileMap1Export = new ToolStripButton();
            tileMapSeparator2 = new ToolStripSeparator();
            tileMap2Import = new ToolStripButton();
            tileMap2Export = new ToolStripButton();
            tileMapSeparator3 = new ToolStripSeparator();
            tileMap3Import = new ToolStripButton();
            tileMap3Export = new ToolStripButton();
            tileMap0Preview = new PictureBox();
            rotationMapGroup = new GroupBox();
            rotationMap3Preview = new PictureBox();
            rotationMap2Preview = new PictureBox();
            rotationMap1Preview = new PictureBox();
            rotationMapToolbar = new ToolStrip();
            rotationMap0Import = new ToolStripButton();
            rotationMap0Export = new ToolStripButton();
            rotationMapSeparator1 = new ToolStripSeparator();
            rotationMap1Import = new ToolStripButton();
            rotationMap1Export = new ToolStripButton();
            rotationMapSeparator2 = new ToolStripSeparator();
            rotationMap2Import = new ToolStripButton();
            rotationMap2Export = new ToolStripButton();
            rotationMapSeparator3 = new ToolStripSeparator();
            rotationMap3Import = new ToolStripButton();
            rotationMap3Export = new ToolStripButton();
            rotationMap0Preview = new PictureBox();
            flipMapGroup = new GroupBox();
            flipMap3Preview = new PictureBox();
            flipMap2Preview = new PictureBox();
            flipMap1Preview = new PictureBox();
            flipMapToolbar = new ToolStrip();
            flipMap0Import = new ToolStripButton();
            flipMap0Export = new ToolStripButton();
            flipMapSeparator1 = new ToolStripSeparator();
            flipMap1Import = new ToolStripButton();
            flipMap1Export = new ToolStripButton();
            flipMapSeparator2 = new ToolStripSeparator();
            flipMap2Import = new ToolStripButton();
            flipMap2Export = new ToolStripButton();
            flipMapSeparator3 = new ToolStripSeparator();
            flipMap3Import = new ToolStripButton();
            flipMap3Export = new ToolStripButton();
            flipMap0Preview = new PictureBox();
            scaleMapGroup = new GroupBox();
            scaleMap3Preview = new PictureBox();
            scaleMap2Preview = new PictureBox();
            scaleMap1Preview = new PictureBox();
            scaleMapToolbar = new ToolStrip();
            scaleMap0Import = new ToolStripButton();
            scaleMap0Export = new ToolStripButton();
            scaleMapSeparator1 = new ToolStripSeparator();
            scaleMap1Import = new ToolStripButton();
            scaleMap1Export = new ToolStripButton();
            scaleMapSeparator2 = new ToolStripSeparator();
            scaleMap2Import = new ToolStripButton();
            scaleMap2Export = new ToolStripButton();
            scaleMapSeparator3 = new ToolStripSeparator();
            scaleMap3Import = new ToolStripButton();
            scaleMap3Export = new ToolStripButton();
            scaleMap0Preview = new PictureBox();
            uvModeMapGroup = new GroupBox();
            uvModeMap3Preview = new PictureBox();
            uvModeMap2Preview = new PictureBox();
            uvModeMap1Preview = new PictureBox();
            uvModeMapToolbar = new ToolStrip();
            uvModeMap0Import = new ToolStripButton();
            uvModeMap0Export = new ToolStripButton();
            uvModeMapSeparator1 = new ToolStripSeparator();
            uvModeMap1Import = new ToolStripButton();
            uvModeMap1Export = new ToolStripButton();
            uvModeMapSeparator2 = new ToolStripSeparator();
            uvModeMap2Import = new ToolStripButton();
            uvModeMap2Export = new ToolStripButton();
            uvModeMapSeparator3 = new ToolStripSeparator();
            uvModeMap3Import = new ToolStripButton();
            uvModeMap3Export = new ToolStripButton();
            uvModeMap0Preview = new PictureBox();
            flatnessMapGroup = new GroupBox();
            tileFlatZoneIDs = new PictureBox();
            tileFlatZones = new PictureBox();
            tileFlatnessPreview = new PictureBox();
            tsFlatness = new ToolStrip();
            toolStripButton2 = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButton4 = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripButton6 = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            toolStripButton8 = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            toolStripButton1 = new ToolStripButton();
            tileAverageHeightPreview = new PictureBox();
            menu.SuspendLayout();
            tools.SuspendLayout();
            heightMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)heightMapOverlay).BeginInit();
            heightMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)heightMapPreview).BeginInit();
            colorMapGroup.SuspendLayout();
            colorMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)colorMapPreview).BeginInit();
            normalMapGroup.SuspendLayout();
            normalMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)normalMapPreview).BeginInit();
            cellMapGroup.SuspendLayout();
            cellMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cellMapPreview).BeginInit();
            alphaMap1Group.SuspendLayout();
            alphaMap1Toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)alphaMap1Preview).BeginInit();
            alphaMap2Group.SuspendLayout();
            alphaMap2Toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)alphaMap2Preview).BeginInit();
            alphaMap3Group.SuspendLayout();
            alphaMap3Toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)alphaMap3Preview).BeginInit();
            flowLayout.SuspendLayout();
            tileMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tileMap3Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileMap2Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileMap1Preview).BeginInit();
            tileMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tileMap0Preview).BeginInit();
            rotationMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rotationMap3Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rotationMap2Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rotationMap1Preview).BeginInit();
            rotationMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rotationMap0Preview).BeginInit();
            flipMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)flipMap3Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)flipMap2Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)flipMap1Preview).BeginInit();
            flipMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)flipMap0Preview).BeginInit();
            scaleMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scaleMap3Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)scaleMap2Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)scaleMap1Preview).BeginInit();
            scaleMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scaleMap0Preview).BeginInit();
            uvModeMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)uvModeMap3Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)uvModeMap2Preview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)uvModeMap1Preview).BeginInit();
            uvModeMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)uvModeMap0Preview).BeginInit();
            flatnessMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tileFlatZoneIDs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileFlatZones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileFlatnessPreview).BeginInit();
            tsFlatness.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tileAverageHeightPreview).BeginInit();
            SuspendLayout();
            // 
            // menu
            // 
            menu.Items.AddRange(new ToolStripItem[] { menuFile, menuHelp });
            menu.Location = new Point(0, 0);
            menu.Name = "menu";
            menu.Padding = new Padding(7, 2, 0, 2);
            menu.Size = new Size(1460, 24);
            menu.TabIndex = 0;
            menu.Text = "mainMenu";
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuFileNew, menuFileOpen, menuFileSave, menuFileSaveAs, menuFileExportAsVersion, menuFileSeperator1, menuFileExit });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(37, 20);
            menuFile.Text = "&File";
            // 
            // menuFileNew
            // 
            menuFileNew.Image = Properties.Resources.map;
            menuFileNew.Name = "menuFileNew";
            menuFileNew.Size = new Size(123, 22);
            menuFileNew.Text = "&New...";
            menuFileNew.Click += newTerrain;
            // 
            // menuFileOpen
            // 
            menuFileOpen.Image = Properties.Resources.folder_open;
            menuFileOpen.Name = "menuFileOpen";
            menuFileOpen.Size = new Size(123, 22);
            menuFileOpen.Text = "&Open...";
            menuFileOpen.Click += openTerrain;
            // 
            // menuFileSave
            // 
            menuFileSave.Image = Properties.Resources.disk_black;
            menuFileSave.Name = "menuFileSave";
            menuFileSave.Size = new Size(123, 22);
            menuFileSave.Text = "&Save";
            menuFileSave.Click += saveTerrain;
            // 
            // menuFileSaveAs
            // 
            menuFileSaveAs.Image = Properties.Resources.disks_black;
            menuFileSaveAs.Name = "menuFileSaveAs";
            menuFileSaveAs.Size = new Size(123, 22);
            menuFileSaveAs.Text = "&Save As...";
            menuFileSaveAs.Click += saveAsTerrain;
            // 
            // menuFileExportAsVersion
            // 
            menuFileExportAsVersion.Image = Properties.Resources.disks_black;
            menuFileExportAsVersion.Name = "menuFileExportAsVersion";
            menuFileExportAsVersion.Size = new Size(123, 22);
            menuFileExportAsVersion.Text = "&Export As Version...";
            menuFileExportAsVersion.Click += exportAsVersion;
            // 
            // menuFileSeperator1
            // 
            menuFileSeperator1.Name = "menuFileSeperator1";
            menuFileSeperator1.Size = new Size(120, 6);
            // 
            // menuFileExit
            // 
            menuFileExit.Image = Properties.Resources.cross;
            menuFileExit.Name = "menuFileExit";
            menuFileExit.Size = new Size(123, 22);
            menuFileExit.Text = "&Exit";
            menuFileExit.Click += menuFileExit_Click;
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpForums, menuHelpAbout });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(44, 20);
            menuHelp.Text = "&Help";
            // 
            // menuHelpForums
            // 
            menuHelpForums.Image = Properties.Resources.bzforums;
            menuHelpForums.Name = "menuHelpForums";
            menuHelpForums.Size = new Size(137, 22);
            menuHelpForums.Text = "&BZ2 Forums";
            menuHelpForums.Click += menuHelpForums_Click;
            // 
            // menuHelpAbout
            // 
            menuHelpAbout.Image = Properties.Resources.information;
            menuHelpAbout.Name = "menuHelpAbout";
            menuHelpAbout.Size = new Size(137, 22);
            menuHelpAbout.Text = "&About";
            menuHelpAbout.Click += menuHelpAbout_Click;
            // 
            // tools
            // 
            tools.GripStyle = ToolStripGripStyle.Hidden;
            tools.Items.AddRange(new ToolStripItem[] { toolsNew, toolsOpen, toolsSave, toolsSaveAs, toolsAbout });
            tools.Location = new Point(0, 24);
            tools.Name = "tools";
            tools.Size = new Size(1460, 25);
            tools.TabIndex = 9;
            tools.Text = "toolStrip1";
            // 
            // toolsNew
            // 
            toolsNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolsNew.Image = Properties.Resources.map;
            toolsNew.ImageTransparentColor = Color.Magenta;
            toolsNew.Name = "toolsNew";
            toolsNew.Size = new Size(23, 22);
            toolsNew.Text = "New...";
            toolsNew.Click += newTerrain;
            // 
            // toolsOpen
            // 
            toolsOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolsOpen.Image = Properties.Resources.folder_open;
            toolsOpen.ImageTransparentColor = Color.Magenta;
            toolsOpen.Name = "toolsOpen";
            toolsOpen.Size = new Size(23, 22);
            toolsOpen.Text = "Open...";
            toolsOpen.Click += openTerrain;
            // 
            // toolsSave
            // 
            toolsSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolsSave.Image = Properties.Resources.disk_black;
            toolsSave.ImageTransparentColor = Color.Magenta;
            toolsSave.Name = "toolsSave";
            toolsSave.Size = new Size(23, 22);
            toolsSave.Text = "Save";
            toolsSave.Click += saveTerrain;
            // 
            // toolsSaveAs
            // 
            toolsSaveAs.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolsSaveAs.Image = Properties.Resources.disks_black;
            toolsSaveAs.ImageTransparentColor = Color.Magenta;
            toolsSaveAs.Name = "toolsSaveAs";
            toolsSaveAs.Size = new Size(23, 22);
            toolsSaveAs.Text = "Save As...";
            toolsSaveAs.Click += saveAsTerrain;
            // 
            // toolsAbout
            // 
            toolsAbout.Alignment = ToolStripItemAlignment.Right;
            toolsAbout.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolsAbout.Image = Properties.Resources.information;
            toolsAbout.ImageTransparentColor = Color.Magenta;
            toolsAbout.Name = "toolsAbout";
            toolsAbout.Size = new Size(23, 22);
            toolsAbout.Text = "toolStripButton3";
            toolsAbout.Click += menuHelpAbout_Click;
            // 
            // heightMapGroup
            // 
            heightMapGroup.Controls.Add(heightMapOverlay);
            heightMapGroup.Controls.Add(heightMapToolbar);
            heightMapGroup.Controls.Add(heightMapPreview);
            heightMapGroup.Location = new Point(4, 3);
            heightMapGroup.Margin = new Padding(4, 3, 4, 3);
            heightMapGroup.Name = "heightMapGroup";
            heightMapGroup.Padding = new Padding(4, 3, 4, 3);
            heightMapGroup.Size = new Size(345, 385);
            heightMapGroup.TabIndex = 10;
            heightMapGroup.TabStop = false;
            heightMapGroup.Text = "Height Map";
            // 
            // heightMapOverlay
            // 
            heightMapOverlay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            heightMapOverlay.BackColor = Color.Black;
            heightMapOverlay.Location = new Point(7, 51);
            heightMapOverlay.Margin = new Padding(4, 3, 4, 3);
            heightMapOverlay.Name = "heightMapOverlay";
            heightMapOverlay.Size = new Size(331, 328);
            heightMapOverlay.SizeMode = PictureBoxSizeMode.StretchImage;
            heightMapOverlay.TabIndex = 3;
            heightMapOverlay.TabStop = false;
            heightMapOverlay.Visible = false;
            // 
            // heightMapToolbar
            // 
            heightMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            heightMapToolbar.Items.AddRange(new ToolStripItem[] { heightMapImport, heightMapExport, heightMapSeparator1, heightMapTranslatePan, heightMapTranslate, heightMapNormalize, heightMapOverlayCheck, heightMapMinMaxLabel });
            heightMapToolbar.Location = new Point(4, 19);
            heightMapToolbar.Name = "heightMapToolbar";
            heightMapToolbar.Size = new Size(337, 25);
            heightMapToolbar.TabIndex = 2;
            heightMapToolbar.Text = "toolStrip2";
            // 
            // heightMapImport
            // 
            heightMapImport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            heightMapImport.Image = (Image)resources.GetObject("heightMapImport.Image");
            heightMapImport.ImageTransparentColor = Color.Magenta;
            heightMapImport.Name = "heightMapImport";
            heightMapImport.Size = new Size(23, 22);
            heightMapImport.Text = "Import";
            heightMapImport.Click += heightMapImport_Click;
            // 
            // heightMapExport
            // 
            heightMapExport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            heightMapExport.Image = (Image)resources.GetObject("heightMapExport.Image");
            heightMapExport.ImageTransparentColor = Color.Magenta;
            heightMapExport.Name = "heightMapExport";
            heightMapExport.Size = new Size(23, 22);
            heightMapExport.Text = "Export";
            heightMapExport.Click += heightMapExport_Click;
            // 
            // heightMapSeparator1
            // 
            heightMapSeparator1.Name = "heightMapSeparator1";
            heightMapSeparator1.Size = new Size(6, 25);
            // 
            // heightMapTranslatePan
            // 
            heightMapTranslatePan.DisplayStyle = ToolStripItemDisplayStyle.Image;
            heightMapTranslatePan.Image = Properties.Resources.arrow_move;
            heightMapTranslatePan.ImageTransparentColor = Color.Magenta;
            heightMapTranslatePan.Name = "heightMapTranslatePan";
            heightMapTranslatePan.Size = new Size(23, 22);
            heightMapTranslatePan.Text = "Translate Pan";
            heightMapTranslatePan.Click += heightMapTranslatePan_Click;
            // 
            // heightMapTranslate
            // 
            heightMapTranslate.DisplayStyle = ToolStripItemDisplayStyle.Image;
            heightMapTranslate.Image = Properties.Resources.arrow_resize_090;
            heightMapTranslate.ImageTransparentColor = Color.Magenta;
            heightMapTranslate.Name = "heightMapTranslate";
            heightMapTranslate.Size = new Size(23, 22);
            heightMapTranslate.Text = "Translate Height";
            heightMapTranslate.Click += heightMapTranslate_Click;
            // 
            // heightMapNormalize
            // 
            heightMapNormalize.DisplayStyle = ToolStripItemDisplayStyle.Image;
            heightMapNormalize.Image = Properties.Resources.arrow_rescale_090;
            heightMapNormalize.ImageTransparentColor = Color.Magenta;
            heightMapNormalize.Name = "heightMapNormalize";
            heightMapNormalize.Size = new Size(23, 22);
            heightMapNormalize.Text = "toolStripButton1";
            heightMapNormalize.ToolTipText = "Normalize (Rescale) Height";
            heightMapNormalize.Click += heightMapNormalize_Click;
            // 
            // heightMapOverlayCheck
            // 
            heightMapOverlayCheck.Alignment = ToolStripItemAlignment.Right;
            heightMapOverlayCheck.CheckOnClick = true;
            heightMapOverlayCheck.DisplayStyle = ToolStripItemDisplayStyle.Image;
            heightMapOverlayCheck.Image = Properties.Resources.exclamation_circle;
            heightMapOverlayCheck.ImageTransparentColor = Color.Magenta;
            heightMapOverlayCheck.Name = "heightMapOverlayCheck";
            heightMapOverlayCheck.Size = new Size(23, 22);
            heightMapOverlayCheck.Text = "Overlay heights below 0";
            heightMapOverlayCheck.Click += heightMapOverlayCheck_Click;
            // 
            // heightMapMinMaxLabel
            // 
            heightMapMinMaxLabel.Name = "heightMapMinMaxLabel";
            heightMapMinMaxLabel.Size = new Size(80, 22);
            heightMapMinMaxLabel.Text = "min: 0, max: 0";
            // 
            // heightMapPreview
            // 
            heightMapPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            heightMapPreview.BackColor = Color.Black;
            heightMapPreview.Location = new Point(7, 51);
            heightMapPreview.Margin = new Padding(4, 3, 4, 3);
            heightMapPreview.Name = "heightMapPreview";
            heightMapPreview.Size = new Size(331, 328);
            heightMapPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            heightMapPreview.TabIndex = 1;
            heightMapPreview.TabStop = false;
            heightMapPreview.Click += heightMapPreview_Click;
            // 
            // colorMapGroup
            // 
            colorMapGroup.Controls.Add(colorMapToolbar);
            colorMapGroup.Controls.Add(colorMapPreview);
            colorMapGroup.Location = new Point(357, 3);
            colorMapGroup.Margin = new Padding(4, 3, 4, 3);
            colorMapGroup.Name = "colorMapGroup";
            colorMapGroup.Padding = new Padding(4, 3, 4, 3);
            colorMapGroup.Size = new Size(345, 385);
            colorMapGroup.TabIndex = 10;
            colorMapGroup.TabStop = false;
            colorMapGroup.Text = "Color Map";
            // 
            // colorMapToolbar
            // 
            colorMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            colorMapToolbar.Items.AddRange(new ToolStripItem[] { colorMapImport, colorMapExport });
            colorMapToolbar.Location = new Point(4, 19);
            colorMapToolbar.Name = "colorMapToolbar";
            colorMapToolbar.Size = new Size(337, 25);
            colorMapToolbar.TabIndex = 2;
            colorMapToolbar.Text = "toolStrip2";
            // 
            // colorMapImport
            // 
            colorMapImport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            colorMapImport.Image = (Image)resources.GetObject("colorMapImport.Image");
            colorMapImport.ImageTransparentColor = Color.Magenta;
            colorMapImport.Name = "colorMapImport";
            colorMapImport.Size = new Size(23, 22);
            colorMapImport.Text = "Import";
            colorMapImport.Click += colorMapImport_Click;
            // 
            // colorMapExport
            // 
            colorMapExport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            colorMapExport.Image = Properties.Resources.document_export;
            colorMapExport.ImageTransparentColor = Color.Magenta;
            colorMapExport.Name = "colorMapExport";
            colorMapExport.Size = new Size(23, 22);
            colorMapExport.Text = "Export";
            colorMapExport.Click += colorMapExport_Click;
            // 
            // colorMapPreview
            // 
            colorMapPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            colorMapPreview.BackColor = Color.Black;
            colorMapPreview.Location = new Point(7, 51);
            colorMapPreview.Margin = new Padding(4, 3, 4, 3);
            colorMapPreview.Name = "colorMapPreview";
            colorMapPreview.Size = new Size(331, 328);
            colorMapPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            colorMapPreview.TabIndex = 1;
            colorMapPreview.TabStop = false;
            colorMapPreview.Click += colorMapPreview_Click;
            // 
            // normalMapGroup
            // 
            normalMapGroup.Controls.Add(normalMapToolbar);
            normalMapGroup.Controls.Add(normalMapPreview);
            normalMapGroup.Location = new Point(710, 3);
            normalMapGroup.Margin = new Padding(4, 3, 4, 3);
            normalMapGroup.Name = "normalMapGroup";
            normalMapGroup.Padding = new Padding(4, 3, 4, 3);
            normalMapGroup.Size = new Size(345, 385);
            normalMapGroup.TabIndex = 10;
            normalMapGroup.TabStop = false;
            normalMapGroup.Text = "Normal Map";
            // 
            // normalMapToolbar
            // 
            normalMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            normalMapToolbar.Items.AddRange(new ToolStripItem[] { normalMapImport, normalMapExport });
            normalMapToolbar.Location = new Point(4, 19);
            normalMapToolbar.Name = "normalMapToolbar";
            normalMapToolbar.Size = new Size(337, 25);
            normalMapToolbar.TabIndex = 2;
            normalMapToolbar.Text = "toolStrip2";
            // 
            // normalMapImport
            // 
            normalMapImport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            normalMapImport.Image = (Image)resources.GetObject("normalMapImport.Image");
            normalMapImport.ImageTransparentColor = Color.Magenta;
            normalMapImport.Name = "normalMapImport";
            normalMapImport.Size = new Size(23, 22);
            normalMapImport.Text = "Import";
            normalMapImport.Click += normalMapImport_Click;
            // 
            // normalMapExport
            // 
            normalMapExport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            normalMapExport.Image = (Image)resources.GetObject("normalMapExport.Image");
            normalMapExport.ImageTransparentColor = Color.Magenta;
            normalMapExport.Name = "normalMapExport";
            normalMapExport.Size = new Size(23, 22);
            normalMapExport.Text = "Export";
            normalMapExport.Click += normalMapExport_Click;
            // 
            // normalMapPreview
            // 
            normalMapPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            normalMapPreview.BackColor = Color.Black;
            normalMapPreview.Location = new Point(7, 51);
            normalMapPreview.Margin = new Padding(4, 3, 4, 3);
            normalMapPreview.Name = "normalMapPreview";
            normalMapPreview.Size = new Size(331, 328);
            normalMapPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            normalMapPreview.TabIndex = 1;
            normalMapPreview.TabStop = false;
            normalMapPreview.Click += normalMapPreview_Click;
            // 
            // cellMapGroup
            // 
            cellMapGroup.Controls.Add(cellMapToolbar);
            cellMapGroup.Controls.Add(cellMapPreview);
            cellMapGroup.Location = new Point(1063, 3);
            cellMapGroup.Margin = new Padding(4, 3, 4, 3);
            cellMapGroup.Name = "cellMapGroup";
            cellMapGroup.Padding = new Padding(4, 3, 4, 3);
            cellMapGroup.Size = new Size(345, 385);
            cellMapGroup.TabIndex = 10;
            cellMapGroup.TabStop = false;
            cellMapGroup.Text = "Cell Type Map";
            // 
            // cellMapToolbar
            // 
            cellMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            cellMapToolbar.Items.AddRange(new ToolStripItem[] { cellMapImportCliff, cellMapExportCliff, cellMapSeparator1, cellMapImportWater, cellMapExportWater, cellMapSeparator2, cellMapImportBuilding, cellMapExportBuilding, cellMapSeparator3, cellMapImportLava, cellMapExportLava, cellMapSeparator4, cellMapImportSloped, cellMapExportSloped });
            cellMapToolbar.Location = new Point(4, 19);
            cellMapToolbar.Name = "cellMapToolbar";
            cellMapToolbar.Size = new Size(337, 25);
            cellMapToolbar.TabIndex = 2;
            cellMapToolbar.Text = "toolStrip2";
            // 
            // cellMapImportCliff
            // 
            cellMapImportCliff.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapImportCliff.Image = Properties.Resources.cliff_import;
            cellMapImportCliff.ImageTransparentColor = Color.Magenta;
            cellMapImportCliff.Name = "cellMapImportCliff";
            cellMapImportCliff.Size = new Size(23, 22);
            cellMapImportCliff.Text = "Import Cliff Bitmap";
            cellMapImportCliff.Click += cellMapImportCliff_Click;
            // 
            // cellMapExportCliff
            // 
            cellMapExportCliff.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapExportCliff.Image = Properties.Resources.cliff_export;
            cellMapExportCliff.ImageTransparentColor = Color.Magenta;
            cellMapExportCliff.Name = "cellMapExportCliff";
            cellMapExportCliff.Size = new Size(23, 22);
            cellMapExportCliff.Text = "Export Cliff Bitmap";
            cellMapExportCliff.Click += cellMapExportCliff_Click;
            // 
            // cellMapSeparator1
            // 
            cellMapSeparator1.Name = "cellMapSeparator1";
            cellMapSeparator1.Size = new Size(6, 25);
            // 
            // cellMapImportWater
            // 
            cellMapImportWater.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapImportWater.Image = Properties.Resources.water_import;
            cellMapImportWater.ImageTransparentColor = Color.Magenta;
            cellMapImportWater.Name = "cellMapImportWater";
            cellMapImportWater.Size = new Size(23, 22);
            cellMapImportWater.Text = "Import Water Bitmap";
            cellMapImportWater.Click += cellMapImportWater_Click;
            // 
            // cellMapExportWater
            // 
            cellMapExportWater.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapExportWater.Image = Properties.Resources.water_export;
            cellMapExportWater.ImageTransparentColor = Color.Magenta;
            cellMapExportWater.Name = "cellMapExportWater";
            cellMapExportWater.Size = new Size(23, 22);
            cellMapExportWater.Text = "Export Water Bitmap";
            cellMapExportWater.Click += cellMapExportWater_Click;
            // 
            // cellMapSeparator2
            // 
            cellMapSeparator2.Name = "cellMapSeparator2";
            cellMapSeparator2.Size = new Size(6, 25);
            // 
            // cellMapImportBuilding
            // 
            cellMapImportBuilding.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapImportBuilding.Image = Properties.Resources.building_import;
            cellMapImportBuilding.ImageTransparentColor = Color.Magenta;
            cellMapImportBuilding.Name = "cellMapImportBuilding";
            cellMapImportBuilding.Size = new Size(23, 22);
            cellMapImportBuilding.Text = "Import Building Bitmap";
            cellMapImportBuilding.Click += cellMapImportBuilding_Click;
            // 
            // cellMapExportBuilding
            // 
            cellMapExportBuilding.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapExportBuilding.Image = Properties.Resources.building_export;
            cellMapExportBuilding.ImageTransparentColor = Color.Magenta;
            cellMapExportBuilding.Name = "cellMapExportBuilding";
            cellMapExportBuilding.Size = new Size(23, 22);
            cellMapExportBuilding.Text = "Export Building Bitmap";
            cellMapExportBuilding.Click += cellMapExportBuilding_Click;
            // 
            // cellMapSeparator3
            // 
            cellMapSeparator3.Name = "cellMapSeparator3";
            cellMapSeparator3.Size = new Size(6, 25);
            // 
            // cellMapImportLava
            // 
            cellMapImportLava.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapImportLava.Image = Properties.Resources.fire_import;
            cellMapImportLava.ImageTransparentColor = Color.Magenta;
            cellMapImportLava.Name = "cellMapImportLava";
            cellMapImportLava.Size = new Size(23, 22);
            cellMapImportLava.Text = "Import Lava Bitmap";
            cellMapImportLava.Click += cellMapImportLava_Click;
            // 
            // cellMapExportLava
            // 
            cellMapExportLava.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapExportLava.Image = Properties.Resources.fire_export;
            cellMapExportLava.ImageTransparentColor = Color.Magenta;
            cellMapExportLava.Name = "cellMapExportLava";
            cellMapExportLava.Size = new Size(23, 22);
            cellMapExportLava.Text = "Export Lava Bitmap";
            cellMapExportLava.Click += cellMapExportLava_Click;
            // 
            // cellMapSeparator4
            // 
            cellMapSeparator4.Name = "cellMapSeparator4";
            cellMapSeparator4.Size = new Size(6, 25);
            // 
            // cellMapImportSloped
            // 
            cellMapImportSloped.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapImportSloped.Image = Properties.Resources.sloped_import;
            cellMapImportSloped.ImageTransparentColor = Color.Magenta;
            cellMapImportSloped.Name = "cellMapImportSloped";
            cellMapImportSloped.Size = new Size(23, 22);
            cellMapImportSloped.Text = "Import Sloped Surface Bitmap";
            cellMapImportSloped.Click += cellMapImportSloped_Click;
            // 
            // cellMapExportSloped
            // 
            cellMapExportSloped.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cellMapExportSloped.Image = Properties.Resources.sloped_export;
            cellMapExportSloped.ImageTransparentColor = Color.Magenta;
            cellMapExportSloped.Name = "cellMapExportSloped";
            cellMapExportSloped.Size = new Size(23, 22);
            cellMapExportSloped.Text = "Export Sloped Surface Bitmap";
            cellMapExportSloped.Click += cellMapExportSloped_Click;
            // 
            // cellMapPreview
            // 
            cellMapPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cellMapPreview.BackColor = Color.Black;
            cellMapPreview.Location = new Point(7, 51);
            cellMapPreview.Margin = new Padding(4, 3, 4, 3);
            cellMapPreview.Name = "cellMapPreview";
            cellMapPreview.Size = new Size(331, 328);
            cellMapPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            cellMapPreview.TabIndex = 1;
            cellMapPreview.TabStop = false;
            cellMapPreview.Click += cellMapPreview_Click;
            // 
            // alphaMap1Group
            // 
            alphaMap1Group.Controls.Add(alphaMap1Toolbar);
            alphaMap1Group.Controls.Add(alphaMap1Preview);
            alphaMap1Group.Location = new Point(4, 394);
            alphaMap1Group.Margin = new Padding(4, 3, 4, 3);
            alphaMap1Group.Name = "alphaMap1Group";
            alphaMap1Group.Padding = new Padding(4, 3, 4, 3);
            alphaMap1Group.Size = new Size(345, 385);
            alphaMap1Group.TabIndex = 10;
            alphaMap1Group.TabStop = false;
            alphaMap1Group.Text = "Alpha Map (Layer 1)";
            // 
            // alphaMap1Toolbar
            // 
            alphaMap1Toolbar.GripStyle = ToolStripGripStyle.Hidden;
            alphaMap1Toolbar.Items.AddRange(new ToolStripItem[] { alphaMap1Import, alphaMap1Export });
            alphaMap1Toolbar.Location = new Point(4, 19);
            alphaMap1Toolbar.Name = "alphaMap1Toolbar";
            alphaMap1Toolbar.Size = new Size(337, 25);
            alphaMap1Toolbar.TabIndex = 2;
            alphaMap1Toolbar.Text = "toolStrip2";
            // 
            // alphaMap1Import
            // 
            alphaMap1Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            alphaMap1Import.Image = (Image)resources.GetObject("alphaMap1Import.Image");
            alphaMap1Import.ImageTransparentColor = Color.Magenta;
            alphaMap1Import.Name = "alphaMap1Import";
            alphaMap1Import.Size = new Size(23, 22);
            alphaMap1Import.Text = "Import";
            alphaMap1Import.Click += alphaMap1Import_Click;
            // 
            // alphaMap1Export
            // 
            alphaMap1Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            alphaMap1Export.Image = (Image)resources.GetObject("alphaMap1Export.Image");
            alphaMap1Export.ImageTransparentColor = Color.Magenta;
            alphaMap1Export.Name = "alphaMap1Export";
            alphaMap1Export.Size = new Size(23, 22);
            alphaMap1Export.Text = "Export";
            alphaMap1Export.Click += alphaMap1Export_Click;
            // 
            // alphaMap1Preview
            // 
            alphaMap1Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            alphaMap1Preview.BackColor = Color.Black;
            alphaMap1Preview.Location = new Point(7, 51);
            alphaMap1Preview.Margin = new Padding(4, 3, 4, 3);
            alphaMap1Preview.Name = "alphaMap1Preview";
            alphaMap1Preview.Size = new Size(331, 328);
            alphaMap1Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            alphaMap1Preview.TabIndex = 1;
            alphaMap1Preview.TabStop = false;
            alphaMap1Preview.Click += alphaMap1Preview_Click;
            // 
            // alphaMap2Group
            // 
            alphaMap2Group.Controls.Add(alphaMap2Toolbar);
            alphaMap2Group.Controls.Add(alphaMap2Preview);
            alphaMap2Group.Location = new Point(357, 394);
            alphaMap2Group.Margin = new Padding(4, 3, 4, 3);
            alphaMap2Group.Name = "alphaMap2Group";
            alphaMap2Group.Padding = new Padding(4, 3, 4, 3);
            alphaMap2Group.Size = new Size(345, 385);
            alphaMap2Group.TabIndex = 10;
            alphaMap2Group.TabStop = false;
            alphaMap2Group.Text = "Alpha Map (Layer 2)";
            // 
            // alphaMap2Toolbar
            // 
            alphaMap2Toolbar.GripStyle = ToolStripGripStyle.Hidden;
            alphaMap2Toolbar.Items.AddRange(new ToolStripItem[] { alphaMap2Import, alphaMap2Export });
            alphaMap2Toolbar.Location = new Point(4, 19);
            alphaMap2Toolbar.Name = "alphaMap2Toolbar";
            alphaMap2Toolbar.Size = new Size(337, 25);
            alphaMap2Toolbar.TabIndex = 2;
            alphaMap2Toolbar.Text = "toolStrip2";
            // 
            // alphaMap2Import
            // 
            alphaMap2Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            alphaMap2Import.Image = (Image)resources.GetObject("alphaMap2Import.Image");
            alphaMap2Import.ImageTransparentColor = Color.Magenta;
            alphaMap2Import.Name = "alphaMap2Import";
            alphaMap2Import.Size = new Size(23, 22);
            alphaMap2Import.Text = "Import";
            alphaMap2Import.Click += alphaMap2Import_Click;
            // 
            // alphaMap2Export
            // 
            alphaMap2Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            alphaMap2Export.Image = (Image)resources.GetObject("alphaMap2Export.Image");
            alphaMap2Export.ImageTransparentColor = Color.Magenta;
            alphaMap2Export.Name = "alphaMap2Export";
            alphaMap2Export.Size = new Size(23, 22);
            alphaMap2Export.Text = "Export";
            alphaMap2Export.Click += alphaMap2Export_Click;
            // 
            // alphaMap2Preview
            // 
            alphaMap2Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            alphaMap2Preview.BackColor = Color.Black;
            alphaMap2Preview.Location = new Point(7, 51);
            alphaMap2Preview.Margin = new Padding(4, 3, 4, 3);
            alphaMap2Preview.Name = "alphaMap2Preview";
            alphaMap2Preview.Size = new Size(331, 328);
            alphaMap2Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            alphaMap2Preview.TabIndex = 1;
            alphaMap2Preview.TabStop = false;
            alphaMap2Preview.Click += alphaMap2Preview_Click;
            // 
            // alphaMap3Group
            // 
            alphaMap3Group.Controls.Add(alphaMap3Toolbar);
            alphaMap3Group.Controls.Add(alphaMap3Preview);
            alphaMap3Group.Location = new Point(710, 394);
            alphaMap3Group.Margin = new Padding(4, 3, 4, 3);
            alphaMap3Group.Name = "alphaMap3Group";
            alphaMap3Group.Padding = new Padding(4, 3, 4, 3);
            alphaMap3Group.Size = new Size(345, 385);
            alphaMap3Group.TabIndex = 10;
            alphaMap3Group.TabStop = false;
            alphaMap3Group.Text = "Alpha Map (Layer 3)";
            // 
            // alphaMap3Toolbar
            // 
            alphaMap3Toolbar.GripStyle = ToolStripGripStyle.Hidden;
            alphaMap3Toolbar.Items.AddRange(new ToolStripItem[] { alphaMap3Import, alphaMap3Export });
            alphaMap3Toolbar.Location = new Point(4, 19);
            alphaMap3Toolbar.Name = "alphaMap3Toolbar";
            alphaMap3Toolbar.Size = new Size(337, 25);
            alphaMap3Toolbar.TabIndex = 2;
            alphaMap3Toolbar.Text = "toolStrip2";
            // 
            // alphaMap3Import
            // 
            alphaMap3Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            alphaMap3Import.Image = (Image)resources.GetObject("alphaMap3Import.Image");
            alphaMap3Import.ImageTransparentColor = Color.Magenta;
            alphaMap3Import.Name = "alphaMap3Import";
            alphaMap3Import.Size = new Size(23, 22);
            alphaMap3Import.Text = "Import";
            alphaMap3Import.Click += alphaMap3Import_Click;
            // 
            // alphaMap3Export
            // 
            alphaMap3Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            alphaMap3Export.Image = (Image)resources.GetObject("alphaMap3Export.Image");
            alphaMap3Export.ImageTransparentColor = Color.Magenta;
            alphaMap3Export.Name = "alphaMap3Export";
            alphaMap3Export.Size = new Size(23, 22);
            alphaMap3Export.Text = "Export";
            alphaMap3Export.Click += alphaMap3Export_Click;
            // 
            // alphaMap3Preview
            // 
            alphaMap3Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            alphaMap3Preview.BackColor = Color.Black;
            alphaMap3Preview.Location = new Point(7, 51);
            alphaMap3Preview.Margin = new Padding(4, 3, 4, 3);
            alphaMap3Preview.Name = "alphaMap3Preview";
            alphaMap3Preview.Size = new Size(331, 328);
            alphaMap3Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            alphaMap3Preview.TabIndex = 1;
            alphaMap3Preview.TabStop = false;
            alphaMap3Preview.Click += alphaMap3Preview_Click;
            // 
            // flowLayout
            // 
            flowLayout.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayout.AutoScroll = true;
            flowLayout.Controls.Add(heightMapGroup);
            flowLayout.Controls.Add(colorMapGroup);
            flowLayout.Controls.Add(normalMapGroup);
            flowLayout.Controls.Add(cellMapGroup);
            flowLayout.Controls.Add(alphaMap1Group);
            flowLayout.Controls.Add(alphaMap2Group);
            flowLayout.Controls.Add(alphaMap3Group);
            flowLayout.Controls.Add(tileMapGroup);
            flowLayout.Controls.Add(rotationMapGroup);
            flowLayout.Controls.Add(flipMapGroup);
            flowLayout.Controls.Add(scaleMapGroup);
            flowLayout.Controls.Add(uvModeMapGroup);
            flowLayout.Controls.Add(flatnessMapGroup);
            flowLayout.Enabled = false;
            flowLayout.Location = new Point(14, 60);
            flowLayout.Margin = new Padding(4, 3, 4, 3);
            flowLayout.Name = "flowLayout";
            flowLayout.Size = new Size(1432, 785);
            flowLayout.TabIndex = 11;
            // 
            // tileMapGroup
            // 
            tileMapGroup.Controls.Add(tileMap3Preview);
            tileMapGroup.Controls.Add(tileMap2Preview);
            tileMapGroup.Controls.Add(tileMap1Preview);
            tileMapGroup.Controls.Add(tileMapToolbar);
            tileMapGroup.Controls.Add(tileMap0Preview);
            tileMapGroup.Location = new Point(1063, 394);
            tileMapGroup.Margin = new Padding(4, 3, 4, 3);
            tileMapGroup.Name = "tileMapGroup";
            tileMapGroup.Padding = new Padding(4, 3, 4, 3);
            tileMapGroup.Size = new Size(345, 385);
            tileMapGroup.TabIndex = 11;
            tileMapGroup.TabStop = false;
            tileMapGroup.Text = "Tile Map";
            // 
            // tileMap3Preview
            // 
            tileMap3Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileMap3Preview.BackColor = Color.Black;
            tileMap3Preview.Location = new Point(173, 215);
            tileMap3Preview.Margin = new Padding(4, 3, 4, 3);
            tileMap3Preview.Name = "tileMap3Preview";
            tileMap3Preview.Size = new Size(166, 164);
            tileMap3Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            tileMap3Preview.TabIndex = 5;
            tileMap3Preview.TabStop = false;
            tileMap3Preview.Click += tileMap3Preview_Click;
            // 
            // tileMap2Preview
            // 
            tileMap2Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileMap2Preview.BackColor = Color.Black;
            tileMap2Preview.Location = new Point(7, 215);
            tileMap2Preview.Margin = new Padding(4, 3, 4, 3);
            tileMap2Preview.Name = "tileMap2Preview";
            tileMap2Preview.Size = new Size(166, 164);
            tileMap2Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            tileMap2Preview.TabIndex = 4;
            tileMap2Preview.TabStop = false;
            tileMap2Preview.Click += tileMap2Preview_Click;
            // 
            // tileMap1Preview
            // 
            tileMap1Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileMap1Preview.BackColor = Color.Black;
            tileMap1Preview.Location = new Point(173, 51);
            tileMap1Preview.Margin = new Padding(4, 3, 4, 3);
            tileMap1Preview.Name = "tileMap1Preview";
            tileMap1Preview.Size = new Size(166, 164);
            tileMap1Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            tileMap1Preview.TabIndex = 3;
            tileMap1Preview.TabStop = false;
            tileMap1Preview.Click += tileMap1Preview_Click;
            // 
            // tileMapToolbar
            // 
            tileMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            tileMapToolbar.Items.AddRange(new ToolStripItem[] { tileMap0Import, tileMap0Export, tileMapSeparator1, tileMap1Import, tileMap1Export, tileMapSeparator2, tileMap2Import, tileMap2Export, tileMapSeparator3, tileMap3Import, tileMap3Export });
            tileMapToolbar.Location = new Point(4, 19);
            tileMapToolbar.Name = "tileMapToolbar";
            tileMapToolbar.Size = new Size(337, 25);
            tileMapToolbar.TabIndex = 2;
            tileMapToolbar.Text = "toolStrip2";
            // 
            // tileMap0Import
            // 
            tileMap0Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap0Import.Image = Properties.Resources.document_import_0;
            tileMap0Import.ImageTransparentColor = Color.Magenta;
            tileMap0Import.Name = "tileMap0Import";
            tileMap0Import.Size = new Size(23, 22);
            tileMap0Import.Text = "Import Layer 0";
            tileMap0Import.Click += tileMap0Import_Click;
            // 
            // tileMap0Export
            // 
            tileMap0Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap0Export.Image = Properties.Resources.document_export_0;
            tileMap0Export.ImageTransparentColor = Color.Magenta;
            tileMap0Export.Name = "tileMap0Export";
            tileMap0Export.Size = new Size(23, 22);
            tileMap0Export.Text = "Export Layer 0";
            tileMap0Export.Click += tileMap0Export_Click;
            // 
            // tileMapSeparator1
            // 
            tileMapSeparator1.Name = "tileMapSeparator1";
            tileMapSeparator1.Size = new Size(6, 25);
            // 
            // tileMap1Import
            // 
            tileMap1Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap1Import.Image = Properties.Resources.document_import_1;
            tileMap1Import.ImageTransparentColor = Color.Magenta;
            tileMap1Import.Name = "tileMap1Import";
            tileMap1Import.Size = new Size(23, 22);
            tileMap1Import.Text = "Import Layer 1";
            tileMap1Import.Click += tileMap1Import_Click;
            // 
            // tileMap1Export
            // 
            tileMap1Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap1Export.Image = Properties.Resources.document_export_1;
            tileMap1Export.ImageTransparentColor = Color.Magenta;
            tileMap1Export.Name = "tileMap1Export";
            tileMap1Export.Size = new Size(23, 22);
            tileMap1Export.Text = "Export Layer 1";
            tileMap1Export.Click += tileMap1Export_Click;
            // 
            // tileMapSeparator2
            // 
            tileMapSeparator2.Name = "tileMapSeparator2";
            tileMapSeparator2.Size = new Size(6, 25);
            // 
            // tileMap2Import
            // 
            tileMap2Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap2Import.Image = Properties.Resources.document_import_2;
            tileMap2Import.ImageTransparentColor = Color.Magenta;
            tileMap2Import.Name = "tileMap2Import";
            tileMap2Import.Size = new Size(23, 22);
            tileMap2Import.Text = "Import Layer 2";
            tileMap2Import.Click += tileMap2Import_Click;
            // 
            // tileMap2Export
            // 
            tileMap2Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap2Export.Image = Properties.Resources.document_export_2;
            tileMap2Export.ImageTransparentColor = Color.Magenta;
            tileMap2Export.Name = "tileMap2Export";
            tileMap2Export.Size = new Size(23, 22);
            tileMap2Export.Text = "Export Layer 2";
            tileMap2Export.Click += tileMap2Export_Click;
            // 
            // tileMapSeparator3
            // 
            tileMapSeparator3.Name = "tileMapSeparator3";
            tileMapSeparator3.Size = new Size(6, 25);
            // 
            // tileMap3Import
            // 
            tileMap3Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap3Import.Image = Properties.Resources.document_import_3;
            tileMap3Import.ImageTransparentColor = Color.Magenta;
            tileMap3Import.Name = "tileMap3Import";
            tileMap3Import.Size = new Size(23, 22);
            tileMap3Import.Text = "Import Layer 3";
            tileMap3Import.Click += tileMap3Import_Click;
            // 
            // tileMap3Export
            // 
            tileMap3Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tileMap3Export.Image = Properties.Resources.document_export_3;
            tileMap3Export.ImageTransparentColor = Color.Magenta;
            tileMap3Export.Name = "tileMap3Export";
            tileMap3Export.Size = new Size(23, 22);
            tileMap3Export.Text = "Export Layer 3";
            tileMap3Export.Click += tileMap3Export_Click;
            // 
            // tileMap0Preview
            // 
            tileMap0Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileMap0Preview.BackColor = Color.Black;
            tileMap0Preview.Location = new Point(7, 51);
            tileMap0Preview.Margin = new Padding(4, 3, 4, 3);
            tileMap0Preview.Name = "tileMap0Preview";
            tileMap0Preview.Size = new Size(166, 164);
            tileMap0Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            tileMap0Preview.TabIndex = 1;
            tileMap0Preview.TabStop = false;
            tileMap0Preview.Click += tileMap0Preview_Click;
            // 
            // rotationMapGroup
            // 
            rotationMapGroup.Controls.Add(rotationMap3Preview);
            rotationMapGroup.Controls.Add(rotationMap2Preview);
            rotationMapGroup.Controls.Add(rotationMap1Preview);
            rotationMapGroup.Controls.Add(rotationMapToolbar);
            rotationMapGroup.Controls.Add(rotationMap0Preview);
            rotationMapGroup.Location = new Point(4, 785);
            rotationMapGroup.Margin = new Padding(4, 3, 4, 3);
            rotationMapGroup.Name = "rotationMapGroup";
            rotationMapGroup.Padding = new Padding(4, 3, 4, 3);
            rotationMapGroup.Size = new Size(345, 385);
            rotationMapGroup.TabIndex = 13;
            rotationMapGroup.TabStop = false;
            rotationMapGroup.Text = "Rotation Map";
            // 
            // rotationMap3Preview
            // 
            rotationMap3Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rotationMap3Preview.BackColor = Color.Black;
            rotationMap3Preview.Location = new Point(173, 215);
            rotationMap3Preview.Margin = new Padding(4, 3, 4, 3);
            rotationMap3Preview.Name = "rotationMap3Preview";
            rotationMap3Preview.Size = new Size(166, 164);
            rotationMap3Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            rotationMap3Preview.TabIndex = 5;
            rotationMap3Preview.TabStop = false;
            rotationMap3Preview.Click += rotationMap3Preview_Click;
            // 
            // rotationMap2Preview
            // 
            rotationMap2Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rotationMap2Preview.BackColor = Color.Black;
            rotationMap2Preview.Location = new Point(7, 215);
            rotationMap2Preview.Margin = new Padding(4, 3, 4, 3);
            rotationMap2Preview.Name = "rotationMap2Preview";
            rotationMap2Preview.Size = new Size(166, 164);
            rotationMap2Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            rotationMap2Preview.TabIndex = 4;
            rotationMap2Preview.TabStop = false;
            rotationMap2Preview.Click += rotationMap2Preview_Click;
            // 
            // rotationMap1Preview
            // 
            rotationMap1Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rotationMap1Preview.BackColor = Color.Black;
            rotationMap1Preview.Location = new Point(173, 51);
            rotationMap1Preview.Margin = new Padding(4, 3, 4, 3);
            rotationMap1Preview.Name = "rotationMap1Preview";
            rotationMap1Preview.Size = new Size(166, 164);
            rotationMap1Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            rotationMap1Preview.TabIndex = 3;
            rotationMap1Preview.TabStop = false;
            rotationMap1Preview.Click += rotationMap1Preview_Click;
            // 
            // rotationMapToolbar
            // 
            rotationMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            rotationMapToolbar.Items.AddRange(new ToolStripItem[] { rotationMap0Import, rotationMap0Export, rotationMapSeparator1, rotationMap1Import, rotationMap1Export, rotationMapSeparator2, rotationMap2Import, rotationMap2Export, rotationMapSeparator3, rotationMap3Import, rotationMap3Export });
            rotationMapToolbar.Location = new Point(4, 19);
            rotationMapToolbar.Name = "rotationMapToolbar";
            rotationMapToolbar.Size = new Size(337, 25);
            rotationMapToolbar.TabIndex = 2;
            rotationMapToolbar.Text = "toolStrip2";
            // 
            // rotationMap0Import
            // 
            rotationMap0Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap0Import.Image = Properties.Resources.document_import_0;
            rotationMap0Import.ImageTransparentColor = Color.Magenta;
            rotationMap0Import.Name = "rotationMap0Import";
            rotationMap0Import.Size = new Size(23, 22);
            rotationMap0Import.Text = "Import Layer 0";
            rotationMap0Import.Click += rotationMap0Import_Click;
            // 
            // rotationMap0Export
            // 
            rotationMap0Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap0Export.Image = Properties.Resources.document_export_0;
            rotationMap0Export.ImageTransparentColor = Color.Magenta;
            rotationMap0Export.Name = "rotationMap0Export";
            rotationMap0Export.Size = new Size(23, 22);
            rotationMap0Export.Text = "Export Layer 0";
            rotationMap0Export.Click += rotationMap0Export_Click;
            // 
            // rotationMapSeparator1
            // 
            rotationMapSeparator1.Name = "rotationMapSeparator1";
            rotationMapSeparator1.Size = new Size(6, 25);
            // 
            // rotationMap1Import
            // 
            rotationMap1Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap1Import.Image = Properties.Resources.document_import_1;
            rotationMap1Import.ImageTransparentColor = Color.Magenta;
            rotationMap1Import.Name = "rotationMap1Import";
            rotationMap1Import.Size = new Size(23, 22);
            rotationMap1Import.Text = "Import Layer 1";
            rotationMap1Import.Click += rotationMap1Import_Click;
            // 
            // rotationMap1Export
            // 
            rotationMap1Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap1Export.Image = Properties.Resources.document_export_1;
            rotationMap1Export.ImageTransparentColor = Color.Magenta;
            rotationMap1Export.Name = "rotationMap1Export";
            rotationMap1Export.Size = new Size(23, 22);
            rotationMap1Export.Text = "Export Layer 1";
            rotationMap1Export.Click += rotationMap1Export_Click;
            // 
            // rotationMapSeparator2
            // 
            rotationMapSeparator2.Name = "rotationMapSeparator2";
            rotationMapSeparator2.Size = new Size(6, 25);
            // 
            // rotationMap2Import
            // 
            rotationMap2Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap2Import.Image = Properties.Resources.document_import_2;
            rotationMap2Import.ImageTransparentColor = Color.Magenta;
            rotationMap2Import.Name = "rotationMap2Import";
            rotationMap2Import.Size = new Size(23, 22);
            rotationMap2Import.Text = "Import Layer 2";
            rotationMap2Import.Click += rotationMap2Import_Click;
            // 
            // rotationMap2Export
            // 
            rotationMap2Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap2Export.Image = Properties.Resources.document_export_2;
            rotationMap2Export.ImageTransparentColor = Color.Magenta;
            rotationMap2Export.Name = "rotationMap2Export";
            rotationMap2Export.Size = new Size(23, 22);
            rotationMap2Export.Text = "Export Layer 2";
            rotationMap2Export.Click += rotationMap2Export_Click;
            // 
            // rotationMapSeparator3
            // 
            rotationMapSeparator3.Name = "rotationMapSeparator3";
            rotationMapSeparator3.Size = new Size(6, 25);
            // 
            // rotationMap3Import
            // 
            rotationMap3Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap3Import.Image = Properties.Resources.document_import_3;
            rotationMap3Import.ImageTransparentColor = Color.Magenta;
            rotationMap3Import.Name = "rotationMap3Import";
            rotationMap3Import.Size = new Size(23, 22);
            rotationMap3Import.Text = "Import Layer 3";
            rotationMap3Import.Click += rotationMap3Import_Click;
            // 
            // rotationMap3Export
            // 
            rotationMap3Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            rotationMap3Export.Image = Properties.Resources.document_export_3;
            rotationMap3Export.ImageTransparentColor = Color.Magenta;
            rotationMap3Export.Name = "rotationMap3Export";
            rotationMap3Export.Size = new Size(23, 22);
            rotationMap3Export.Text = "Export Layer 3";
            rotationMap3Export.Click += rotationMap3Export_Click;
            // 
            // rotationMap0Preview
            // 
            rotationMap0Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rotationMap0Preview.BackColor = Color.Black;
            rotationMap0Preview.Location = new Point(7, 51);
            rotationMap0Preview.Margin = new Padding(4, 3, 4, 3);
            rotationMap0Preview.Name = "rotationMap0Preview";
            rotationMap0Preview.Size = new Size(166, 164);
            rotationMap0Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            rotationMap0Preview.TabIndex = 1;
            rotationMap0Preview.TabStop = false;
            rotationMap0Preview.Click += rotationMap0Preview_Click;
            // 
            // flipMapGroup
            // 
            flipMapGroup.Controls.Add(flipMap3Preview);
            flipMapGroup.Controls.Add(flipMap2Preview);
            flipMapGroup.Controls.Add(flipMap1Preview);
            flipMapGroup.Controls.Add(flipMapToolbar);
            flipMapGroup.Controls.Add(flipMap0Preview);
            flipMapGroup.Location = new Point(357, 785);
            flipMapGroup.Margin = new Padding(4, 3, 4, 3);
            flipMapGroup.Name = "flipMapGroup";
            flipMapGroup.Padding = new Padding(4, 3, 4, 3);
            flipMapGroup.Size = new Size(345, 385);
            flipMapGroup.TabIndex = 14;
            flipMapGroup.TabStop = false;
            flipMapGroup.Text = "Flip Map";
            // 
            // flipMap3Preview
            // 
            flipMap3Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flipMap3Preview.BackColor = Color.Black;
            flipMap3Preview.Location = new Point(173, 215);
            flipMap3Preview.Margin = new Padding(4, 3, 4, 3);
            flipMap3Preview.Name = "flipMap3Preview";
            flipMap3Preview.Size = new Size(166, 164);
            flipMap3Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            flipMap3Preview.TabIndex = 5;
            flipMap3Preview.TabStop = false;
            flipMap3Preview.Click += flipMap3Preview_Click;
            // 
            // flipMap2Preview
            // 
            flipMap2Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flipMap2Preview.BackColor = Color.Black;
            flipMap2Preview.Location = new Point(7, 215);
            flipMap2Preview.Margin = new Padding(4, 3, 4, 3);
            flipMap2Preview.Name = "flipMap2Preview";
            flipMap2Preview.Size = new Size(166, 164);
            flipMap2Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            flipMap2Preview.TabIndex = 4;
            flipMap2Preview.TabStop = false;
            flipMap2Preview.Click += flipMap2Preview_Click;
            // 
            // flipMap1Preview
            // 
            flipMap1Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flipMap1Preview.BackColor = Color.Black;
            flipMap1Preview.Location = new Point(173, 51);
            flipMap1Preview.Margin = new Padding(4, 3, 4, 3);
            flipMap1Preview.Name = "flipMap1Preview";
            flipMap1Preview.Size = new Size(166, 164);
            flipMap1Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            flipMap1Preview.TabIndex = 3;
            flipMap1Preview.TabStop = false;
            flipMap1Preview.Click += flipMap1Preview_Click;
            // 
            // flipMapToolbar
            // 
            flipMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            flipMapToolbar.Items.AddRange(new ToolStripItem[] { flipMap0Import, flipMap0Export, flipMapSeparator1, flipMap1Import, flipMap1Export, flipMapSeparator2, flipMap2Import, flipMap2Export, flipMapSeparator3, flipMap3Import, flipMap3Export });
            flipMapToolbar.Location = new Point(4, 19);
            flipMapToolbar.Name = "flipMapToolbar";
            flipMapToolbar.Size = new Size(337, 25);
            flipMapToolbar.TabIndex = 2;
            flipMapToolbar.Text = "toolStripFlip";
            // 
            // flipMap0Import
            // 
            flipMap0Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap0Import.Image = Properties.Resources.document_import_0;
            flipMap0Import.ImageTransparentColor = Color.Magenta;
            flipMap0Import.Name = "flipMap0Import";
            flipMap0Import.Size = new Size(23, 22);
            flipMap0Import.Text = "Import Layer 0";
            flipMap0Import.Click += flipMap0Import_Click;
            // 
            // flipMap0Export
            // 
            flipMap0Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap0Export.Image = Properties.Resources.document_export_0;
            flipMap0Export.ImageTransparentColor = Color.Magenta;
            flipMap0Export.Name = "flipMap0Export";
            flipMap0Export.Size = new Size(23, 22);
            flipMap0Export.Text = "Export Layer 0";
            flipMap0Export.Click += flipMap0Export_Click;
            // 
            // flipMapSeparator1
            // 
            flipMapSeparator1.Name = "flipMapSeparator1";
            flipMapSeparator1.Size = new Size(6, 25);
            // 
            // flipMap1Import
            // 
            flipMap1Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap1Import.Image = Properties.Resources.document_import_1;
            flipMap1Import.ImageTransparentColor = Color.Magenta;
            flipMap1Import.Name = "flipMap1Import";
            flipMap1Import.Size = new Size(23, 22);
            flipMap1Import.Text = "Import Layer 1";
            flipMap1Import.Click += flipMap1Import_Click;
            // 
            // flipMap1Export
            // 
            flipMap1Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap1Export.Image = Properties.Resources.document_export_1;
            flipMap1Export.ImageTransparentColor = Color.Magenta;
            flipMap1Export.Name = "flipMap1Export";
            flipMap1Export.Size = new Size(23, 22);
            flipMap1Export.Text = "Export Layer 1";
            flipMap1Export.Click += flipMap1Export_Click;
            // 
            // flipMapSeparator2
            // 
            flipMapSeparator2.Name = "flipMapSeparator2";
            flipMapSeparator2.Size = new Size(6, 25);
            // 
            // flipMap2Import
            // 
            flipMap2Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap2Import.Image = Properties.Resources.document_import_2;
            flipMap2Import.ImageTransparentColor = Color.Magenta;
            flipMap2Import.Name = "flipMap2Import";
            flipMap2Import.Size = new Size(23, 22);
            flipMap2Import.Text = "Import Layer 2";
            flipMap2Import.Click += flipMap2Import_Click;
            // 
            // flipMap2Export
            // 
            flipMap2Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap2Export.Image = Properties.Resources.document_export_2;
            flipMap2Export.ImageTransparentColor = Color.Magenta;
            flipMap2Export.Name = "flipMap2Export";
            flipMap2Export.Size = new Size(23, 22);
            flipMap2Export.Text = "Export Layer 2";
            flipMap2Export.Click += flipMap2Export_Click;
            // 
            // flipMapSeparator3
            // 
            flipMapSeparator3.Name = "flipMapSeparator3";
            flipMapSeparator3.Size = new Size(6, 25);
            // 
            // flipMap3Import
            // 
            flipMap3Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap3Import.Image = Properties.Resources.document_import_3;
            flipMap3Import.ImageTransparentColor = Color.Magenta;
            flipMap3Import.Name = "flipMap3Import";
            flipMap3Import.Size = new Size(23, 22);
            flipMap3Import.Text = "Import Layer 3";
            flipMap3Import.Click += flipMap3Import_Click;
            // 
            // flipMap3Export
            // 
            flipMap3Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            flipMap3Export.Image = Properties.Resources.document_export_3;
            flipMap3Export.ImageTransparentColor = Color.Magenta;
            flipMap3Export.Name = "flipMap3Export";
            flipMap3Export.Size = new Size(23, 22);
            flipMap3Export.Text = "Export Layer 3";
            flipMap3Export.Click += flipMap3Export_Click;
            // 
            // flipMap0Preview
            // 
            flipMap0Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flipMap0Preview.BackColor = Color.Black;
            flipMap0Preview.Location = new Point(7, 51);
            flipMap0Preview.Margin = new Padding(4, 3, 4, 3);
            flipMap0Preview.Name = "flipMap0Preview";
            flipMap0Preview.Size = new Size(166, 164);
            flipMap0Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            flipMap0Preview.TabIndex = 1;
            flipMap0Preview.TabStop = false;
            flipMap0Preview.Click += flipMap0Preview_Click;
            // 
            // scaleMapGroup
            // 
            scaleMapGroup.Controls.Add(scaleMap3Preview);
            scaleMapGroup.Controls.Add(scaleMap2Preview);
            scaleMapGroup.Controls.Add(scaleMap1Preview);
            scaleMapGroup.Controls.Add(scaleMapToolbar);
            scaleMapGroup.Controls.Add(scaleMap0Preview);
            scaleMapGroup.Location = new Point(710, 785);
            scaleMapGroup.Margin = new Padding(4, 3, 4, 3);
            scaleMapGroup.Name = "scaleMapGroup";
            scaleMapGroup.Padding = new Padding(4, 3, 4, 3);
            scaleMapGroup.Size = new Size(345, 385);
            scaleMapGroup.TabIndex = 15;
            scaleMapGroup.TabStop = false;
            scaleMapGroup.Text = "Scale Map";
            // 
            // scaleMap3Preview
            // 
            scaleMap3Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scaleMap3Preview.BackColor = Color.Black;
            scaleMap3Preview.Location = new Point(173, 215);
            scaleMap3Preview.Margin = new Padding(4, 3, 4, 3);
            scaleMap3Preview.Name = "scaleMap3Preview";
            scaleMap3Preview.Size = new Size(166, 164);
            scaleMap3Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            scaleMap3Preview.TabIndex = 5;
            scaleMap3Preview.TabStop = false;
            scaleMap3Preview.Click += scaleMap3Preview_Click;
            // 
            // scaleMap2Preview
            // 
            scaleMap2Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scaleMap2Preview.BackColor = Color.Black;
            scaleMap2Preview.Location = new Point(7, 215);
            scaleMap2Preview.Margin = new Padding(4, 3, 4, 3);
            scaleMap2Preview.Name = "scaleMap2Preview";
            scaleMap2Preview.Size = new Size(166, 164);
            scaleMap2Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            scaleMap2Preview.TabIndex = 4;
            scaleMap2Preview.TabStop = false;
            scaleMap2Preview.Click += scaleMap2Preview_Click;
            // 
            // scaleMap1Preview
            // 
            scaleMap1Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scaleMap1Preview.BackColor = Color.Black;
            scaleMap1Preview.Location = new Point(173, 51);
            scaleMap1Preview.Margin = new Padding(4, 3, 4, 3);
            scaleMap1Preview.Name = "scaleMap1Preview";
            scaleMap1Preview.Size = new Size(166, 164);
            scaleMap1Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            scaleMap1Preview.TabIndex = 3;
            scaleMap1Preview.TabStop = false;
            scaleMap1Preview.Click += scaleMap1Preview_Click;
            // 
            // scaleMapToolbar
            // 
            scaleMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            scaleMapToolbar.Items.AddRange(new ToolStripItem[] { scaleMap0Import, scaleMap0Export, scaleMapSeparator1, scaleMap1Import, scaleMap1Export, scaleMapSeparator2, scaleMap2Import, scaleMap2Export, scaleMapSeparator3, scaleMap3Import, scaleMap3Export });
            scaleMapToolbar.Location = new Point(4, 19);
            scaleMapToolbar.Name = "scaleMapToolbar";
            scaleMapToolbar.Size = new Size(337, 25);
            scaleMapToolbar.TabIndex = 2;
            scaleMapToolbar.Text = "toolStripScale";
            // 
            // scaleMap0Import
            // 
            scaleMap0Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap0Import.Image = Properties.Resources.document_import_0;
            scaleMap0Import.ImageTransparentColor = Color.Magenta;
            scaleMap0Import.Name = "scaleMap0Import";
            scaleMap0Import.Size = new Size(23, 22);
            scaleMap0Import.Text = "Import Layer 0";
            scaleMap0Import.Click += scaleMap0Import_Click;
            // 
            // scaleMap0Export
            // 
            scaleMap0Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap0Export.Image = Properties.Resources.document_export_0;
            scaleMap0Export.ImageTransparentColor = Color.Magenta;
            scaleMap0Export.Name = "scaleMap0Export";
            scaleMap0Export.Size = new Size(23, 22);
            scaleMap0Export.Text = "Export Layer 0";
            scaleMap0Export.Click += scaleMap0Export_Click;
            // 
            // scaleMapSeparator1
            // 
            scaleMapSeparator1.Name = "scaleMapSeparator1";
            scaleMapSeparator1.Size = new Size(6, 25);
            // 
            // scaleMap1Import
            // 
            scaleMap1Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap1Import.Image = Properties.Resources.document_import_1;
            scaleMap1Import.ImageTransparentColor = Color.Magenta;
            scaleMap1Import.Name = "scaleMap1Import";
            scaleMap1Import.Size = new Size(23, 22);
            scaleMap1Import.Text = "Import Layer 1";
            scaleMap1Import.Click += scaleMap1Import_Click;
            // 
            // scaleMap1Export
            // 
            scaleMap1Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap1Export.Image = Properties.Resources.document_export_1;
            scaleMap1Export.ImageTransparentColor = Color.Magenta;
            scaleMap1Export.Name = "scaleMap1Export";
            scaleMap1Export.Size = new Size(23, 22);
            scaleMap1Export.Text = "Export Layer 1";
            scaleMap1Export.Click += scaleMap1Export_Click;
            // 
            // scaleMapSeparator2
            // 
            scaleMapSeparator2.Name = "scaleMapSeparator2";
            scaleMapSeparator2.Size = new Size(6, 25);
            // 
            // scaleMap2Import
            // 
            scaleMap2Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap2Import.Image = Properties.Resources.document_import_2;
            scaleMap2Import.ImageTransparentColor = Color.Magenta;
            scaleMap2Import.Name = "scaleMap2Import";
            scaleMap2Import.Size = new Size(23, 22);
            scaleMap2Import.Text = "Import Layer 2";
            scaleMap2Import.Click += scaleMap2Import_Click;
            // 
            // scaleMap2Export
            // 
            scaleMap2Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap2Export.Image = Properties.Resources.document_export_2;
            scaleMap2Export.ImageTransparentColor = Color.Magenta;
            scaleMap2Export.Name = "scaleMap2Export";
            scaleMap2Export.Size = new Size(23, 22);
            scaleMap2Export.Text = "Export Layer 2";
            scaleMap2Export.Click += scaleMap2Export_Click;
            // 
            // scaleMapSeparator3
            // 
            scaleMapSeparator3.Name = "scaleMapSeparator3";
            scaleMapSeparator3.Size = new Size(6, 25);
            // 
            // scaleMap3Import
            // 
            scaleMap3Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap3Import.Image = Properties.Resources.document_import_3;
            scaleMap3Import.ImageTransparentColor = Color.Magenta;
            scaleMap3Import.Name = "scaleMap3Import";
            scaleMap3Import.Size = new Size(23, 22);
            scaleMap3Import.Text = "Import Layer 3";
            scaleMap3Import.Click += scaleMap3Import_Click;
            // 
            // scaleMap3Export
            // 
            scaleMap3Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scaleMap3Export.Image = Properties.Resources.document_export_3;
            scaleMap3Export.ImageTransparentColor = Color.Magenta;
            scaleMap3Export.Name = "scaleMap3Export";
            scaleMap3Export.Size = new Size(23, 22);
            scaleMap3Export.Text = "Export Layer 3";
            scaleMap3Export.Click += scaleMap3Export_Click;
            // 
            // scaleMap0Preview
            // 
            scaleMap0Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scaleMap0Preview.BackColor = Color.Black;
            scaleMap0Preview.Location = new Point(7, 51);
            scaleMap0Preview.Margin = new Padding(4, 3, 4, 3);
            scaleMap0Preview.Name = "scaleMap0Preview";
            scaleMap0Preview.Size = new Size(166, 164);
            scaleMap0Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            scaleMap0Preview.TabIndex = 1;
            scaleMap0Preview.TabStop = false;
            scaleMap0Preview.Click += scaleMap0Preview_Click;
            // 
            // uvModeMapGroup
            // 
            uvModeMapGroup.Controls.Add(uvModeMap3Preview);
            uvModeMapGroup.Controls.Add(uvModeMap2Preview);
            uvModeMapGroup.Controls.Add(uvModeMap1Preview);
            uvModeMapGroup.Controls.Add(uvModeMapToolbar);
            uvModeMapGroup.Controls.Add(uvModeMap0Preview);
            uvModeMapGroup.Location = new Point(1063, 785);
            uvModeMapGroup.Margin = new Padding(4, 3, 4, 3);
            uvModeMapGroup.Name = "uvModeMapGroup";
            uvModeMapGroup.Padding = new Padding(4, 3, 4, 3);
            uvModeMapGroup.Size = new Size(345, 385);
            uvModeMapGroup.TabIndex = 16;
            uvModeMapGroup.TabStop = false;
            uvModeMapGroup.Text = "UV Mode Map";
            // 
            // uvModeMap3Preview
            // 
            uvModeMap3Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            uvModeMap3Preview.BackColor = Color.Black;
            uvModeMap3Preview.Location = new Point(173, 215);
            uvModeMap3Preview.Margin = new Padding(4, 3, 4, 3);
            uvModeMap3Preview.Name = "uvModeMap3Preview";
            uvModeMap3Preview.Size = new Size(166, 164);
            uvModeMap3Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            uvModeMap3Preview.TabIndex = 5;
            uvModeMap3Preview.TabStop = false;
            uvModeMap3Preview.Click += uvModeMap3Preview_Click;
            // 
            // uvModeMap2Preview
            // 
            uvModeMap2Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            uvModeMap2Preview.BackColor = Color.Black;
            uvModeMap2Preview.Location = new Point(7, 215);
            uvModeMap2Preview.Margin = new Padding(4, 3, 4, 3);
            uvModeMap2Preview.Name = "uvModeMap2Preview";
            uvModeMap2Preview.Size = new Size(166, 164);
            uvModeMap2Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            uvModeMap2Preview.TabIndex = 4;
            uvModeMap2Preview.TabStop = false;
            uvModeMap2Preview.Click += uvModeMap2Preview_Click;
            // 
            // uvModeMap1Preview
            // 
            uvModeMap1Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            uvModeMap1Preview.BackColor = Color.Black;
            uvModeMap1Preview.Location = new Point(173, 51);
            uvModeMap1Preview.Margin = new Padding(4, 3, 4, 3);
            uvModeMap1Preview.Name = "uvModeMap1Preview";
            uvModeMap1Preview.Size = new Size(166, 164);
            uvModeMap1Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            uvModeMap1Preview.TabIndex = 3;
            uvModeMap1Preview.TabStop = false;
            uvModeMap1Preview.Click += uvModeMap1Preview_Click;
            // 
            // uvModeMapToolbar
            // 
            uvModeMapToolbar.GripStyle = ToolStripGripStyle.Hidden;
            uvModeMapToolbar.Items.AddRange(new ToolStripItem[] { uvModeMap0Import, uvModeMap0Export, uvModeMapSeparator1, uvModeMap1Import, uvModeMap1Export, uvModeMapSeparator2, uvModeMap2Import, uvModeMap2Export, uvModeMapSeparator3, uvModeMap3Import, uvModeMap3Export });
            uvModeMapToolbar.Location = new Point(4, 19);
            uvModeMapToolbar.Name = "uvModeMapToolbar";
            uvModeMapToolbar.Size = new Size(337, 25);
            uvModeMapToolbar.TabIndex = 2;
            uvModeMapToolbar.Text = "toolStripUVMode";
            // 
            // uvModeMap0Import
            // 
            uvModeMap0Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap0Import.Image = Properties.Resources.document_import_0;
            uvModeMap0Import.ImageTransparentColor = Color.Magenta;
            uvModeMap0Import.Name = "uvModeMap0Import";
            uvModeMap0Import.Size = new Size(23, 22);
            uvModeMap0Import.Text = "Import Layer 0";
            uvModeMap0Import.Click += uvModeMap0Import_Click;
            // 
            // uvModeMap0Export
            // 
            uvModeMap0Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap0Export.Image = Properties.Resources.document_export_0;
            uvModeMap0Export.ImageTransparentColor = Color.Magenta;
            uvModeMap0Export.Name = "uvModeMap0Export";
            uvModeMap0Export.Size = new Size(23, 22);
            uvModeMap0Export.Text = "Export Layer 0";
            uvModeMap0Export.Click += uvModeMap0Export_Click;
            // 
            // uvModeMapSeparator1
            // 
            uvModeMapSeparator1.Name = "uvModeMapSeparator1";
            uvModeMapSeparator1.Size = new Size(6, 25);
            // 
            // uvModeMap1Import
            // 
            uvModeMap1Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap1Import.Image = Properties.Resources.document_import_1;
            uvModeMap1Import.ImageTransparentColor = Color.Magenta;
            uvModeMap1Import.Name = "uvModeMap1Import";
            uvModeMap1Import.Size = new Size(23, 22);
            uvModeMap1Import.Text = "Import Layer 1";
            uvModeMap1Import.Click += uvModeMap1Import_Click;
            // 
            // uvModeMap1Export
            // 
            uvModeMap1Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap1Export.Image = Properties.Resources.document_export_1;
            uvModeMap1Export.ImageTransparentColor = Color.Magenta;
            uvModeMap1Export.Name = "uvModeMap1Export";
            uvModeMap1Export.Size = new Size(23, 22);
            uvModeMap1Export.Text = "Export Layer 1";
            uvModeMap1Export.Click += uvModeMap1Export_Click;
            // 
            // uvModeMapSeparator2
            // 
            uvModeMapSeparator2.Name = "uvModeMapSeparator2";
            uvModeMapSeparator2.Size = new Size(6, 25);
            // 
            // uvModeMap2Import
            // 
            uvModeMap2Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap2Import.Image = Properties.Resources.document_import_2;
            uvModeMap2Import.ImageTransparentColor = Color.Magenta;
            uvModeMap2Import.Name = "uvModeMap2Import";
            uvModeMap2Import.Size = new Size(23, 22);
            uvModeMap2Import.Text = "Import Layer 2";
            uvModeMap2Import.Click += uvModeMap2Import_Click;
            // 
            // uvModeMap2Export
            // 
            uvModeMap2Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap2Export.Image = Properties.Resources.document_export_2;
            uvModeMap2Export.ImageTransparentColor = Color.Magenta;
            uvModeMap2Export.Name = "uvModeMap2Export";
            uvModeMap2Export.Size = new Size(23, 22);
            uvModeMap2Export.Text = "Export Layer 2";
            uvModeMap2Export.Click += uvModeMap2Export_Click;
            // 
            // uvModeMapSeparator3
            // 
            uvModeMapSeparator3.Name = "uvModeMapSeparator3";
            uvModeMapSeparator3.Size = new Size(6, 25);
            // 
            // uvModeMap3Import
            // 
            uvModeMap3Import.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap3Import.Image = Properties.Resources.document_import_3;
            uvModeMap3Import.ImageTransparentColor = Color.Magenta;
            uvModeMap3Import.Name = "uvModeMap3Import";
            uvModeMap3Import.Size = new Size(23, 22);
            uvModeMap3Import.Text = "Import Layer 3";
            uvModeMap3Import.Click += uvModeMap3Import_Click;
            // 
            // uvModeMap3Export
            // 
            uvModeMap3Export.DisplayStyle = ToolStripItemDisplayStyle.Image;
            uvModeMap3Export.Image = Properties.Resources.document_export_3;
            uvModeMap3Export.ImageTransparentColor = Color.Magenta;
            uvModeMap3Export.Name = "uvModeMap3Export";
            uvModeMap3Export.Size = new Size(23, 22);
            uvModeMap3Export.Text = "Export Layer 3";
            uvModeMap3Export.Click += uvModeMap3Export_Click;
            // 
            // uvModeMap0Preview
            // 
            uvModeMap0Preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            uvModeMap0Preview.BackColor = Color.Black;
            uvModeMap0Preview.Location = new Point(7, 51);
            uvModeMap0Preview.Margin = new Padding(4, 3, 4, 3);
            uvModeMap0Preview.Name = "uvModeMap0Preview";
            uvModeMap0Preview.Size = new Size(166, 164);
            uvModeMap0Preview.SizeMode = PictureBoxSizeMode.StretchImage;
            uvModeMap0Preview.TabIndex = 1;
            uvModeMap0Preview.TabStop = false;
            uvModeMap0Preview.Click += uvModeMap0Preview_Click;
            // 
            // flatnessMapGroup
            // 
            flatnessMapGroup.Controls.Add(tileFlatZoneIDs);
            flatnessMapGroup.Controls.Add(tileFlatZones);
            flatnessMapGroup.Controls.Add(tileFlatnessPreview);
            flatnessMapGroup.Controls.Add(tsFlatness);
            flatnessMapGroup.Controls.Add(tileAverageHeightPreview);
            flatnessMapGroup.Location = new Point(4, 1176);
            flatnessMapGroup.Margin = new Padding(4, 3, 4, 3);
            flatnessMapGroup.Name = "flatnessMapGroup";
            flatnessMapGroup.Padding = new Padding(4, 3, 4, 3);
            flatnessMapGroup.Size = new Size(345, 385);
            flatnessMapGroup.TabIndex = 12;
            flatnessMapGroup.TabStop = false;
            flatnessMapGroup.Text = "Flatness Map";
            // 
            // tileFlatZoneIDs
            // 
            tileFlatZoneIDs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileFlatZoneIDs.BackColor = Color.Black;
            tileFlatZoneIDs.Location = new Point(173, 215);
            tileFlatZoneIDs.Margin = new Padding(4, 3, 4, 3);
            tileFlatZoneIDs.Name = "tileFlatZoneIDs";
            tileFlatZoneIDs.Size = new Size(166, 164);
            tileFlatZoneIDs.SizeMode = PictureBoxSizeMode.StretchImage;
            tileFlatZoneIDs.TabIndex = 5;
            tileFlatZoneIDs.TabStop = false;
            tileFlatZoneIDs.Click += tileFlatZoneIDs_Click;
            // 
            // tileFlatZones
            // 
            tileFlatZones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileFlatZones.BackColor = Color.Black;
            tileFlatZones.Location = new Point(7, 215);
            tileFlatZones.Margin = new Padding(4, 3, 4, 3);
            tileFlatZones.Name = "tileFlatZones";
            tileFlatZones.Size = new Size(166, 164);
            tileFlatZones.SizeMode = PictureBoxSizeMode.StretchImage;
            tileFlatZones.TabIndex = 4;
            tileFlatZones.TabStop = false;
            tileFlatZones.Click += tileFlatZones_Click;
            // 
            // tileFlatnessPreview
            // 
            tileFlatnessPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileFlatnessPreview.BackColor = Color.Black;
            tileFlatnessPreview.Location = new Point(173, 51);
            tileFlatnessPreview.Margin = new Padding(4, 3, 4, 3);
            tileFlatnessPreview.Name = "tileFlatnessPreview";
            tileFlatnessPreview.Size = new Size(166, 164);
            tileFlatnessPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            tileFlatnessPreview.TabIndex = 3;
            tileFlatnessPreview.TabStop = false;
            tileFlatnessPreview.Click += tileFlatnessPreview_Click;
            // 
            // tsFlatness
            // 
            tsFlatness.GripStyle = ToolStripGripStyle.Hidden;
            tsFlatness.Items.AddRange(new ToolStripItem[] { toolStripButton2, toolStripSeparator1, toolStripButton4, toolStripSeparator2, toolStripButton6, toolStripSeparator3, toolStripButton8, toolStripSeparator4, toolStripButton1 });
            tsFlatness.Location = new Point(4, 19);
            tsFlatness.Name = "tsFlatness";
            tsFlatness.Size = new Size(337, 25);
            tsFlatness.TabIndex = 2;
            tsFlatness.Text = "toolStrip2";
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton2.Image = Properties.Resources.document_export_0;
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(23, 22);
            toolStripButton2.Text = "Export Cluster Average Height Map";
            toolStripButton2.Click += toolStripButton2_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // toolStripButton4
            // 
            toolStripButton4.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton4.Image = Properties.Resources.document_export_1;
            toolStripButton4.ImageTransparentColor = Color.Magenta;
            toolStripButton4.Name = "toolStripButton4";
            toolStripButton4.Size = new Size(23, 22);
            toolStripButton4.Text = "Export Cluster Flatness Map";
            toolStripButton4.Click += toolStripButton4_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // toolStripButton6
            // 
            toolStripButton6.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton6.Image = Properties.Resources.document_export_2;
            toolStripButton6.ImageTransparentColor = Color.Magenta;
            toolStripButton6.Name = "toolStripButton6";
            toolStripButton6.Size = new Size(23, 22);
            toolStripButton6.Text = "Export Cluster Flat Zones Map";
            toolStripButton6.Click += toolStripButton6_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 25);
            // 
            // toolStripButton8
            // 
            toolStripButton8.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton8.Image = Properties.Resources.document_export_3;
            toolStripButton8.ImageTransparentColor = Color.Magenta;
            toolStripButton8.Name = "toolStripButton8";
            toolStripButton8.Size = new Size(23, 22);
            toolStripButton8.Text = "Export Layer 3";
            toolStripButton8.ToolTipText = "Export Cluster Flat Zones ID Map";
            toolStripButton8.Click += toolStripButton8_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 25);
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = Properties.Resources.map;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(23, 22);
            toolStripButton1.Text = "toolStripButton1";
            toolStripButton1.ToolTipText = "Apply  Height Corrections";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // tileAverageHeightPreview
            // 
            tileAverageHeightPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileAverageHeightPreview.BackColor = Color.Black;
            tileAverageHeightPreview.Location = new Point(7, 51);
            tileAverageHeightPreview.Margin = new Padding(4, 3, 4, 3);
            tileAverageHeightPreview.Name = "tileAverageHeightPreview";
            tileAverageHeightPreview.Size = new Size(166, 164);
            tileAverageHeightPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            tileAverageHeightPreview.TabIndex = 1;
            tileAverageHeightPreview.TabStop = false;
            tileAverageHeightPreview.Click += tileAverageHeightPreview_Click;
            // 
            // Editor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1460, 858);
            Controls.Add(flowLayout);
            Controls.Add(tools);
            Controls.Add(menu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menu;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Editor";
            Text = "Editor";
            menu.ResumeLayout(false);
            menu.PerformLayout();
            tools.ResumeLayout(false);
            tools.PerformLayout();
            heightMapGroup.ResumeLayout(false);
            heightMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)heightMapOverlay).EndInit();
            heightMapToolbar.ResumeLayout(false);
            heightMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)heightMapPreview).EndInit();
            colorMapGroup.ResumeLayout(false);
            colorMapGroup.PerformLayout();
            colorMapToolbar.ResumeLayout(false);
            colorMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)colorMapPreview).EndInit();
            normalMapGroup.ResumeLayout(false);
            normalMapGroup.PerformLayout();
            normalMapToolbar.ResumeLayout(false);
            normalMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)normalMapPreview).EndInit();
            cellMapGroup.ResumeLayout(false);
            cellMapGroup.PerformLayout();
            cellMapToolbar.ResumeLayout(false);
            cellMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cellMapPreview).EndInit();
            alphaMap1Group.ResumeLayout(false);
            alphaMap1Group.PerformLayout();
            alphaMap1Toolbar.ResumeLayout(false);
            alphaMap1Toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)alphaMap1Preview).EndInit();
            alphaMap2Group.ResumeLayout(false);
            alphaMap2Group.PerformLayout();
            alphaMap2Toolbar.ResumeLayout(false);
            alphaMap2Toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)alphaMap2Preview).EndInit();
            alphaMap3Group.ResumeLayout(false);
            alphaMap3Group.PerformLayout();
            alphaMap3Toolbar.ResumeLayout(false);
            alphaMap3Toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)alphaMap3Preview).EndInit();
            flowLayout.ResumeLayout(false);
            tileMapGroup.ResumeLayout(false);
            tileMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tileMap3Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileMap2Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileMap1Preview).EndInit();
            tileMapToolbar.ResumeLayout(false);
            tileMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tileMap0Preview).EndInit();
            rotationMapGroup.ResumeLayout(false);
            rotationMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)rotationMap3Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)rotationMap2Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)rotationMap1Preview).EndInit();
            rotationMapToolbar.ResumeLayout(false);
            rotationMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)rotationMap0Preview).EndInit();
            flipMapGroup.ResumeLayout(false);
            flipMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)flipMap3Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)flipMap2Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)flipMap1Preview).EndInit();
            flipMapToolbar.ResumeLayout(false);
            flipMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)flipMap0Preview).EndInit();
            scaleMapGroup.ResumeLayout(false);
            scaleMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)scaleMap3Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)scaleMap2Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)scaleMap1Preview).EndInit();
            scaleMapToolbar.ResumeLayout(false);
            scaleMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)scaleMap0Preview).EndInit();
            uvModeMapGroup.ResumeLayout(false);
            uvModeMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)uvModeMap3Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)uvModeMap2Preview).EndInit();
            ((System.ComponentModel.ISupportInitialize)uvModeMap1Preview).EndInit();
            uvModeMapToolbar.ResumeLayout(false);
            uvModeMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)uvModeMap0Preview).EndInit();
            flatnessMapGroup.ResumeLayout(false);
            flatnessMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tileFlatZoneIDs).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileFlatZones).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileFlatnessPreview).EndInit();
            tsFlatness.ResumeLayout(false);
            tsFlatness.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tileAverageHeightPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
		private System.Windows.Forms.ToolStripMenuItem menuFile;
		private System.Windows.Forms.ToolStripMenuItem menuFileNew;
		private System.Windows.Forms.ToolStripMenuItem menuFileOpen;
		private System.Windows.Forms.ToolStripMenuItem menuFileSave;
		private System.Windows.Forms.ToolStripMenuItem menuFileSaveAs;
		private System.Windows.Forms.ToolStripMenuItem menuFileExportAsVersion;
		private System.Windows.Forms.ToolStripSeparator menuFileSeperator1;
		private System.Windows.Forms.ToolStripMenuItem menuFileExit;
		private System.Windows.Forms.PictureBox heightMapPreview;
		private System.Windows.Forms.ToolStrip tools;
		private System.Windows.Forms.GroupBox heightMapGroup;
		private System.Windows.Forms.ToolStrip heightMapToolbar;
		private System.Windows.Forms.ToolStripButton heightMapImport;
		private System.Windows.Forms.ToolStripButton heightMapExport;
		private System.Windows.Forms.GroupBox colorMapGroup;
		private System.Windows.Forms.ToolStrip colorMapToolbar;
		private System.Windows.Forms.ToolStripButton colorMapImport;
		private System.Windows.Forms.ToolStripButton colorMapExport;
		private System.Windows.Forms.PictureBox colorMapPreview;
		private System.Windows.Forms.GroupBox normalMapGroup;
		private System.Windows.Forms.ToolStrip normalMapToolbar;
		private System.Windows.Forms.ToolStripButton normalMapImport;
		private System.Windows.Forms.ToolStripButton normalMapExport;
		private System.Windows.Forms.PictureBox normalMapPreview;
		private System.Windows.Forms.GroupBox cellMapGroup;
		private System.Windows.Forms.ToolStrip cellMapToolbar;
		private System.Windows.Forms.PictureBox cellMapPreview;
		private System.Windows.Forms.GroupBox alphaMap1Group;
		private System.Windows.Forms.ToolStrip alphaMap1Toolbar;
		private System.Windows.Forms.ToolStripButton alphaMap1Import;
		private System.Windows.Forms.ToolStripButton alphaMap1Export;
		private System.Windows.Forms.PictureBox alphaMap1Preview;
		private System.Windows.Forms.GroupBox alphaMap2Group;
		private System.Windows.Forms.ToolStrip alphaMap2Toolbar;
		private System.Windows.Forms.ToolStripButton alphaMap2Import;
		private System.Windows.Forms.ToolStripButton alphaMap2Export;
		private System.Windows.Forms.PictureBox alphaMap2Preview;
		private System.Windows.Forms.GroupBox alphaMap3Group;
		private System.Windows.Forms.ToolStrip alphaMap3Toolbar;
		private System.Windows.Forms.ToolStripButton alphaMap3Import;
		private System.Windows.Forms.ToolStripButton alphaMap3Export;
		private System.Windows.Forms.PictureBox alphaMap3Preview;
		private System.Windows.Forms.ToolStripButton toolsNew;
		private System.Windows.Forms.ToolStripButton toolsOpen;
		private System.Windows.Forms.ToolStripButton toolsSave;
		private System.Windows.Forms.ToolStripButton toolsSaveAs;
		private System.Windows.Forms.ToolStripButton cellMapImportWater;
		private System.Windows.Forms.ToolStripButton cellMapImportBuilding;
		private System.Windows.Forms.ToolStripButton cellMapImportLava;
		private System.Windows.Forms.ToolStripButton cellMapExportWater;
		private System.Windows.Forms.ToolStripButton cellMapExportBuilding;
		private System.Windows.Forms.ToolStripButton cellMapExportLava;
		private System.Windows.Forms.ToolStripSeparator heightMapSeparator1;
		private System.Windows.Forms.ToolStripSeparator cellMapSeparator1;
		private System.Windows.Forms.ToolStripSeparator cellMapSeparator2;
		private System.Windows.Forms.ToolStripSeparator cellMapSeparator3;
		private System.Windows.Forms.ToolStripSeparator cellMapSeparator4;
		private System.Windows.Forms.ToolStripButton cellMapImportCliff;
		private System.Windows.Forms.ToolStripButton cellMapExportCliff;
		private System.Windows.Forms.ToolStripButton cellMapImportSloped;
		private System.Windows.Forms.ToolStripButton cellMapExportSloped;
		private System.Windows.Forms.FlowLayoutPanel flowLayout;
		private System.Windows.Forms.ToolStripMenuItem menuHelp;
		private System.Windows.Forms.ToolStripMenuItem menuHelpForums;
		private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
		private System.Windows.Forms.ToolStripButton toolsAbout;
        private System.Windows.Forms.GroupBox tileMapGroup;
		private System.Windows.Forms.ToolStrip tileMapToolbar;
        private System.Windows.Forms.ToolStripButton tileMap0Import;
        private System.Windows.Forms.ToolStripButton tileMap0Export;
        private System.Windows.Forms.PictureBox tileMap0Preview;
		private System.Windows.Forms.PictureBox tileMap3Preview;
		private System.Windows.Forms.PictureBox tileMap2Preview;
		private System.Windows.Forms.PictureBox tileMap1Preview;
		private System.Windows.Forms.ToolStripSeparator tileMapSeparator1;
		private System.Windows.Forms.ToolStripButton tileMap1Import;
		private System.Windows.Forms.ToolStripButton tileMap1Export;
		private System.Windows.Forms.ToolStripSeparator tileMapSeparator2;
		private System.Windows.Forms.ToolStripButton tileMap2Import;
		private System.Windows.Forms.ToolStripButton tileMap2Export;
		private System.Windows.Forms.ToolStripSeparator tileMapSeparator3;
		private System.Windows.Forms.ToolStripButton tileMap3Import;
		private System.Windows.Forms.ToolStripButton tileMap3Export;
        private System.Windows.Forms.GroupBox rotationMapGroup;
        private System.Windows.Forms.PictureBox rotationMap3Preview;
        private System.Windows.Forms.PictureBox rotationMap2Preview;
        private System.Windows.Forms.PictureBox rotationMap1Preview;
        private System.Windows.Forms.PictureBox rotationMap0Preview;
        private System.Windows.Forms.ToolStrip rotationMapToolbar;
        private System.Windows.Forms.ToolStripButton rotationMap0Import;
        private System.Windows.Forms.ToolStripButton rotationMap0Export;
        private System.Windows.Forms.ToolStripSeparator rotationMapSeparator1;
        private System.Windows.Forms.ToolStripButton rotationMap1Import;
        private System.Windows.Forms.ToolStripButton rotationMap1Export;
        private System.Windows.Forms.ToolStripSeparator rotationMapSeparator2;
        private System.Windows.Forms.ToolStripButton rotationMap2Import;
        private System.Windows.Forms.ToolStripButton rotationMap2Export;
        private System.Windows.Forms.ToolStripSeparator rotationMapSeparator3;
        private System.Windows.Forms.ToolStripButton rotationMap3Import;
        private System.Windows.Forms.ToolStripButton rotationMap3Export;
        private System.Windows.Forms.GroupBox flipMapGroup;
        private System.Windows.Forms.PictureBox flipMap3Preview;
        private System.Windows.Forms.PictureBox flipMap2Preview;
        private System.Windows.Forms.PictureBox flipMap1Preview;
        private System.Windows.Forms.PictureBox flipMap0Preview;
        private System.Windows.Forms.ToolStrip flipMapToolbar;
        private System.Windows.Forms.ToolStripButton flipMap0Import;
        private System.Windows.Forms.ToolStripButton flipMap0Export;
        private System.Windows.Forms.ToolStripSeparator flipMapSeparator1;
        private System.Windows.Forms.ToolStripButton flipMap1Import;
        private System.Windows.Forms.ToolStripButton flipMap1Export;
        private System.Windows.Forms.ToolStripSeparator flipMapSeparator2;
        private System.Windows.Forms.ToolStripButton flipMap2Import;
        private System.Windows.Forms.ToolStripButton flipMap2Export;
        private System.Windows.Forms.ToolStripSeparator flipMapSeparator3;
        private System.Windows.Forms.ToolStripButton flipMap3Import;
        private System.Windows.Forms.ToolStripButton flipMap3Export;
        private System.Windows.Forms.GroupBox scaleMapGroup;
        private System.Windows.Forms.PictureBox scaleMap3Preview;
        private System.Windows.Forms.PictureBox scaleMap2Preview;
        private System.Windows.Forms.PictureBox scaleMap1Preview;
        private System.Windows.Forms.PictureBox scaleMap0Preview;
        private System.Windows.Forms.ToolStrip scaleMapToolbar;
        private System.Windows.Forms.ToolStripButton scaleMap0Import;
        private System.Windows.Forms.ToolStripButton scaleMap0Export;
        private System.Windows.Forms.ToolStripSeparator scaleMapSeparator1;
        private System.Windows.Forms.ToolStripButton scaleMap1Import;
        private System.Windows.Forms.ToolStripButton scaleMap1Export;
        private System.Windows.Forms.ToolStripSeparator scaleMapSeparator2;
        private System.Windows.Forms.ToolStripButton scaleMap2Import;
        private System.Windows.Forms.ToolStripButton scaleMap2Export;
        private System.Windows.Forms.ToolStripSeparator scaleMapSeparator3;
        private System.Windows.Forms.ToolStripButton scaleMap3Import;
        private System.Windows.Forms.ToolStripButton scaleMap3Export;
        private System.Windows.Forms.GroupBox uvModeMapGroup;
        private System.Windows.Forms.PictureBox uvModeMap3Preview;
        private System.Windows.Forms.PictureBox uvModeMap2Preview;
        private System.Windows.Forms.PictureBox uvModeMap1Preview;
        private System.Windows.Forms.PictureBox uvModeMap0Preview;
        private System.Windows.Forms.ToolStrip uvModeMapToolbar;
        private System.Windows.Forms.ToolStripButton uvModeMap0Import;
        private System.Windows.Forms.ToolStripButton uvModeMap0Export;
        private System.Windows.Forms.ToolStripSeparator uvModeMapSeparator1;
        private System.Windows.Forms.ToolStripButton uvModeMap1Import;
        private System.Windows.Forms.ToolStripButton uvModeMap1Export;
        private System.Windows.Forms.ToolStripSeparator uvModeMapSeparator2;
        private System.Windows.Forms.ToolStripButton uvModeMap2Import;
        private System.Windows.Forms.ToolStripButton uvModeMap2Export;
        private System.Windows.Forms.ToolStripSeparator uvModeMapSeparator3;
        private System.Windows.Forms.ToolStripButton uvModeMap3Import;
        private System.Windows.Forms.ToolStripButton uvModeMap3Export;
        private System.Windows.Forms.ToolStripButton heightMapTranslate;
		private System.Windows.Forms.ToolStripButton heightMapOverlayCheck;
		private System.Windows.Forms.PictureBox heightMapOverlay;
		private System.Windows.Forms.ToolStripLabel heightMapMinMaxLabel;
        private System.Windows.Forms.ToolStripButton heightMapTranslatePan;
        private System.Windows.Forms.ToolStripButton heightMapNormalize;
        private System.Windows.Forms.GroupBox flatnessMapGroup;
        private System.Windows.Forms.PictureBox tileFlatZoneIDs;
        private System.Windows.Forms.PictureBox tileFlatZones;
        private System.Windows.Forms.PictureBox tileFlatnessPreview;
        private System.Windows.Forms.ToolStrip tsFlatness;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButton6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButton8;
        private System.Windows.Forms.PictureBox tileAverageHeightPreview;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
    }
}