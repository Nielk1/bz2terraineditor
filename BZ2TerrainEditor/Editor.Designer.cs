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
            this.menu = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSeperator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpForums = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.tools = new System.Windows.Forms.ToolStrip();
            this.toolsNew = new System.Windows.Forms.ToolStripButton();
            this.toolsOpen = new System.Windows.Forms.ToolStripButton();
            this.toolsSave = new System.Windows.Forms.ToolStripButton();
            this.toolsSaveAs = new System.Windows.Forms.ToolStripButton();
            this.toolsAbout = new System.Windows.Forms.ToolStripButton();
            this.heightMapGroup = new System.Windows.Forms.GroupBox();
            this.heightMapOverlay = new System.Windows.Forms.PictureBox();
            this.heightMapToolbar = new System.Windows.Forms.ToolStrip();
            this.heightMapImport = new System.Windows.Forms.ToolStripButton();
            this.heightMapExport = new System.Windows.Forms.ToolStripButton();
            this.heightMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.heightMapTranslatePan = new System.Windows.Forms.ToolStripButton();
            this.heightMapTranslate = new System.Windows.Forms.ToolStripButton();
            this.heightMapNormalize = new System.Windows.Forms.ToolStripButton();
            this.heightMapOverlayCheck = new System.Windows.Forms.ToolStripButton();
            this.heightMapMinMaxLabel = new System.Windows.Forms.ToolStripLabel();
            this.heightMapPreview = new System.Windows.Forms.PictureBox();
            this.colorMapGroup = new System.Windows.Forms.GroupBox();
            this.colorMapToolbar = new System.Windows.Forms.ToolStrip();
            this.colorMapImport = new System.Windows.Forms.ToolStripButton();
            this.colorMapExport = new System.Windows.Forms.ToolStripButton();
            this.colorMapPreview = new System.Windows.Forms.PictureBox();
            this.normalMapGroup = new System.Windows.Forms.GroupBox();
            this.normalMapToolbar = new System.Windows.Forms.ToolStrip();
            this.normalMapImport = new System.Windows.Forms.ToolStripButton();
            this.normalMapExport = new System.Windows.Forms.ToolStripButton();
            this.normalMapPreview = new System.Windows.Forms.PictureBox();
            this.cellMapGroup = new System.Windows.Forms.GroupBox();
            this.cellMapToolbar = new System.Windows.Forms.ToolStrip();
            this.cellMapImportCliff = new System.Windows.Forms.ToolStripButton();
            this.cellMapExportCliff = new System.Windows.Forms.ToolStripButton();
            this.cellMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cellMapImportWater = new System.Windows.Forms.ToolStripButton();
            this.cellMapExportWater = new System.Windows.Forms.ToolStripButton();
            this.cellMapSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.cellMapImportBuilding = new System.Windows.Forms.ToolStripButton();
            this.cellMapExportBuilding = new System.Windows.Forms.ToolStripButton();
            this.cellMapSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.cellMapImportLava = new System.Windows.Forms.ToolStripButton();
            this.cellMapExportLava = new System.Windows.Forms.ToolStripButton();
            this.cellMapSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.cellMapImportSloped = new System.Windows.Forms.ToolStripButton();
            this.cellMapExportSloped = new System.Windows.Forms.ToolStripButton();
            this.cellMapPreview = new System.Windows.Forms.PictureBox();
            this.alphaMap1Group = new System.Windows.Forms.GroupBox();
            this.alphaMap1Toolbar = new System.Windows.Forms.ToolStrip();
            this.alphaMap1Import = new System.Windows.Forms.ToolStripButton();
            this.alphaMap1Export = new System.Windows.Forms.ToolStripButton();
            this.alphaMap1Preview = new System.Windows.Forms.PictureBox();
            this.alphaMap2Group = new System.Windows.Forms.GroupBox();
            this.alphaMap2Toolbar = new System.Windows.Forms.ToolStrip();
            this.alphaMap2Import = new System.Windows.Forms.ToolStripButton();
            this.alphaMap2Export = new System.Windows.Forms.ToolStripButton();
            this.alphaMap2Preview = new System.Windows.Forms.PictureBox();
            this.alphaMap3Group = new System.Windows.Forms.GroupBox();
            this.alphaMap3Toolbar = new System.Windows.Forms.ToolStrip();
            this.alphaMap3Import = new System.Windows.Forms.ToolStripButton();
            this.alphaMap3Export = new System.Windows.Forms.ToolStripButton();
            this.alphaMap3Preview = new System.Windows.Forms.PictureBox();
            this.flowLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.tileMapGroup = new System.Windows.Forms.GroupBox();
            this.tileMap3Preview = new System.Windows.Forms.PictureBox();
            this.tileMap2Preview = new System.Windows.Forms.PictureBox();
            this.tileMap1Preview = new System.Windows.Forms.PictureBox();
            this.tileMapToolbar = new System.Windows.Forms.ToolStrip();
            this.tileMap0Import = new System.Windows.Forms.ToolStripButton();
            this.tileMap0Export = new System.Windows.Forms.ToolStripButton();
            this.tileMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tileMap1Import = new System.Windows.Forms.ToolStripButton();
            this.tileMap1Export = new System.Windows.Forms.ToolStripButton();
            this.tileMapSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tileMap2Import = new System.Windows.Forms.ToolStripButton();
            this.tileMap2Export = new System.Windows.Forms.ToolStripButton();
            this.tileMapSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tileMap3Import = new System.Windows.Forms.ToolStripButton();
            this.tileMap3Export = new System.Windows.Forms.ToolStripButton();
            this.tileMap0Preview = new System.Windows.Forms.PictureBox();
            this.rotationMapGroup = new System.Windows.Forms.GroupBox();
            this.rotationMap3Preview = new System.Windows.Forms.PictureBox();
            this.rotationMap2Preview = new System.Windows.Forms.PictureBox();
            this.rotationMap1Preview = new System.Windows.Forms.PictureBox();
            this.rotationMapToolbar = new System.Windows.Forms.ToolStrip();
            this.rotationMap0Import = new System.Windows.Forms.ToolStripButton();
            this.rotationMap0Export = new System.Windows.Forms.ToolStripButton();
            this.rotationMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.rotationMap1Import = new System.Windows.Forms.ToolStripButton();
            this.rotationMap1Export = new System.Windows.Forms.ToolStripButton();
            this.rotationMapSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.rotationMap2Import = new System.Windows.Forms.ToolStripButton();
            this.rotationMap2Export = new System.Windows.Forms.ToolStripButton();
            this.rotationMapSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.rotationMap3Import = new System.Windows.Forms.ToolStripButton();
            this.rotationMap3Export = new System.Windows.Forms.ToolStripButton();
            this.rotationMap0Preview = new System.Windows.Forms.PictureBox();
            this.flipMapGroup = new System.Windows.Forms.GroupBox();
            this.flipMap3Preview = new System.Windows.Forms.PictureBox();
            this.flipMap2Preview = new System.Windows.Forms.PictureBox();
            this.flipMap1Preview = new System.Windows.Forms.PictureBox();
            this.flipMapToolbar = new System.Windows.Forms.ToolStrip();
            this.flipMap0Import = new System.Windows.Forms.ToolStripButton();
            this.flipMap0Export = new System.Windows.Forms.ToolStripButton();
            this.flipMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.flipMap1Import = new System.Windows.Forms.ToolStripButton();
            this.flipMap1Export = new System.Windows.Forms.ToolStripButton();
            this.flipMapSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.flipMap2Import = new System.Windows.Forms.ToolStripButton();
            this.flipMap2Export = new System.Windows.Forms.ToolStripButton();
            this.flipMapSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.flipMap3Import = new System.Windows.Forms.ToolStripButton();
            this.flipMap3Export = new System.Windows.Forms.ToolStripButton();
            this.flipMap0Preview = new System.Windows.Forms.PictureBox();
            this.scaleMapGroup = new System.Windows.Forms.GroupBox();
            this.scaleMap3Preview = new System.Windows.Forms.PictureBox();
            this.scaleMap2Preview = new System.Windows.Forms.PictureBox();
            this.scaleMap1Preview = new System.Windows.Forms.PictureBox();
            this.scaleMapToolbar = new System.Windows.Forms.ToolStrip();
            this.scaleMap0Import = new System.Windows.Forms.ToolStripButton();
            this.scaleMap0Export = new System.Windows.Forms.ToolStripButton();
            this.scaleMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.scaleMap1Import = new System.Windows.Forms.ToolStripButton();
            this.scaleMap1Export = new System.Windows.Forms.ToolStripButton();
            this.scaleMapSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.scaleMap2Import = new System.Windows.Forms.ToolStripButton();
            this.scaleMap2Export = new System.Windows.Forms.ToolStripButton();
            this.scaleMapSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.scaleMap3Import = new System.Windows.Forms.ToolStripButton();
            this.scaleMap3Export = new System.Windows.Forms.ToolStripButton();
            this.scaleMap0Preview = new System.Windows.Forms.PictureBox();
            this.uvModeMapGroup = new System.Windows.Forms.GroupBox();
            this.uvModeMap3Preview = new System.Windows.Forms.PictureBox();
            this.uvModeMap2Preview = new System.Windows.Forms.PictureBox();
            this.uvModeMap1Preview = new System.Windows.Forms.PictureBox();
            this.uvModeMapToolbar = new System.Windows.Forms.ToolStrip();
            this.uvModeMap0Import = new System.Windows.Forms.ToolStripButton();
            this.uvModeMap0Export = new System.Windows.Forms.ToolStripButton();
            this.uvModeMapSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.uvModeMap1Import = new System.Windows.Forms.ToolStripButton();
            this.uvModeMap1Export = new System.Windows.Forms.ToolStripButton();
            this.uvModeMapSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.uvModeMap2Import = new System.Windows.Forms.ToolStripButton();
            this.uvModeMap2Export = new System.Windows.Forms.ToolStripButton();
            this.uvModeMapSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.uvModeMap3Import = new System.Windows.Forms.ToolStripButton();
            this.uvModeMap3Export = new System.Windows.Forms.ToolStripButton();
            this.uvModeMap0Preview = new System.Windows.Forms.PictureBox();
            this.flatnessMapGroup = new System.Windows.Forms.GroupBox();
            this.tileFlatZoneIDs = new System.Windows.Forms.PictureBox();
            this.tileFlatZones = new System.Windows.Forms.PictureBox();
            this.tileFlatnessPreview = new System.Windows.Forms.PictureBox();
            this.tsFlatness = new System.Windows.Forms.ToolStrip();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton6 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton8 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.tileAverageHeightPreview = new System.Windows.Forms.PictureBox();
            this.menu.SuspendLayout();
            this.tools.SuspendLayout();
            this.heightMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightMapOverlay)).BeginInit();
            this.heightMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightMapPreview)).BeginInit();
            this.colorMapGroup.SuspendLayout();
            this.colorMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colorMapPreview)).BeginInit();
            this.normalMapGroup.SuspendLayout();
            this.normalMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.normalMapPreview)).BeginInit();
            this.cellMapGroup.SuspendLayout();
            this.cellMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cellMapPreview)).BeginInit();
            this.alphaMap1Group.SuspendLayout();
            this.alphaMap1Toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaMap1Preview)).BeginInit();
            this.alphaMap2Group.SuspendLayout();
            this.alphaMap2Toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaMap2Preview)).BeginInit();
            this.alphaMap3Group.SuspendLayout();
            this.alphaMap3Toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaMap3Preview)).BeginInit();
            this.flowLayout.SuspendLayout();
            this.tileMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap3Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap2Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap1Preview)).BeginInit();
            this.tileMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap0Preview)).BeginInit();
            this.rotationMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap3Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap2Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap1Preview)).BeginInit();
            this.rotationMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap0Preview)).BeginInit();
            this.flipMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap3Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap2Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap1Preview)).BeginInit();
            this.flipMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap0Preview)).BeginInit();
            this.scaleMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap3Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap2Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap1Preview)).BeginInit();
            this.scaleMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap0Preview)).BeginInit();
            this.uvModeMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap3Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap2Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap1Preview)).BeginInit();
            this.uvModeMapToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap0Preview)).BeginInit();
            this.flatnessMapGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileFlatZoneIDs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileFlatZones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileFlatnessPreview)).BeginInit();
            this.tsFlatness.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileAverageHeightPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuHelp});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(1258, 24);
            this.menu.TabIndex = 0;
            this.menu.Text = "mainMenu";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileNew,
            this.menuFileOpen,
            this.menuFileSave,
            this.menuFileSaveAs,
            this.menuFileSeperator1,
            this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "&File";
            // 
            // menuFileNew
            // 
            this.menuFileNew.Image = global::BZ2TerrainEditor.Properties.Resources.map;
            this.menuFileNew.Name = "menuFileNew";
            this.menuFileNew.Size = new System.Drawing.Size(123, 22);
            this.menuFileNew.Text = "&New...";
            this.menuFileNew.Click += new System.EventHandler(this.newTerrain);
            // 
            // menuFileOpen
            // 
            this.menuFileOpen.Image = global::BZ2TerrainEditor.Properties.Resources.folder_open;
            this.menuFileOpen.Name = "menuFileOpen";
            this.menuFileOpen.Size = new System.Drawing.Size(123, 22);
            this.menuFileOpen.Text = "&Open...";
            this.menuFileOpen.Click += new System.EventHandler(this.openTerrain);
            // 
            // menuFileSave
            // 
            this.menuFileSave.Image = global::BZ2TerrainEditor.Properties.Resources.disk_black;
            this.menuFileSave.Name = "menuFileSave";
            this.menuFileSave.Size = new System.Drawing.Size(123, 22);
            this.menuFileSave.Text = "&Save";
            this.menuFileSave.Click += new System.EventHandler(this.saveTerrain);
            // 
            // menuFileSaveAs
            // 
            this.menuFileSaveAs.Image = global::BZ2TerrainEditor.Properties.Resources.disks_black;
            this.menuFileSaveAs.Name = "menuFileSaveAs";
            this.menuFileSaveAs.Size = new System.Drawing.Size(123, 22);
            this.menuFileSaveAs.Text = "&Save As...";
            this.menuFileSaveAs.Click += new System.EventHandler(this.saveAsTerrain);
            // 
            // menuFileSeperator1
            // 
            this.menuFileSeperator1.Name = "menuFileSeperator1";
            this.menuFileSeperator1.Size = new System.Drawing.Size(120, 6);
            // 
            // menuFileExit
            // 
            this.menuFileExit.Image = global::BZ2TerrainEditor.Properties.Resources.cross;
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.Size = new System.Drawing.Size(123, 22);
            this.menuFileExit.Text = "&Exit";
            this.menuFileExit.Click += new System.EventHandler(this.menuFileExit_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelpForums,
            this.menuHelpAbout});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "&Help";
            // 
            // menuHelpForums
            // 
            this.menuHelpForums.Image = global::BZ2TerrainEditor.Properties.Resources.bzforums;
            this.menuHelpForums.Name = "menuHelpForums";
            this.menuHelpForums.Size = new System.Drawing.Size(137, 22);
            this.menuHelpForums.Text = "&BZ2 Forums";
            this.menuHelpForums.Click += new System.EventHandler(this.menuHelpForums_Click);
            // 
            // menuHelpAbout
            // 
            this.menuHelpAbout.Image = global::BZ2TerrainEditor.Properties.Resources.information;
            this.menuHelpAbout.Name = "menuHelpAbout";
            this.menuHelpAbout.Size = new System.Drawing.Size(137, 22);
            this.menuHelpAbout.Text = "&About";
            this.menuHelpAbout.Click += new System.EventHandler(this.menuHelpAbout_Click);
            // 
            // tools
            // 
            this.tools.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tools.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolsNew,
            this.toolsOpen,
            this.toolsSave,
            this.toolsSaveAs,
            this.toolsAbout});
            this.tools.Location = new System.Drawing.Point(0, 24);
            this.tools.Name = "tools";
            this.tools.Size = new System.Drawing.Size(1258, 25);
            this.tools.TabIndex = 9;
            this.tools.Text = "toolStrip1";
            // 
            // toolsNew
            // 
            this.toolsNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolsNew.Image = global::BZ2TerrainEditor.Properties.Resources.map;
            this.toolsNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolsNew.Name = "toolsNew";
            this.toolsNew.Size = new System.Drawing.Size(23, 22);
            this.toolsNew.Text = "New...";
            this.toolsNew.Click += new System.EventHandler(this.newTerrain);
            // 
            // toolsOpen
            // 
            this.toolsOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolsOpen.Image = global::BZ2TerrainEditor.Properties.Resources.folder_open;
            this.toolsOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolsOpen.Name = "toolsOpen";
            this.toolsOpen.Size = new System.Drawing.Size(23, 22);
            this.toolsOpen.Text = "Open...";
            this.toolsOpen.Click += new System.EventHandler(this.openTerrain);
            // 
            // toolsSave
            // 
            this.toolsSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolsSave.Image = global::BZ2TerrainEditor.Properties.Resources.disk_black;
            this.toolsSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolsSave.Name = "toolsSave";
            this.toolsSave.Size = new System.Drawing.Size(23, 22);
            this.toolsSave.Text = "Save";
            this.toolsSave.Click += new System.EventHandler(this.saveTerrain);
            // 
            // toolsSaveAs
            // 
            this.toolsSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolsSaveAs.Image = global::BZ2TerrainEditor.Properties.Resources.disks_black;
            this.toolsSaveAs.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolsSaveAs.Name = "toolsSaveAs";
            this.toolsSaveAs.Size = new System.Drawing.Size(23, 22);
            this.toolsSaveAs.Text = "Save As...";
            this.toolsSaveAs.Click += new System.EventHandler(this.saveAsTerrain);
            // 
            // toolsAbout
            // 
            this.toolsAbout.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolsAbout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolsAbout.Image = global::BZ2TerrainEditor.Properties.Resources.information;
            this.toolsAbout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolsAbout.Name = "toolsAbout";
            this.toolsAbout.Size = new System.Drawing.Size(23, 22);
            this.toolsAbout.Text = "toolStripButton3";
            this.toolsAbout.Click += new System.EventHandler(this.menuHelpAbout_Click);
            // 
            // heightMapGroup
            // 
            this.heightMapGroup.Controls.Add(this.heightMapOverlay);
            this.heightMapGroup.Controls.Add(this.heightMapToolbar);
            this.heightMapGroup.Controls.Add(this.heightMapPreview);
            this.heightMapGroup.Location = new System.Drawing.Point(3, 3);
            this.heightMapGroup.Name = "heightMapGroup";
            this.heightMapGroup.Size = new System.Drawing.Size(296, 334);
            this.heightMapGroup.TabIndex = 10;
            this.heightMapGroup.TabStop = false;
            this.heightMapGroup.Text = "Height Map";
            // 
            // heightMapOverlay
            // 
            this.heightMapOverlay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.heightMapOverlay.BackColor = System.Drawing.Color.Black;
            this.heightMapOverlay.Location = new System.Drawing.Point(6, 44);
            this.heightMapOverlay.Name = "heightMapOverlay";
            this.heightMapOverlay.Size = new System.Drawing.Size(284, 284);
            this.heightMapOverlay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.heightMapOverlay.TabIndex = 3;
            this.heightMapOverlay.TabStop = false;
            this.heightMapOverlay.Visible = false;
            // 
            // heightMapToolbar
            // 
            this.heightMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.heightMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.heightMapImport,
            this.heightMapExport,
            this.heightMapSeparator1,
            this.heightMapTranslatePan,
            this.heightMapTranslate,
            this.heightMapNormalize,
            this.heightMapOverlayCheck,
            this.heightMapMinMaxLabel});
            this.heightMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.heightMapToolbar.Name = "heightMapToolbar";
            this.heightMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.heightMapToolbar.TabIndex = 2;
            this.heightMapToolbar.Text = "toolStrip2";
            // 
            // heightMapImport
            // 
            this.heightMapImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.heightMapImport.Image = ((System.Drawing.Image)(resources.GetObject("heightMapImport.Image")));
            this.heightMapImport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.heightMapImport.Name = "heightMapImport";
            this.heightMapImport.Size = new System.Drawing.Size(23, 22);
            this.heightMapImport.Text = "Import";
            this.heightMapImport.Click += new System.EventHandler(this.heightMapImport_Click);
            // 
            // heightMapExport
            // 
            this.heightMapExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.heightMapExport.Image = ((System.Drawing.Image)(resources.GetObject("heightMapExport.Image")));
            this.heightMapExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.heightMapExport.Name = "heightMapExport";
            this.heightMapExport.Size = new System.Drawing.Size(23, 22);
            this.heightMapExport.Text = "Export";
            this.heightMapExport.Click += new System.EventHandler(this.heightMapExport_Click);
            // 
            // heightMapSeparator1
            // 
            this.heightMapSeparator1.Name = "heightMapSeparator1";
            this.heightMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // heightMapTranslatePan
            // 
            this.heightMapTranslatePan.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.heightMapTranslatePan.Image = global::BZ2TerrainEditor.Properties.Resources.arrow_move;
            this.heightMapTranslatePan.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.heightMapTranslatePan.Name = "heightMapTranslatePan";
            this.heightMapTranslatePan.Size = new System.Drawing.Size(23, 22);
            this.heightMapTranslatePan.Text = "Translate Pan";
            this.heightMapTranslatePan.Click += new System.EventHandler(this.heightMapTranslatePan_Click);
            // 
            // heightMapTranslate
            // 
            this.heightMapTranslate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.heightMapTranslate.Image = global::BZ2TerrainEditor.Properties.Resources.arrow_resize_090;
            this.heightMapTranslate.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.heightMapTranslate.Name = "heightMapTranslate";
            this.heightMapTranslate.Size = new System.Drawing.Size(23, 22);
            this.heightMapTranslate.Text = "Translate Height";
            this.heightMapTranslate.Click += new System.EventHandler(this.heightMapTranslate_Click);
            // 
            // heightMapNormalize
            // 
            this.heightMapNormalize.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.heightMapNormalize.Image = global::BZ2TerrainEditor.Properties.Resources.arrow_rescale_090;
            this.heightMapNormalize.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.heightMapNormalize.Name = "heightMapNormalize";
            this.heightMapNormalize.Size = new System.Drawing.Size(23, 22);
            this.heightMapNormalize.Text = "toolStripButton1";
            this.heightMapNormalize.ToolTipText = "Normalize (Rescale) Height";
            this.heightMapNormalize.Click += new System.EventHandler(this.heightMapNormalize_Click);
            // 
            // heightMapOverlayCheck
            // 
            this.heightMapOverlayCheck.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.heightMapOverlayCheck.CheckOnClick = true;
            this.heightMapOverlayCheck.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.heightMapOverlayCheck.Image = global::BZ2TerrainEditor.Properties.Resources.exclamation_circle;
            this.heightMapOverlayCheck.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.heightMapOverlayCheck.Name = "heightMapOverlayCheck";
            this.heightMapOverlayCheck.Size = new System.Drawing.Size(23, 22);
            this.heightMapOverlayCheck.Text = "Overlay heights below 0";
            this.heightMapOverlayCheck.Click += new System.EventHandler(this.heightMapOverlayCheck_Click);
            // 
            // heightMapMinMaxLabel
            // 
            this.heightMapMinMaxLabel.Name = "heightMapMinMaxLabel";
            this.heightMapMinMaxLabel.Size = new System.Drawing.Size(81, 22);
            this.heightMapMinMaxLabel.Text = "min: 0, max: 0";
            // 
            // heightMapPreview
            // 
            this.heightMapPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.heightMapPreview.BackColor = System.Drawing.Color.Black;
            this.heightMapPreview.Location = new System.Drawing.Point(6, 44);
            this.heightMapPreview.Name = "heightMapPreview";
            this.heightMapPreview.Size = new System.Drawing.Size(284, 284);
            this.heightMapPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.heightMapPreview.TabIndex = 1;
            this.heightMapPreview.TabStop = false;
            this.heightMapPreview.Click += new System.EventHandler(this.heightMapPreview_Click);
            // 
            // colorMapGroup
            // 
            this.colorMapGroup.Controls.Add(this.colorMapToolbar);
            this.colorMapGroup.Controls.Add(this.colorMapPreview);
            this.colorMapGroup.Location = new System.Drawing.Point(305, 3);
            this.colorMapGroup.Name = "colorMapGroup";
            this.colorMapGroup.Size = new System.Drawing.Size(296, 334);
            this.colorMapGroup.TabIndex = 10;
            this.colorMapGroup.TabStop = false;
            this.colorMapGroup.Text = "Color Map";
            // 
            // colorMapToolbar
            // 
            this.colorMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.colorMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorMapImport,
            this.colorMapExport});
            this.colorMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.colorMapToolbar.Name = "colorMapToolbar";
            this.colorMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.colorMapToolbar.TabIndex = 2;
            this.colorMapToolbar.Text = "toolStrip2";
            // 
            // colorMapImport
            // 
            this.colorMapImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.colorMapImport.Image = ((System.Drawing.Image)(resources.GetObject("colorMapImport.Image")));
            this.colorMapImport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.colorMapImport.Name = "colorMapImport";
            this.colorMapImport.Size = new System.Drawing.Size(23, 22);
            this.colorMapImport.Text = "Import";
            this.colorMapImport.Click += new System.EventHandler(this.colorMapImport_Click);
            // 
            // colorMapExport
            // 
            this.colorMapExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.colorMapExport.Image = global::BZ2TerrainEditor.Properties.Resources.document_export;
            this.colorMapExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.colorMapExport.Name = "colorMapExport";
            this.colorMapExport.Size = new System.Drawing.Size(23, 22);
            this.colorMapExport.Text = "Export";
            this.colorMapExport.Click += new System.EventHandler(this.colorMapExport_Click);
            // 
            // colorMapPreview
            // 
            this.colorMapPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.colorMapPreview.BackColor = System.Drawing.Color.Black;
            this.colorMapPreview.Location = new System.Drawing.Point(6, 44);
            this.colorMapPreview.Name = "colorMapPreview";
            this.colorMapPreview.Size = new System.Drawing.Size(284, 284);
            this.colorMapPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.colorMapPreview.TabIndex = 1;
            this.colorMapPreview.TabStop = false;
            this.colorMapPreview.Click += new System.EventHandler(this.colorMapPreview_Click);
            // 
            // normalMapGroup
            // 
            this.normalMapGroup.Controls.Add(this.normalMapToolbar);
            this.normalMapGroup.Controls.Add(this.normalMapPreview);
            this.normalMapGroup.Location = new System.Drawing.Point(607, 3);
            this.normalMapGroup.Name = "normalMapGroup";
            this.normalMapGroup.Size = new System.Drawing.Size(296, 334);
            this.normalMapGroup.TabIndex = 10;
            this.normalMapGroup.TabStop = false;
            this.normalMapGroup.Text = "Normal Map";
            // 
            // normalMapToolbar
            // 
            this.normalMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.normalMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.normalMapImport,
            this.normalMapExport});
            this.normalMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.normalMapToolbar.Name = "normalMapToolbar";
            this.normalMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.normalMapToolbar.TabIndex = 2;
            this.normalMapToolbar.Text = "toolStrip2";
            // 
            // normalMapImport
            // 
            this.normalMapImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.normalMapImport.Image = ((System.Drawing.Image)(resources.GetObject("normalMapImport.Image")));
            this.normalMapImport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.normalMapImport.Name = "normalMapImport";
            this.normalMapImport.Size = new System.Drawing.Size(23, 22);
            this.normalMapImport.Text = "Import";
            this.normalMapImport.Click += new System.EventHandler(this.normalMapImport_Click);
            // 
            // normalMapExport
            // 
            this.normalMapExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.normalMapExport.Image = ((System.Drawing.Image)(resources.GetObject("normalMapExport.Image")));
            this.normalMapExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.normalMapExport.Name = "normalMapExport";
            this.normalMapExport.Size = new System.Drawing.Size(23, 22);
            this.normalMapExport.Text = "Export";
            this.normalMapExport.Click += new System.EventHandler(this.normalMapExport_Click);
            // 
            // normalMapPreview
            // 
            this.normalMapPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.normalMapPreview.BackColor = System.Drawing.Color.Black;
            this.normalMapPreview.Location = new System.Drawing.Point(6, 44);
            this.normalMapPreview.Name = "normalMapPreview";
            this.normalMapPreview.Size = new System.Drawing.Size(284, 284);
            this.normalMapPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.normalMapPreview.TabIndex = 1;
            this.normalMapPreview.TabStop = false;
            this.normalMapPreview.Click += new System.EventHandler(this.normalMapPreview_Click);
            // 
            // cellMapGroup
            // 
            this.cellMapGroup.Controls.Add(this.cellMapToolbar);
            this.cellMapGroup.Controls.Add(this.cellMapPreview);
            this.cellMapGroup.Location = new System.Drawing.Point(909, 3);
            this.cellMapGroup.Name = "cellMapGroup";
            this.cellMapGroup.Size = new System.Drawing.Size(296, 334);
            this.cellMapGroup.TabIndex = 10;
            this.cellMapGroup.TabStop = false;
            this.cellMapGroup.Text = "Cell Type Map";
            // 
            // cellMapToolbar
            // 
            this.cellMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.cellMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cellMapImportCliff,
            this.cellMapExportCliff,
            this.cellMapSeparator1,
            this.cellMapImportWater,
            this.cellMapExportWater,
            this.cellMapSeparator2,
            this.cellMapImportBuilding,
            this.cellMapExportBuilding,
            this.cellMapSeparator3,
            this.cellMapImportLava,
            this.cellMapExportLava,
            this.cellMapSeparator4,
            this.cellMapImportSloped,
            this.cellMapExportSloped});
            this.cellMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.cellMapToolbar.Name = "cellMapToolbar";
            this.cellMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.cellMapToolbar.TabIndex = 2;
            this.cellMapToolbar.Text = "toolStrip2";
            // 
            // cellMapImportCliff
            // 
            this.cellMapImportCliff.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapImportCliff.Image = global::BZ2TerrainEditor.Properties.Resources.cliff_import;
            this.cellMapImportCliff.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapImportCliff.Name = "cellMapImportCliff";
            this.cellMapImportCliff.Size = new System.Drawing.Size(23, 22);
            this.cellMapImportCliff.Text = "Import Cliff Bitmap";
            this.cellMapImportCliff.Click += new System.EventHandler(this.cellMapImportCliff_Click);
            // 
            // cellMapExportCliff
            // 
            this.cellMapExportCliff.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapExportCliff.Image = global::BZ2TerrainEditor.Properties.Resources.cliff_export;
            this.cellMapExportCliff.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapExportCliff.Name = "cellMapExportCliff";
            this.cellMapExportCliff.Size = new System.Drawing.Size(23, 22);
            this.cellMapExportCliff.Text = "Export Cliff Bitmap";
            this.cellMapExportCliff.Click += new System.EventHandler(this.cellMapExportCliff_Click);
            // 
            // cellMapSeparator1
            // 
            this.cellMapSeparator1.Name = "cellMapSeparator1";
            this.cellMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // cellMapImportWater
            // 
            this.cellMapImportWater.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapImportWater.Image = global::BZ2TerrainEditor.Properties.Resources.water_import;
            this.cellMapImportWater.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapImportWater.Name = "cellMapImportWater";
            this.cellMapImportWater.Size = new System.Drawing.Size(23, 22);
            this.cellMapImportWater.Text = "Import Water Bitmap";
            this.cellMapImportWater.Click += new System.EventHandler(this.cellMapImportWater_Click);
            // 
            // cellMapExportWater
            // 
            this.cellMapExportWater.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapExportWater.Image = global::BZ2TerrainEditor.Properties.Resources.water_export;
            this.cellMapExportWater.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapExportWater.Name = "cellMapExportWater";
            this.cellMapExportWater.Size = new System.Drawing.Size(23, 22);
            this.cellMapExportWater.Text = "Export Water Bitmap";
            this.cellMapExportWater.Click += new System.EventHandler(this.cellMapExportWater_Click);
            // 
            // cellMapSeparator2
            // 
            this.cellMapSeparator2.Name = "cellMapSeparator2";
            this.cellMapSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // cellMapImportBuilding
            // 
            this.cellMapImportBuilding.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapImportBuilding.Image = global::BZ2TerrainEditor.Properties.Resources.building_import;
            this.cellMapImportBuilding.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapImportBuilding.Name = "cellMapImportBuilding";
            this.cellMapImportBuilding.Size = new System.Drawing.Size(23, 22);
            this.cellMapImportBuilding.Text = "Import Building Bitmap";
            this.cellMapImportBuilding.Click += new System.EventHandler(this.cellMapImportBuilding_Click);
            // 
            // cellMapExportBuilding
            // 
            this.cellMapExportBuilding.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapExportBuilding.Image = global::BZ2TerrainEditor.Properties.Resources.building_export;
            this.cellMapExportBuilding.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapExportBuilding.Name = "cellMapExportBuilding";
            this.cellMapExportBuilding.Size = new System.Drawing.Size(23, 22);
            this.cellMapExportBuilding.Text = "Export Building Bitmap";
            this.cellMapExportBuilding.Click += new System.EventHandler(this.cellMapExportBuilding_Click);
            // 
            // cellMapSeparator3
            // 
            this.cellMapSeparator3.Name = "cellMapSeparator3";
            this.cellMapSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // cellMapImportLava
            // 
            this.cellMapImportLava.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapImportLava.Image = global::BZ2TerrainEditor.Properties.Resources.fire_import;
            this.cellMapImportLava.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapImportLava.Name = "cellMapImportLava";
            this.cellMapImportLava.Size = new System.Drawing.Size(23, 22);
            this.cellMapImportLava.Text = "Import Lava Bitmap";
            this.cellMapImportLava.Click += new System.EventHandler(this.cellMapImportLava_Click);
            // 
            // cellMapExportLava
            // 
            this.cellMapExportLava.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapExportLava.Image = global::BZ2TerrainEditor.Properties.Resources.fire_export;
            this.cellMapExportLava.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapExportLava.Name = "cellMapExportLava";
            this.cellMapExportLava.Size = new System.Drawing.Size(23, 22);
            this.cellMapExportLava.Text = "Export Lava Bitmap";
            this.cellMapExportLava.Click += new System.EventHandler(this.cellMapExportLava_Click);
            // 
            // cellMapSeparator4
            // 
            this.cellMapSeparator4.Name = "cellMapSeparator4";
            this.cellMapSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // cellMapImportSloped
            // 
            this.cellMapImportSloped.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapImportSloped.Image = global::BZ2TerrainEditor.Properties.Resources.sloped_import;
            this.cellMapImportSloped.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapImportSloped.Name = "cellMapImportSloped";
            this.cellMapImportSloped.Size = new System.Drawing.Size(23, 22);
            this.cellMapImportSloped.Text = "Import Sloped Surface Bitmap";
            this.cellMapImportSloped.Click += new System.EventHandler(this.cellMapImportSloped_Click);
            // 
            // cellMapExportSloped
            // 
            this.cellMapExportSloped.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cellMapExportSloped.Image = global::BZ2TerrainEditor.Properties.Resources.sloped_export;
            this.cellMapExportSloped.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cellMapExportSloped.Name = "cellMapExportSloped";
            this.cellMapExportSloped.Size = new System.Drawing.Size(23, 22);
            this.cellMapExportSloped.Text = "Export Sloped Surface Bitmap";
            this.cellMapExportSloped.Click += new System.EventHandler(this.cellMapExportSloped_Click);
            // 
            // cellMapPreview
            // 
            this.cellMapPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cellMapPreview.BackColor = System.Drawing.Color.Black;
            this.cellMapPreview.Location = new System.Drawing.Point(6, 44);
            this.cellMapPreview.Name = "cellMapPreview";
            this.cellMapPreview.Size = new System.Drawing.Size(284, 284);
            this.cellMapPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.cellMapPreview.TabIndex = 1;
            this.cellMapPreview.TabStop = false;
            this.cellMapPreview.Click += new System.EventHandler(this.cellMapPreview_Click);
            // 
            // alphaMap1Group
            // 
            this.alphaMap1Group.Controls.Add(this.alphaMap1Toolbar);
            this.alphaMap1Group.Controls.Add(this.alphaMap1Preview);
            this.alphaMap1Group.Location = new System.Drawing.Point(3, 343);
            this.alphaMap1Group.Name = "alphaMap1Group";
            this.alphaMap1Group.Size = new System.Drawing.Size(296, 334);
            this.alphaMap1Group.TabIndex = 10;
            this.alphaMap1Group.TabStop = false;
            this.alphaMap1Group.Text = "Alpha Map (Layer 1)";
            // 
            // alphaMap1Toolbar
            // 
            this.alphaMap1Toolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.alphaMap1Toolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alphaMap1Import,
            this.alphaMap1Export});
            this.alphaMap1Toolbar.Location = new System.Drawing.Point(3, 16);
            this.alphaMap1Toolbar.Name = "alphaMap1Toolbar";
            this.alphaMap1Toolbar.Size = new System.Drawing.Size(290, 25);
            this.alphaMap1Toolbar.TabIndex = 2;
            this.alphaMap1Toolbar.Text = "toolStrip2";
            // 
            // alphaMap1Import
            // 
            this.alphaMap1Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.alphaMap1Import.Image = ((System.Drawing.Image)(resources.GetObject("alphaMap1Import.Image")));
            this.alphaMap1Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.alphaMap1Import.Name = "alphaMap1Import";
            this.alphaMap1Import.Size = new System.Drawing.Size(23, 22);
            this.alphaMap1Import.Text = "Import";
            this.alphaMap1Import.Click += new System.EventHandler(this.alphaMap1Import_Click);
            // 
            // alphaMap1Export
            // 
            this.alphaMap1Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.alphaMap1Export.Image = ((System.Drawing.Image)(resources.GetObject("alphaMap1Export.Image")));
            this.alphaMap1Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.alphaMap1Export.Name = "alphaMap1Export";
            this.alphaMap1Export.Size = new System.Drawing.Size(23, 22);
            this.alphaMap1Export.Text = "Export";
            this.alphaMap1Export.Click += new System.EventHandler(this.alphaMap1Export_Click);
            // 
            // alphaMap1Preview
            // 
            this.alphaMap1Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.alphaMap1Preview.BackColor = System.Drawing.Color.Black;
            this.alphaMap1Preview.Location = new System.Drawing.Point(6, 44);
            this.alphaMap1Preview.Name = "alphaMap1Preview";
            this.alphaMap1Preview.Size = new System.Drawing.Size(284, 284);
            this.alphaMap1Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.alphaMap1Preview.TabIndex = 1;
            this.alphaMap1Preview.TabStop = false;
            this.alphaMap1Preview.Click += new System.EventHandler(this.alphaMap1Preview_Click);
            // 
            // alphaMap2Group
            // 
            this.alphaMap2Group.Controls.Add(this.alphaMap2Toolbar);
            this.alphaMap2Group.Controls.Add(this.alphaMap2Preview);
            this.alphaMap2Group.Location = new System.Drawing.Point(305, 343);
            this.alphaMap2Group.Name = "alphaMap2Group";
            this.alphaMap2Group.Size = new System.Drawing.Size(296, 334);
            this.alphaMap2Group.TabIndex = 10;
            this.alphaMap2Group.TabStop = false;
            this.alphaMap2Group.Text = "Alpha Map (Layer 2)";
            // 
            // alphaMap2Toolbar
            // 
            this.alphaMap2Toolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.alphaMap2Toolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alphaMap2Import,
            this.alphaMap2Export});
            this.alphaMap2Toolbar.Location = new System.Drawing.Point(3, 16);
            this.alphaMap2Toolbar.Name = "alphaMap2Toolbar";
            this.alphaMap2Toolbar.Size = new System.Drawing.Size(290, 25);
            this.alphaMap2Toolbar.TabIndex = 2;
            this.alphaMap2Toolbar.Text = "toolStrip2";
            // 
            // alphaMap2Import
            // 
            this.alphaMap2Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.alphaMap2Import.Image = ((System.Drawing.Image)(resources.GetObject("alphaMap2Import.Image")));
            this.alphaMap2Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.alphaMap2Import.Name = "alphaMap2Import";
            this.alphaMap2Import.Size = new System.Drawing.Size(23, 22);
            this.alphaMap2Import.Text = "Import";
            this.alphaMap2Import.Click += new System.EventHandler(this.alphaMap2Import_Click);
            // 
            // alphaMap2Export
            // 
            this.alphaMap2Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.alphaMap2Export.Image = ((System.Drawing.Image)(resources.GetObject("alphaMap2Export.Image")));
            this.alphaMap2Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.alphaMap2Export.Name = "alphaMap2Export";
            this.alphaMap2Export.Size = new System.Drawing.Size(23, 22);
            this.alphaMap2Export.Text = "Export";
            this.alphaMap2Export.Click += new System.EventHandler(this.alphaMap2Export_Click);
            // 
            // alphaMap2Preview
            // 
            this.alphaMap2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.alphaMap2Preview.BackColor = System.Drawing.Color.Black;
            this.alphaMap2Preview.Location = new System.Drawing.Point(6, 44);
            this.alphaMap2Preview.Name = "alphaMap2Preview";
            this.alphaMap2Preview.Size = new System.Drawing.Size(284, 284);
            this.alphaMap2Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.alphaMap2Preview.TabIndex = 1;
            this.alphaMap2Preview.TabStop = false;
            this.alphaMap2Preview.Click += new System.EventHandler(this.alphaMap2Preview_Click);
            // 
            // alphaMap3Group
            // 
            this.alphaMap3Group.Controls.Add(this.alphaMap3Toolbar);
            this.alphaMap3Group.Controls.Add(this.alphaMap3Preview);
            this.alphaMap3Group.Location = new System.Drawing.Point(607, 343);
            this.alphaMap3Group.Name = "alphaMap3Group";
            this.alphaMap3Group.Size = new System.Drawing.Size(296, 334);
            this.alphaMap3Group.TabIndex = 10;
            this.alphaMap3Group.TabStop = false;
            this.alphaMap3Group.Text = "Alpha Map (Layer 3)";
            // 
            // alphaMap3Toolbar
            // 
            this.alphaMap3Toolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.alphaMap3Toolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alphaMap3Import,
            this.alphaMap3Export});
            this.alphaMap3Toolbar.Location = new System.Drawing.Point(3, 16);
            this.alphaMap3Toolbar.Name = "alphaMap3Toolbar";
            this.alphaMap3Toolbar.Size = new System.Drawing.Size(290, 25);
            this.alphaMap3Toolbar.TabIndex = 2;
            this.alphaMap3Toolbar.Text = "toolStrip2";
            // 
            // alphaMap3Import
            // 
            this.alphaMap3Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.alphaMap3Import.Image = ((System.Drawing.Image)(resources.GetObject("alphaMap3Import.Image")));
            this.alphaMap3Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.alphaMap3Import.Name = "alphaMap3Import";
            this.alphaMap3Import.Size = new System.Drawing.Size(23, 22);
            this.alphaMap3Import.Text = "Import";
            this.alphaMap3Import.Click += new System.EventHandler(this.alphaMap3Import_Click);
            // 
            // alphaMap3Export
            // 
            this.alphaMap3Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.alphaMap3Export.Image = ((System.Drawing.Image)(resources.GetObject("alphaMap3Export.Image")));
            this.alphaMap3Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.alphaMap3Export.Name = "alphaMap3Export";
            this.alphaMap3Export.Size = new System.Drawing.Size(23, 22);
            this.alphaMap3Export.Text = "Export";
            this.alphaMap3Export.Click += new System.EventHandler(this.alphaMap3Export_Click);
            // 
            // alphaMap3Preview
            // 
            this.alphaMap3Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.alphaMap3Preview.BackColor = System.Drawing.Color.Black;
            this.alphaMap3Preview.Location = new System.Drawing.Point(6, 44);
            this.alphaMap3Preview.Name = "alphaMap3Preview";
            this.alphaMap3Preview.Size = new System.Drawing.Size(284, 284);
            this.alphaMap3Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.alphaMap3Preview.TabIndex = 1;
            this.alphaMap3Preview.TabStop = false;
            this.alphaMap3Preview.Click += new System.EventHandler(this.alphaMap3Preview_Click);
            // 
            // flowLayout
            // 
            this.flowLayout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayout.AutoScroll = true;
            this.flowLayout.Controls.Add(this.heightMapGroup);
            this.flowLayout.Controls.Add(this.colorMapGroup);
            this.flowLayout.Controls.Add(this.normalMapGroup);
            this.flowLayout.Controls.Add(this.cellMapGroup);
            this.flowLayout.Controls.Add(this.flatnessMapGroup);
            this.flowLayout.Controls.Add(this.alphaMap1Group);
            this.flowLayout.Controls.Add(this.alphaMap2Group);
            this.flowLayout.Controls.Add(this.alphaMap3Group);
            this.flowLayout.Controls.Add(this.tileMapGroup);
            this.flowLayout.Controls.Add(this.rotationMapGroup);
            this.flowLayout.Controls.Add(this.flipMapGroup);
            this.flowLayout.Controls.Add(this.scaleMapGroup);
            this.flowLayout.Controls.Add(this.uvModeMapGroup);
            this.flowLayout.Enabled = false;
            this.flowLayout.Location = new System.Drawing.Point(12, 52);
            this.flowLayout.Name = "flowLayout";
            this.flowLayout.Size = new System.Drawing.Size(1526, 680);
            this.flowLayout.TabIndex = 11;
            // 
            // tileMapGroup
            // 
            this.tileMapGroup.Controls.Add(this.tileMap3Preview);
            this.tileMapGroup.Controls.Add(this.tileMap2Preview);
            this.tileMapGroup.Controls.Add(this.tileMap1Preview);
            this.tileMapGroup.Controls.Add(this.tileMapToolbar);
            this.tileMapGroup.Controls.Add(this.tileMap0Preview);
            this.tileMapGroup.Location = new System.Drawing.Point(909, 343);
            this.tileMapGroup.Name = "tileMapGroup";
            this.tileMapGroup.Size = new System.Drawing.Size(296, 334);
            this.tileMapGroup.TabIndex = 11;
            this.tileMapGroup.TabStop = false;
            this.tileMapGroup.Text = "Tile Map";
            // 
            // tileMap3Preview
            // 
            this.tileMap3Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileMap3Preview.BackColor = System.Drawing.Color.Black;
            this.tileMap3Preview.Location = new System.Drawing.Point(148, 186);
            this.tileMap3Preview.Name = "tileMap3Preview";
            this.tileMap3Preview.Size = new System.Drawing.Size(142, 142);
            this.tileMap3Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileMap3Preview.TabIndex = 5;
            this.tileMap3Preview.TabStop = false;
            this.tileMap3Preview.Click += new System.EventHandler(this.tileMap3Preview_Click);
            // 
            // tileMap2Preview
            // 
            this.tileMap2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileMap2Preview.BackColor = System.Drawing.Color.Black;
            this.tileMap2Preview.Location = new System.Drawing.Point(6, 186);
            this.tileMap2Preview.Name = "tileMap2Preview";
            this.tileMap2Preview.Size = new System.Drawing.Size(142, 142);
            this.tileMap2Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileMap2Preview.TabIndex = 4;
            this.tileMap2Preview.TabStop = false;
            this.tileMap2Preview.Click += new System.EventHandler(this.tileMap2Preview_Click);
            // 
            // tileMap1Preview
            // 
            this.tileMap1Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileMap1Preview.BackColor = System.Drawing.Color.Black;
            this.tileMap1Preview.Location = new System.Drawing.Point(148, 44);
            this.tileMap1Preview.Name = "tileMap1Preview";
            this.tileMap1Preview.Size = new System.Drawing.Size(142, 142);
            this.tileMap1Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileMap1Preview.TabIndex = 3;
            this.tileMap1Preview.TabStop = false;
            this.tileMap1Preview.Click += new System.EventHandler(this.tileMap1Preview_Click);
            // 
            // tileMapToolbar
            // 
            this.tileMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tileMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tileMap0Import,
            this.tileMap0Export,
            this.tileMapSeparator1,
            this.tileMap1Import,
            this.tileMap1Export,
            this.tileMapSeparator2,
            this.tileMap2Import,
            this.tileMap2Export,
            this.tileMapSeparator3,
            this.tileMap3Import,
            this.tileMap3Export});
            this.tileMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.tileMapToolbar.Name = "tileMapToolbar";
            this.tileMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.tileMapToolbar.TabIndex = 2;
            this.tileMapToolbar.Text = "toolStrip2";
            // 
            // tileMap0Import
            // 
            this.tileMap0Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap0Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_0;
            this.tileMap0Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap0Import.Name = "tileMap0Import";
            this.tileMap0Import.Size = new System.Drawing.Size(23, 22);
            this.tileMap0Import.Text = "Import Layer 0";
            this.tileMap0Import.Click += new System.EventHandler(this.tileMap0Import_Click);
            // 
            // tileMap0Export
            // 
            this.tileMap0Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap0Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_0;
            this.tileMap0Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap0Export.Name = "tileMap0Export";
            this.tileMap0Export.Size = new System.Drawing.Size(23, 22);
            this.tileMap0Export.Text = "Export Layer 0";
            this.tileMap0Export.Click += new System.EventHandler(this.tileMap0Export_Click);
            // 
            // tileMapSeparator1
            // 
            this.tileMapSeparator1.Name = "tileMapSeparator1";
            this.tileMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tileMap1Import
            // 
            this.tileMap1Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap1Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_1;
            this.tileMap1Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap1Import.Name = "tileMap1Import";
            this.tileMap1Import.Size = new System.Drawing.Size(23, 22);
            this.tileMap1Import.Text = "Import Layer 1";
            this.tileMap1Import.Click += new System.EventHandler(this.tileMap1Import_Click);
            // 
            // tileMap1Export
            // 
            this.tileMap1Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap1Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_1;
            this.tileMap1Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap1Export.Name = "tileMap1Export";
            this.tileMap1Export.Size = new System.Drawing.Size(23, 22);
            this.tileMap1Export.Text = "Export Layer 1";
            this.tileMap1Export.Click += new System.EventHandler(this.tileMap1Export_Click);
            // 
            // tileMapSeparator2
            // 
            this.tileMapSeparator2.Name = "tileMapSeparator2";
            this.tileMapSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tileMap2Import
            // 
            this.tileMap2Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap2Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_2;
            this.tileMap2Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap2Import.Name = "tileMap2Import";
            this.tileMap2Import.Size = new System.Drawing.Size(23, 22);
            this.tileMap2Import.Text = "Import Layer 2";
            this.tileMap2Import.Click += new System.EventHandler(this.tileMap2Import_Click);
            // 
            // tileMap2Export
            // 
            this.tileMap2Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap2Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_2;
            this.tileMap2Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap2Export.Name = "tileMap2Export";
            this.tileMap2Export.Size = new System.Drawing.Size(23, 22);
            this.tileMap2Export.Text = "Export Layer 2";
            this.tileMap2Export.Click += new System.EventHandler(this.tileMap2Export_Click);
            // 
            // tileMapSeparator3
            // 
            this.tileMapSeparator3.Name = "tileMapSeparator3";
            this.tileMapSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // tileMap3Import
            // 
            this.tileMap3Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap3Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_3;
            this.tileMap3Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap3Import.Name = "tileMap3Import";
            this.tileMap3Import.Size = new System.Drawing.Size(23, 22);
            this.tileMap3Import.Text = "Import Layer 3";
            this.tileMap3Import.Click += new System.EventHandler(this.tileMap3Import_Click);
            // 
            // tileMap3Export
            // 
            this.tileMap3Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tileMap3Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_3;
            this.tileMap3Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tileMap3Export.Name = "tileMap3Export";
            this.tileMap3Export.Size = new System.Drawing.Size(23, 22);
            this.tileMap3Export.Text = "Export Layer 3";
            this.tileMap3Export.Click += new System.EventHandler(this.tileMap3Export_Click);
            // 
            // tileMap0Preview
            // 
            this.tileMap0Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileMap0Preview.BackColor = System.Drawing.Color.Black;
            this.tileMap0Preview.Location = new System.Drawing.Point(6, 44);
            this.tileMap0Preview.Name = "tileMap0Preview";
            this.tileMap0Preview.Size = new System.Drawing.Size(142, 142);
            this.tileMap0Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileMap0Preview.TabIndex = 1;
            this.tileMap0Preview.TabStop = false;
            this.tileMap0Preview.Click += new System.EventHandler(this.tileMap0Preview_Click);
            // 
            // rotationMapGroup
            // 
            this.rotationMapGroup.Controls.Add(this.rotationMap3Preview);
            this.rotationMapGroup.Controls.Add(this.rotationMap2Preview);
            this.rotationMapGroup.Controls.Add(this.rotationMap1Preview);
            this.rotationMapGroup.Controls.Add(this.rotationMapToolbar);
            this.rotationMapGroup.Controls.Add(this.rotationMap0Preview);
            this.rotationMapGroup.Location = new System.Drawing.Point(1211, 343);
            this.rotationMapGroup.Name = "rotationMapGroup";
            this.rotationMapGroup.Size = new System.Drawing.Size(296, 334);
            this.rotationMapGroup.TabIndex = 13;
            this.rotationMapGroup.TabStop = false;
            this.rotationMapGroup.Text = "Rotation Map";
            // 
            // rotationMap3Preview
            // 
            this.rotationMap3Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rotationMap3Preview.BackColor = System.Drawing.Color.Black;
            this.rotationMap3Preview.Location = new System.Drawing.Point(148, 186);
            this.rotationMap3Preview.Name = "rotationMap3Preview";
            this.rotationMap3Preview.Size = new System.Drawing.Size(142, 142);
            this.rotationMap3Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rotationMap3Preview.TabIndex = 5;
            this.rotationMap3Preview.TabStop = false;
            this.rotationMap3Preview.Click += new System.EventHandler(this.rotationMap3Preview_Click);
            // 
            // rotationMap2Preview
            // 
            this.rotationMap2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rotationMap2Preview.BackColor = System.Drawing.Color.Black;
            this.rotationMap2Preview.Location = new System.Drawing.Point(6, 186);
            this.rotationMap2Preview.Name = "rotationMap2Preview";
            this.rotationMap2Preview.Size = new System.Drawing.Size(142, 142);
            this.rotationMap2Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rotationMap2Preview.TabIndex = 4;
            this.rotationMap2Preview.TabStop = false;
            this.rotationMap2Preview.Click += new System.EventHandler(this.rotationMap2Preview_Click);
            // 
            // rotationMap1Preview
            // 
            this.rotationMap1Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rotationMap1Preview.BackColor = System.Drawing.Color.Black;
            this.rotationMap1Preview.Location = new System.Drawing.Point(148, 44);
            this.rotationMap1Preview.Name = "rotationMap1Preview";
            this.rotationMap1Preview.Size = new System.Drawing.Size(142, 142);
            this.rotationMap1Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rotationMap1Preview.TabIndex = 3;
            this.rotationMap1Preview.TabStop = false;
            this.rotationMap1Preview.Click += new System.EventHandler(this.rotationMap1Preview_Click);
            // 
            // rotationMapToolbar
            // 
            this.rotationMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.rotationMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rotationMap0Import,
            this.rotationMap0Export,
            this.rotationMapSeparator1,
            this.rotationMap1Import,
            this.rotationMap1Export,
            this.rotationMapSeparator2,
            this.rotationMap2Import,
            this.rotationMap2Export,
            this.rotationMapSeparator3,
            this.rotationMap3Import,
            this.rotationMap3Export});
            this.rotationMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.rotationMapToolbar.Name = "rotationMapToolbar";
            this.rotationMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.rotationMapToolbar.TabIndex = 2;
            this.rotationMapToolbar.Text = "toolStrip2";
            // 
            // rotationMap0Import
            // 
            this.rotationMap0Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap0Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_0;
            this.rotationMap0Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap0Import.Name = "rotationMap0Import";
            this.rotationMap0Import.Size = new System.Drawing.Size(23, 22);
            this.rotationMap0Import.Text = "Import Layer 0";
            this.rotationMap0Import.Click += new System.EventHandler(this.rotationMap0Import_Click);
            // 
            // rotationMap0Export
            // 
            this.rotationMap0Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap0Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_0;
            this.rotationMap0Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap0Export.Name = "rotationMap0Export";
            this.rotationMap0Export.Size = new System.Drawing.Size(23, 22);
            this.rotationMap0Export.Text = "Export Layer 0";
            this.rotationMap0Export.Click += new System.EventHandler(this.rotationMap0Export_Click);
            // 
            // rotationMapSeparator1
            // 
            this.rotationMapSeparator1.Name = "rotationMapSeparator1";
            this.rotationMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // rotationMap1Import
            // 
            this.rotationMap1Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap1Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_1;
            this.rotationMap1Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap1Import.Name = "rotationMap1Import";
            this.rotationMap1Import.Size = new System.Drawing.Size(23, 22);
            this.rotationMap1Import.Text = "Import Layer 1";
            this.rotationMap1Import.Click += new System.EventHandler(this.rotationMap1Import_Click);
            // 
            // rotationMap1Export
            // 
            this.rotationMap1Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap1Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_1;
            this.rotationMap1Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap1Export.Name = "rotationMap1Export";
            this.rotationMap1Export.Size = new System.Drawing.Size(23, 22);
            this.rotationMap1Export.Text = "Export Layer 1";
            this.rotationMap1Export.Click += new System.EventHandler(this.rotationMap1Export_Click);
            // 
            // rotationMapSeparator2
            // 
            this.rotationMapSeparator2.Name = "rotationMapSeparator2";
            this.rotationMapSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // rotationMap2Import
            // 
            this.rotationMap2Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap2Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_2;
            this.rotationMap2Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap2Import.Name = "rotationMap2Import";
            this.rotationMap2Import.Size = new System.Drawing.Size(23, 22);
            this.rotationMap2Import.Text = "Import Layer 2";
            this.rotationMap2Import.Click += new System.EventHandler(this.rotationMap2Import_Click);
            // 
            // rotationMap2Export
            // 
            this.rotationMap2Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap2Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_2;
            this.rotationMap2Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap2Export.Name = "rotationMap2Export";
            this.rotationMap2Export.Size = new System.Drawing.Size(23, 22);
            this.rotationMap2Export.Text = "Export Layer 2";
            this.rotationMap2Export.Click += new System.EventHandler(this.rotationMap2Export_Click);
            // 
            // rotationMapSeparator3
            // 
            this.rotationMapSeparator3.Name = "rotationMapSeparator3";
            this.rotationMapSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // rotationMap3Import
            // 
            this.rotationMap3Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap3Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_3;
            this.rotationMap3Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap3Import.Name = "rotationMap3Import";
            this.rotationMap3Import.Size = new System.Drawing.Size(23, 22);
            this.rotationMap3Import.Text = "Import Layer 3";
            this.rotationMap3Import.Click += new System.EventHandler(this.rotationMap3Import_Click);
            // 
            // rotationMap3Export
            // 
            this.rotationMap3Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotationMap3Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_3;
            this.rotationMap3Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotationMap3Export.Name = "rotationMap3Export";
            this.rotationMap3Export.Size = new System.Drawing.Size(23, 22);
            this.rotationMap3Export.Text = "Export Layer 3";
            this.rotationMap3Export.Click += new System.EventHandler(this.rotationMap3Export_Click);
            // 
            // rotationMap0Preview
            // 
            this.rotationMap0Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rotationMap0Preview.BackColor = System.Drawing.Color.Black;
            this.rotationMap0Preview.Location = new System.Drawing.Point(6, 44);
            this.rotationMap0Preview.Name = "rotationMap0Preview";
            this.rotationMap0Preview.Size = new System.Drawing.Size(142, 142);
            this.rotationMap0Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rotationMap0Preview.TabIndex = 1;
            this.rotationMap0Preview.TabStop = false;
            this.rotationMap0Preview.Click += new System.EventHandler(this.rotationMap0Preview_Click);
            // 
            // flipMapGroup
            // 
            this.flipMapGroup.Controls.Add(this.flipMap3Preview);
            this.flipMapGroup.Controls.Add(this.flipMap2Preview);
            this.flipMapGroup.Controls.Add(this.flipMap1Preview);
            this.flipMapGroup.Controls.Add(this.flipMapToolbar);
            this.flipMapGroup.Controls.Add(this.flipMap0Preview);
            this.flipMapGroup.Location = new System.Drawing.Point(1211, 683);
            this.flipMapGroup.Name = "flipMapGroup";
            this.flipMapGroup.Size = new System.Drawing.Size(296, 334);
            this.flipMapGroup.TabIndex = 14;
            this.flipMapGroup.TabStop = false;
            this.flipMapGroup.Text = "Flip Map";
            // 
            // flipMap3Preview
            // 
            this.flipMap3Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flipMap3Preview.BackColor = System.Drawing.Color.Black;
            this.flipMap3Preview.Location = new System.Drawing.Point(148, 186);
            this.flipMap3Preview.Name = "flipMap3Preview";
            this.flipMap3Preview.Size = new System.Drawing.Size(142, 142);
            this.flipMap3Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flipMap3Preview.TabIndex = 5;
            this.flipMap3Preview.TabStop = false;
            this.flipMap3Preview.Click += new System.EventHandler(this.flipMap3Preview_Click);
            // 
            // flipMap2Preview
            // 
            this.flipMap2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flipMap2Preview.BackColor = System.Drawing.Color.Black;
            this.flipMap2Preview.Location = new System.Drawing.Point(6, 186);
            this.flipMap2Preview.Name = "flipMap2Preview";
            this.flipMap2Preview.Size = new System.Drawing.Size(142, 142);
            this.flipMap2Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flipMap2Preview.TabIndex = 4;
            this.flipMap2Preview.TabStop = false;
            this.flipMap2Preview.Click += new System.EventHandler(this.flipMap2Preview_Click);
            // 
            // flipMap1Preview
            // 
            this.flipMap1Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flipMap1Preview.BackColor = System.Drawing.Color.Black;
            this.flipMap1Preview.Location = new System.Drawing.Point(148, 44);
            this.flipMap1Preview.Name = "flipMap1Preview";
            this.flipMap1Preview.Size = new System.Drawing.Size(142, 142);
            this.flipMap1Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flipMap1Preview.TabIndex = 3;
            this.flipMap1Preview.TabStop = false;
            this.flipMap1Preview.Click += new System.EventHandler(this.flipMap1Preview_Click);
            // 
            // flipMapToolbar
            // 
            this.flipMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.flipMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.flipMap0Import,
            this.flipMap0Export,
            this.flipMapSeparator1,
            this.flipMap1Import,
            this.flipMap1Export,
            this.flipMapSeparator2,
            this.flipMap2Import,
            this.flipMap2Export,
            this.flipMapSeparator3,
            this.flipMap3Import,
            this.flipMap3Export});
            this.flipMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.flipMapToolbar.Name = "flipMapToolbar";
            this.flipMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.flipMapToolbar.TabIndex = 2;
            this.flipMapToolbar.Text = "toolStripFlip";
            // 
            // flipMap0Import
            // 
            this.flipMap0Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap0Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_0;
            this.flipMap0Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap0Import.Name = "flipMap0Import";
            this.flipMap0Import.Size = new System.Drawing.Size(23, 22);
            this.flipMap0Import.Text = "Import Layer 0";
            this.flipMap0Import.Click += new System.EventHandler(this.flipMap0Import_Click);
            // 
            // flipMap0Export
            // 
            this.flipMap0Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap0Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_0;
            this.flipMap0Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap0Export.Name = "flipMap0Export";
            this.flipMap0Export.Size = new System.Drawing.Size(23, 22);
            this.flipMap0Export.Text = "Export Layer 0";
            this.flipMap0Export.Click += new System.EventHandler(this.flipMap0Export_Click);
            // 
            // flipMapSeparator1
            // 
            this.flipMapSeparator1.Name = "flipMapSeparator1";
            this.flipMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // flipMap1Import
            // 
            this.flipMap1Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap1Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_1;
            this.flipMap1Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap1Import.Name = "flipMap1Import";
            this.flipMap1Import.Size = new System.Drawing.Size(23, 22);
            this.flipMap1Import.Text = "Import Layer 1";
            this.flipMap1Import.Click += new System.EventHandler(this.flipMap1Import_Click);
            // 
            // flipMap1Export
            // 
            this.flipMap1Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap1Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_1;
            this.flipMap1Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap1Export.Name = "flipMap1Export";
            this.flipMap1Export.Size = new System.Drawing.Size(23, 22);
            this.flipMap1Export.Text = "Export Layer 1";
            this.flipMap1Export.Click += new System.EventHandler(this.flipMap1Export_Click);
            // 
            // flipMapSeparator2
            // 
            this.flipMapSeparator2.Name = "flipMapSeparator2";
            this.flipMapSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // flipMap2Import
            // 
            this.flipMap2Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap2Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_2;
            this.flipMap2Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap2Import.Name = "flipMap2Import";
            this.flipMap2Import.Size = new System.Drawing.Size(23, 22);
            this.flipMap2Import.Text = "Import Layer 2";
            this.flipMap2Import.Click += new System.EventHandler(this.flipMap2Import_Click);
            // 
            // flipMap2Export
            // 
            this.flipMap2Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap2Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_2;
            this.flipMap2Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap2Export.Name = "flipMap2Export";
            this.flipMap2Export.Size = new System.Drawing.Size(23, 22);
            this.flipMap2Export.Text = "Export Layer 2";
            this.flipMap2Export.Click += new System.EventHandler(this.flipMap2Export_Click);
            // 
            // flipMapSeparator3
            // 
            this.flipMapSeparator3.Name = "flipMapSeparator3";
            this.flipMapSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // flipMap3Import
            // 
            this.flipMap3Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap3Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_3;
            this.flipMap3Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap3Import.Name = "flipMap3Import";
            this.flipMap3Import.Size = new System.Drawing.Size(23, 22);
            this.flipMap3Import.Text = "Import Layer 3";
            this.flipMap3Import.Click += new System.EventHandler(this.flipMap3Import_Click);
            // 
            // flipMap3Export
            // 
            this.flipMap3Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.flipMap3Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_3;
            this.flipMap3Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.flipMap3Export.Name = "flipMap3Export";
            this.flipMap3Export.Size = new System.Drawing.Size(23, 22);
            this.flipMap3Export.Text = "Export Layer 3";
            this.flipMap3Export.Click += new System.EventHandler(this.flipMap3Export_Click);
            // 
            // flipMap0Preview
            // 
            this.flipMap0Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flipMap0Preview.BackColor = System.Drawing.Color.Black;
            this.flipMap0Preview.Location = new System.Drawing.Point(6, 44);
            this.flipMap0Preview.Name = "flipMap0Preview";
            this.flipMap0Preview.Size = new System.Drawing.Size(142, 142);
            this.flipMap0Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flipMap0Preview.TabIndex = 1;
            this.flipMap0Preview.TabStop = false;
            this.flipMap0Preview.Click += new System.EventHandler(this.flipMap0Preview_Click);
            // 
            // scaleMapGroup
            // 
            this.scaleMapGroup.Controls.Add(this.scaleMap3Preview);
            this.scaleMapGroup.Controls.Add(this.scaleMap2Preview);
            this.scaleMapGroup.Controls.Add(this.scaleMap1Preview);
            this.scaleMapGroup.Controls.Add(this.scaleMapToolbar);
            this.scaleMapGroup.Controls.Add(this.scaleMap0Preview);
            this.scaleMapGroup.Location = new System.Drawing.Point(1211, 1023);
            this.scaleMapGroup.Name = "scaleMapGroup";
            this.scaleMapGroup.Size = new System.Drawing.Size(296, 334);
            this.scaleMapGroup.TabIndex = 15;
            this.scaleMapGroup.TabStop = false;
            this.scaleMapGroup.Text = "Scale Map";
            // 
            // scaleMap3Preview
            // 
            this.scaleMap3Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.scaleMap3Preview.BackColor = System.Drawing.Color.Black;
            this.scaleMap3Preview.Location = new System.Drawing.Point(148, 186);
            this.scaleMap3Preview.Name = "scaleMap3Preview";
            this.scaleMap3Preview.Size = new System.Drawing.Size(142, 142);
            this.scaleMap3Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.scaleMap3Preview.TabIndex = 5;
            this.scaleMap3Preview.TabStop = false;
            this.scaleMap3Preview.Click += new System.EventHandler(this.scaleMap3Preview_Click);
            // 
            // scaleMap2Preview
            // 
            this.scaleMap2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.scaleMap2Preview.BackColor = System.Drawing.Color.Black;
            this.scaleMap2Preview.Location = new System.Drawing.Point(6, 186);
            this.scaleMap2Preview.Name = "scaleMap2Preview";
            this.scaleMap2Preview.Size = new System.Drawing.Size(142, 142);
            this.scaleMap2Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.scaleMap2Preview.TabIndex = 4;
            this.scaleMap2Preview.TabStop = false;
            this.scaleMap2Preview.Click += new System.EventHandler(this.scaleMap2Preview_Click);
            // 
            // scaleMap1Preview
            // 
            this.scaleMap1Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.scaleMap1Preview.BackColor = System.Drawing.Color.Black;
            this.scaleMap1Preview.Location = new System.Drawing.Point(148, 44);
            this.scaleMap1Preview.Name = "scaleMap1Preview";
            this.scaleMap1Preview.Size = new System.Drawing.Size(142, 142);
            this.scaleMap1Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.scaleMap1Preview.TabIndex = 3;
            this.scaleMap1Preview.TabStop = false;
            this.scaleMap1Preview.Click += new System.EventHandler(this.scaleMap1Preview_Click);
            // 
            // scaleMapToolbar
            // 
            this.scaleMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.scaleMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scaleMap0Import,
            this.scaleMap0Export,
            this.scaleMapSeparator1,
            this.scaleMap1Import,
            this.scaleMap1Export,
            this.scaleMapSeparator2,
            this.scaleMap2Import,
            this.scaleMap2Export,
            this.scaleMapSeparator3,
            this.scaleMap3Import,
            this.scaleMap3Export});
            this.scaleMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.scaleMapToolbar.Name = "scaleMapToolbar";
            this.scaleMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.scaleMapToolbar.TabIndex = 2;
            this.scaleMapToolbar.Text = "toolStripScale";
            // 
            // scaleMap0Import
            // 
            this.scaleMap0Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap0Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_0;
            this.scaleMap0Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap0Import.Name = "scaleMap0Import";
            this.scaleMap0Import.Size = new System.Drawing.Size(23, 22);
            this.scaleMap0Import.Text = "Import Layer 0";
            this.scaleMap0Import.Click += new System.EventHandler(this.scaleMap0Import_Click);
            // 
            // scaleMap0Export
            // 
            this.scaleMap0Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap0Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_0;
            this.scaleMap0Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap0Export.Name = "scaleMap0Export";
            this.scaleMap0Export.Size = new System.Drawing.Size(23, 22);
            this.scaleMap0Export.Text = "Export Layer 0";
            this.scaleMap0Export.Click += new System.EventHandler(this.scaleMap0Export_Click);
            // 
            // scaleMapSeparator1
            // 
            this.scaleMapSeparator1.Name = "scaleMapSeparator1";
            this.scaleMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // scaleMap1Import
            // 
            this.scaleMap1Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap1Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_1;
            this.scaleMap1Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap1Import.Name = "scaleMap1Import";
            this.scaleMap1Import.Size = new System.Drawing.Size(23, 22);
            this.scaleMap1Import.Text = "Import Layer 1";
            this.scaleMap1Import.Click += new System.EventHandler(this.scaleMap1Import_Click);
            // 
            // scaleMap1Export
            // 
            this.scaleMap1Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap1Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_1;
            this.scaleMap1Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap1Export.Name = "scaleMap1Export";
            this.scaleMap1Export.Size = new System.Drawing.Size(23, 22);
            this.scaleMap1Export.Text = "Export Layer 1";
            this.scaleMap1Export.Click += new System.EventHandler(this.scaleMap1Export_Click);
            // 
            // scaleMapSeparator2
            // 
            this.scaleMapSeparator2.Name = "scaleMapSeparator2";
            this.scaleMapSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // scaleMap2Import
            // 
            this.scaleMap2Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap2Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_2;
            this.scaleMap2Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap2Import.Name = "scaleMap2Import";
            this.scaleMap2Import.Size = new System.Drawing.Size(23, 22);
            this.scaleMap2Import.Text = "Import Layer 2";
            this.scaleMap2Import.Click += new System.EventHandler(this.scaleMap2Import_Click);
            // 
            // scaleMap2Export
            // 
            this.scaleMap2Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap2Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_2;
            this.scaleMap2Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap2Export.Name = "scaleMap2Export";
            this.scaleMap2Export.Size = new System.Drawing.Size(23, 22);
            this.scaleMap2Export.Text = "Export Layer 2";
            this.scaleMap2Export.Click += new System.EventHandler(this.scaleMap2Export_Click);
            // 
            // scaleMapSeparator3
            // 
            this.scaleMapSeparator3.Name = "scaleMapSeparator3";
            this.scaleMapSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // scaleMap3Import
            // 
            this.scaleMap3Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap3Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_3;
            this.scaleMap3Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap3Import.Name = "scaleMap3Import";
            this.scaleMap3Import.Size = new System.Drawing.Size(23, 22);
            this.scaleMap3Import.Text = "Import Layer 3";
            this.scaleMap3Import.Click += new System.EventHandler(this.scaleMap3Import_Click);
            // 
            // scaleMap3Export
            // 
            this.scaleMap3Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleMap3Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_3;
            this.scaleMap3Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleMap3Export.Name = "scaleMap3Export";
            this.scaleMap3Export.Size = new System.Drawing.Size(23, 22);
            this.scaleMap3Export.Text = "Export Layer 3";
            this.scaleMap3Export.Click += new System.EventHandler(this.scaleMap3Export_Click);
            // 
            // scaleMap0Preview
            // 
            this.scaleMap0Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.scaleMap0Preview.BackColor = System.Drawing.Color.Black;
            this.scaleMap0Preview.Location = new System.Drawing.Point(6, 44);
            this.scaleMap0Preview.Name = "scaleMap0Preview";
            this.scaleMap0Preview.Size = new System.Drawing.Size(142, 142);
            this.scaleMap0Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.scaleMap0Preview.TabIndex = 1;
            this.scaleMap0Preview.TabStop = false;
            this.scaleMap0Preview.Click += new System.EventHandler(this.scaleMap0Preview_Click);
            // 
            // uvModeMapGroup
            // 
            this.uvModeMapGroup.Controls.Add(this.uvModeMap3Preview);
            this.uvModeMapGroup.Controls.Add(this.uvModeMap2Preview);
            this.uvModeMapGroup.Controls.Add(this.uvModeMap1Preview);
            this.uvModeMapGroup.Controls.Add(this.uvModeMapToolbar);
            this.uvModeMapGroup.Controls.Add(this.uvModeMap0Preview);
            this.uvModeMapGroup.Location = new System.Drawing.Point(1211, 1363);
            this.uvModeMapGroup.Name = "uvModeMapGroup";
            this.uvModeMapGroup.Size = new System.Drawing.Size(296, 334);
            this.uvModeMapGroup.TabIndex = 16;
            this.uvModeMapGroup.TabStop = false;
            this.uvModeMapGroup.Text = "UV Mode Map";
            // 
            // uvModeMap3Preview
            // 
            this.uvModeMap3Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uvModeMap3Preview.BackColor = System.Drawing.Color.Black;
            this.uvModeMap3Preview.Location = new System.Drawing.Point(148, 186);
            this.uvModeMap3Preview.Name = "uvModeMap3Preview";
            this.uvModeMap3Preview.Size = new System.Drawing.Size(142, 142);
            this.uvModeMap3Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uvModeMap3Preview.TabIndex = 5;
            this.uvModeMap3Preview.TabStop = false;
            this.uvModeMap3Preview.Click += new System.EventHandler(this.uvModeMap3Preview_Click);
            // 
            // uvModeMap2Preview
            // 
            this.uvModeMap2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uvModeMap2Preview.BackColor = System.Drawing.Color.Black;
            this.uvModeMap2Preview.Location = new System.Drawing.Point(6, 186);
            this.uvModeMap2Preview.Name = "uvModeMap2Preview";
            this.uvModeMap2Preview.Size = new System.Drawing.Size(142, 142);
            this.uvModeMap2Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uvModeMap2Preview.TabIndex = 4;
            this.uvModeMap2Preview.TabStop = false;
            this.uvModeMap2Preview.Click += new System.EventHandler(this.uvModeMap2Preview_Click);
            // 
            // uvModeMap1Preview
            // 
            this.uvModeMap1Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uvModeMap1Preview.BackColor = System.Drawing.Color.Black;
            this.uvModeMap1Preview.Location = new System.Drawing.Point(148, 44);
            this.uvModeMap1Preview.Name = "uvModeMap1Preview";
            this.uvModeMap1Preview.Size = new System.Drawing.Size(142, 142);
            this.uvModeMap1Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uvModeMap1Preview.TabIndex = 3;
            this.uvModeMap1Preview.TabStop = false;
            this.uvModeMap1Preview.Click += new System.EventHandler(this.uvModeMap1Preview_Click);
            // 
            // uvModeMapToolbar
            // 
            this.uvModeMapToolbar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.uvModeMapToolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uvModeMap0Import,
            this.uvModeMap0Export,
            this.uvModeMapSeparator1,
            this.uvModeMap1Import,
            this.uvModeMap1Export,
            this.uvModeMapSeparator2,
            this.uvModeMap2Import,
            this.uvModeMap2Export,
            this.uvModeMapSeparator3,
            this.uvModeMap3Import,
            this.uvModeMap3Export});
            this.uvModeMapToolbar.Location = new System.Drawing.Point(3, 16);
            this.uvModeMapToolbar.Name = "uvModeMapToolbar";
            this.uvModeMapToolbar.Size = new System.Drawing.Size(290, 25);
            this.uvModeMapToolbar.TabIndex = 2;
            this.uvModeMapToolbar.Text = "toolStripUVMode";
            // 
            // uvModeMap0Import
            // 
            this.uvModeMap0Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap0Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_0;
            this.uvModeMap0Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap0Import.Name = "uvModeMap0Import";
            this.uvModeMap0Import.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap0Import.Text = "Import Layer 0";
            this.uvModeMap0Import.Click += new System.EventHandler(this.uvModeMap0Import_Click);
            // 
            // uvModeMap0Export
            // 
            this.uvModeMap0Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap0Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_0;
            this.uvModeMap0Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap0Export.Name = "uvModeMap0Export";
            this.uvModeMap0Export.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap0Export.Text = "Export Layer 0";
            this.uvModeMap0Export.Click += new System.EventHandler(this.uvModeMap0Export_Click);
            // 
            // uvModeMapSeparator1
            // 
            this.uvModeMapSeparator1.Name = "uvModeMapSeparator1";
            this.uvModeMapSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // uvModeMap1Import
            // 
            this.uvModeMap1Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap1Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_1;
            this.uvModeMap1Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap1Import.Name = "uvModeMap1Import";
            this.uvModeMap1Import.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap1Import.Text = "Import Layer 1";
            this.uvModeMap1Import.Click += new System.EventHandler(this.uvModeMap1Import_Click);
            // 
            // uvModeMap1Export
            // 
            this.uvModeMap1Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap1Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_1;
            this.uvModeMap1Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap1Export.Name = "uvModeMap1Export";
            this.uvModeMap1Export.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap1Export.Text = "Export Layer 1";
            this.uvModeMap1Export.Click += new System.EventHandler(this.uvModeMap1Export_Click);
            // 
            // uvModeMapSeparator2
            // 
            this.uvModeMapSeparator2.Name = "uvModeMapSeparator2";
            this.uvModeMapSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // uvModeMap2Import
            // 
            this.uvModeMap2Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap2Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_2;
            this.uvModeMap2Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap2Import.Name = "uvModeMap2Import";
            this.uvModeMap2Import.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap2Import.Text = "Import Layer 2";
            this.uvModeMap2Import.Click += new System.EventHandler(this.uvModeMap2Import_Click);
            // 
            // uvModeMap2Export
            // 
            this.uvModeMap2Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap2Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_2;
            this.uvModeMap2Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap2Export.Name = "uvModeMap2Export";
            this.uvModeMap2Export.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap2Export.Text = "Export Layer 2";
            this.uvModeMap2Export.Click += new System.EventHandler(this.uvModeMap2Export_Click);
            // 
            // uvModeMapSeparator3
            // 
            this.uvModeMapSeparator3.Name = "uvModeMapSeparator3";
            this.uvModeMapSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // uvModeMap3Import
            // 
            this.uvModeMap3Import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap3Import.Image = global::BZ2TerrainEditor.Properties.Resources.document_import_3;
            this.uvModeMap3Import.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap3Import.Name = "uvModeMap3Import";
            this.uvModeMap3Import.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap3Import.Text = "Import Layer 3";
            this.uvModeMap3Import.Click += new System.EventHandler(this.uvModeMap3Import_Click);
            // 
            // uvModeMap3Export
            // 
            this.uvModeMap3Export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uvModeMap3Export.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_3;
            this.uvModeMap3Export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uvModeMap3Export.Name = "uvModeMap3Export";
            this.uvModeMap3Export.Size = new System.Drawing.Size(23, 22);
            this.uvModeMap3Export.Text = "Export Layer 3";
            this.uvModeMap3Export.Click += new System.EventHandler(this.uvModeMap3Export_Click);
            // 
            // uvModeMap0Preview
            // 
            this.uvModeMap0Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uvModeMap0Preview.BackColor = System.Drawing.Color.Black;
            this.uvModeMap0Preview.Location = new System.Drawing.Point(6, 44);
            this.uvModeMap0Preview.Name = "uvModeMap0Preview";
            this.uvModeMap0Preview.Size = new System.Drawing.Size(142, 142);
            this.uvModeMap0Preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uvModeMap0Preview.TabIndex = 1;
            this.uvModeMap0Preview.TabStop = false;
            this.uvModeMap0Preview.Click += new System.EventHandler(this.uvModeMap0Preview_Click);
            // 
            // flatnessMapGroup
            // 
            this.flatnessMapGroup.Controls.Add(this.tileFlatZoneIDs);
            this.flatnessMapGroup.Controls.Add(this.tileFlatZones);
            this.flatnessMapGroup.Controls.Add(this.tileFlatnessPreview);
            this.flatnessMapGroup.Controls.Add(this.tsFlatness);
            this.flatnessMapGroup.Controls.Add(this.tileAverageHeightPreview);
            this.flatnessMapGroup.Location = new System.Drawing.Point(3, 683);
            this.flatnessMapGroup.Name = "flatnessMapGroup";
            this.flatnessMapGroup.Size = new System.Drawing.Size(296, 334);
            this.flatnessMapGroup.TabIndex = 12;
            this.flatnessMapGroup.TabStop = false;
            this.flatnessMapGroup.Text = "Flatness Map";
            // 
            // tileFlatZoneIDs
            // 
            this.tileFlatZoneIDs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileFlatZoneIDs.BackColor = System.Drawing.Color.Black;
            this.tileFlatZoneIDs.Location = new System.Drawing.Point(148, 186);
            this.tileFlatZoneIDs.Name = "tileFlatZoneIDs";
            this.tileFlatZoneIDs.Size = new System.Drawing.Size(142, 142);
            this.tileFlatZoneIDs.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileFlatZoneIDs.TabIndex = 5;
            this.tileFlatZoneIDs.TabStop = false;
            this.tileFlatZoneIDs.Click += new System.EventHandler(this.tileFlatZoneIDs_Click);
            // 
            // tileFlatZones
            // 
            this.tileFlatZones.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileFlatZones.BackColor = System.Drawing.Color.Black;
            this.tileFlatZones.Location = new System.Drawing.Point(6, 186);
            this.tileFlatZones.Name = "tileFlatZones";
            this.tileFlatZones.Size = new System.Drawing.Size(142, 142);
            this.tileFlatZones.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileFlatZones.TabIndex = 4;
            this.tileFlatZones.TabStop = false;
            this.tileFlatZones.Click += new System.EventHandler(this.tileFlatZones_Click);
            // 
            // tileFlatnessPreview
            // 
            this.tileFlatnessPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileFlatnessPreview.BackColor = System.Drawing.Color.Black;
            this.tileFlatnessPreview.Location = new System.Drawing.Point(148, 44);
            this.tileFlatnessPreview.Name = "tileFlatnessPreview";
            this.tileFlatnessPreview.Size = new System.Drawing.Size(142, 142);
            this.tileFlatnessPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileFlatnessPreview.TabIndex = 3;
            this.tileFlatnessPreview.TabStop = false;
            this.tileFlatnessPreview.Click += new System.EventHandler(this.tileFlatnessPreview_Click);
            // 
            // tsFlatness
            // 
            this.tsFlatness.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsFlatness.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton2,
            this.toolStripSeparator1,
            this.toolStripButton4,
            this.toolStripSeparator2,
            this.toolStripButton6,
            this.toolStripSeparator3,
            this.toolStripButton8,
            this.toolStripSeparator4,
            this.toolStripButton1});
            this.tsFlatness.Location = new System.Drawing.Point(3, 16);
            this.tsFlatness.Name = "tsFlatness";
            this.tsFlatness.Size = new System.Drawing.Size(290, 25);
            this.tsFlatness.TabIndex = 2;
            this.tsFlatness.Text = "toolStrip2";
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_0;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton2.Text = "Export Cluster Average Height Map";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_1;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton4.Text = "Export Cluster Flatness Map";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton6
            // 
            this.toolStripButton6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton6.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_2;
            this.toolStripButton6.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton6.Name = "toolStripButton6";
            this.toolStripButton6.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton6.Text = "Export Cluster Flat Zones Map";
            this.toolStripButton6.Click += new System.EventHandler(this.toolStripButton6_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton8
            // 
            this.toolStripButton8.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton8.Image = global::BZ2TerrainEditor.Properties.Resources.document_export_3;
            this.toolStripButton8.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton8.Name = "toolStripButton8";
            this.toolStripButton8.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton8.Text = "Export Layer 3";
            this.toolStripButton8.ToolTipText = "Export Cluster Flat Zones ID Map";
            this.toolStripButton8.Click += new System.EventHandler(this.toolStripButton8_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = global::BZ2TerrainEditor.Properties.Resources.map;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            this.toolStripButton1.ToolTipText = "Apply  Height Corrections";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tileAverageHeightPreview
            // 
            this.tileAverageHeightPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tileAverageHeightPreview.BackColor = System.Drawing.Color.Black;
            this.tileAverageHeightPreview.Location = new System.Drawing.Point(6, 44);
            this.tileAverageHeightPreview.Name = "tileAverageHeightPreview";
            this.tileAverageHeightPreview.Size = new System.Drawing.Size(142, 142);
            this.tileAverageHeightPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.tileAverageHeightPreview.TabIndex = 1;
            this.tileAverageHeightPreview.TabStop = false;
            this.tileAverageHeightPreview.Click += new System.EventHandler(this.tileAverageHeightPreview_Click);
            // 
            // Editor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1550, 744);
            this.Controls.Add(this.flowLayout);
            this.Controls.Add(this.tools);
            this.Controls.Add(this.menu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menu;
            this.MaximizeBox = false;
            this.Name = "Editor";
            this.Text = "Editor";
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.tools.ResumeLayout(false);
            this.tools.PerformLayout();
            this.heightMapGroup.ResumeLayout(false);
            this.heightMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightMapOverlay)).EndInit();
            this.heightMapToolbar.ResumeLayout(false);
            this.heightMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightMapPreview)).EndInit();
            this.colorMapGroup.ResumeLayout(false);
            this.colorMapGroup.PerformLayout();
            this.colorMapToolbar.ResumeLayout(false);
            this.colorMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colorMapPreview)).EndInit();
            this.normalMapGroup.ResumeLayout(false);
            this.normalMapGroup.PerformLayout();
            this.normalMapToolbar.ResumeLayout(false);
            this.normalMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.normalMapPreview)).EndInit();
            this.cellMapGroup.ResumeLayout(false);
            this.cellMapGroup.PerformLayout();
            this.cellMapToolbar.ResumeLayout(false);
            this.cellMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cellMapPreview)).EndInit();
            this.alphaMap1Group.ResumeLayout(false);
            this.alphaMap1Group.PerformLayout();
            this.alphaMap1Toolbar.ResumeLayout(false);
            this.alphaMap1Toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaMap1Preview)).EndInit();
            this.alphaMap2Group.ResumeLayout(false);
            this.alphaMap2Group.PerformLayout();
            this.alphaMap2Toolbar.ResumeLayout(false);
            this.alphaMap2Toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaMap2Preview)).EndInit();
            this.alphaMap3Group.ResumeLayout(false);
            this.alphaMap3Group.PerformLayout();
            this.alphaMap3Toolbar.ResumeLayout(false);
            this.alphaMap3Toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.alphaMap3Preview)).EndInit();
            this.flowLayout.ResumeLayout(false);
            this.tileMapGroup.ResumeLayout(false);
            this.tileMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap3Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap2Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap1Preview)).EndInit();
            this.tileMapToolbar.ResumeLayout(false);
            this.tileMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileMap0Preview)).EndInit();
            this.rotationMapGroup.ResumeLayout(false);
            this.rotationMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap3Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap2Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap1Preview)).EndInit();
            this.rotationMapToolbar.ResumeLayout(false);
            this.rotationMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rotationMap0Preview)).EndInit();
            this.flipMapGroup.ResumeLayout(false);
            this.flipMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap3Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap2Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap1Preview)).EndInit();
            this.flipMapToolbar.ResumeLayout(false);
            this.flipMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.flipMap0Preview)).EndInit();
            this.scaleMapGroup.ResumeLayout(false);
            this.scaleMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap3Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap2Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap1Preview)).EndInit();
            this.scaleMapToolbar.ResumeLayout(false);
            this.scaleMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scaleMap0Preview)).EndInit();
            this.uvModeMapGroup.ResumeLayout(false);
            this.uvModeMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap3Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap2Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap1Preview)).EndInit();
            this.uvModeMapToolbar.ResumeLayout(false);
            this.uvModeMapToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uvModeMap0Preview)).EndInit();
            this.flatnessMapGroup.ResumeLayout(false);
            this.flatnessMapGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileFlatZoneIDs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileFlatZones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileFlatnessPreview)).EndInit();
            this.tsFlatness.ResumeLayout(false);
            this.tsFlatness.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tileAverageHeightPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip menu;
		private System.Windows.Forms.ToolStripMenuItem menuFile;
		private System.Windows.Forms.ToolStripMenuItem menuFileNew;
		private System.Windows.Forms.ToolStripMenuItem menuFileOpen;
		private System.Windows.Forms.ToolStripMenuItem menuFileSave;
		private System.Windows.Forms.ToolStripMenuItem menuFileSaveAs;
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