namespace Soundtrack_Cleaner
{
    partial class MainMenu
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
            ColumnHeader Size;
            AutoConfig = new CheckBox();
            SaveSettings = new Button();
            AddFiles = new Button();
            FadeGroup = new GroupBox();
            SetTimeCount = new NumericUpDown();
            SetTimeCountUnit = new Label();
            AutoMeasuresCountUnit = new Label();
            AutoMeasuresCount = new NumericUpDown();
            AutoFadeFlag = new RadioButton();
            PropTimeFlag = new RadioButton();
            SetTimeFlag = new RadioButton();
            FadeFlag = new CheckBox();
            CutStartSilence = new CheckBox();
            StartButton = new Button();
            LoopCount = new NumericUpDown();
            LoopCountUnit = new Label();
            CutEndSilence = new CheckBox();
            LoopFlag = new CheckBox();
            JobQueueView = new ListView();
            FileName = new ColumnHeader();
            FileType = new ColumnHeader();
            Duration = new ColumnHeader();
            SampleRate = new ColumnHeader();
            BitDepth = new ColumnHeader();
            fileSystemWatcher1 = new FileSystemWatcher();
            JobEnqueuer = new OpenFileDialog();
            Size = new ColumnHeader();
            FadeGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SetTimeCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AutoMeasuresCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LoopCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // Size
            // 
            Size.Text = "Size";
            Size.TextAlign = HorizontalAlignment.Center;
            Size.Width = 70;
            // 
            // AutoConfig
            // 
            AutoConfig.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AutoConfig.AutoSize = true;
            AutoConfig.Location = new Point(566, 160);
            AutoConfig.Name = "AutoConfig";
            AutoConfig.Size = new Size(108, 19);
            AutoConfig.TabIndex = 0;
            AutoConfig.Text = "Auto Configure";
            AutoConfig.UseVisualStyleBackColor = true;
            AutoConfig.CheckedChanged += AutoConfig_CheckedChanged;
            // 
            // SaveSettings
            // 
            SaveSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SaveSettings.Location = new Point(620, 415);
            SaveSettings.Name = "SaveSettings";
            SaveSettings.Size = new Size(87, 23);
            SaveSettings.TabIndex = 2;
            SaveSettings.Text = "Save Settings";
            SaveSettings.UseVisualStyleBackColor = true;
            SaveSettings.Click += SaveSettings_Click;
            // 
            // AddFiles
            // 
            AddFiles.ImeMode = ImeMode.NoControl;
            AddFiles.Location = new Point(12, 62);
            AddFiles.Name = "AddFiles";
            AddFiles.Size = new Size(75, 23);
            AddFiles.TabIndex = 3;
            AddFiles.Text = "Add File(s)";
            AddFiles.UseVisualStyleBackColor = true;
            AddFiles.Click += AddFiles_Click;
            // 
            // FadeGroup
            // 
            FadeGroup.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            FadeGroup.Controls.Add(SetTimeCount);
            FadeGroup.Controls.Add(SetTimeCountUnit);
            FadeGroup.Controls.Add(AutoMeasuresCountUnit);
            FadeGroup.Controls.Add(AutoMeasuresCount);
            FadeGroup.Controls.Add(AutoFadeFlag);
            FadeGroup.Controls.Add(PropTimeFlag);
            FadeGroup.Controls.Add(SetTimeFlag);
            FadeGroup.Location = new Point(566, 298);
            FadeGroup.Name = "FadeGroup";
            FadeGroup.Size = new Size(222, 111);
            FadeGroup.TabIndex = 4;
            FadeGroup.TabStop = false;
            FadeGroup.Text = "Fade Settings";
            FadeGroup.Enter += FadeGroup_Enter;
            // 
            // SetTimeCount
            // 
            SetTimeCount.DecimalPlaces = 2;
            SetTimeCount.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            SetTimeCount.Location = new Point(75, 22);
            SetTimeCount.Maximum = new decimal(new int[] { 6000, 0, 0, 131072 });
            SetTimeCount.Name = "SetTimeCount";
            SetTimeCount.Size = new Size(47, 23);
            SetTimeCount.TabIndex = 16;
            SetTimeCount.TextAlign = HorizontalAlignment.Right;
            SetTimeCount.Value = new decimal(new int[] { 15, 0, 0, 0 });
            SetTimeCount.ValueChanged += SetTimeCount_ValueChanged;
            // 
            // SetTimeCountUnit
            // 
            SetTimeCountUnit.AutoSize = true;
            SetTimeCountUnit.ImeMode = ImeMode.NoControl;
            SetTimeCountUnit.Location = new Point(125, 26);
            SetTimeCountUnit.Name = "SetTimeCountUnit";
            SetTimeCountUnit.Size = new Size(51, 15);
            SetTimeCountUnit.TabIndex = 10;
            SetTimeCountUnit.Text = "Seconds";
            SetTimeCountUnit.Click += SetTimeCountUnit_Click;
            // 
            // AutoMeasuresCountUnit
            // 
            AutoMeasuresCountUnit.AutoSize = true;
            AutoMeasuresCountUnit.ImeMode = ImeMode.NoControl;
            AutoMeasuresCountUnit.Location = new Point(125, 84);
            AutoMeasuresCountUnit.Name = "AutoMeasuresCountUnit";
            AutoMeasuresCountUnit.Size = new Size(57, 15);
            AutoMeasuresCountUnit.TabIndex = 11;
            AutoMeasuresCountUnit.Text = "Measures";
            AutoMeasuresCountUnit.Click += AutoMeasuresCountUnit_Click;
            // 
            // AutoMeasuresCount
            // 
            AutoMeasuresCount.Location = new Point(86, 80);
            AutoMeasuresCount.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            AutoMeasuresCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            AutoMeasuresCount.Name = "AutoMeasuresCount";
            AutoMeasuresCount.Size = new Size(36, 23);
            AutoMeasuresCount.TabIndex = 12;
            AutoMeasuresCount.TextAlign = HorizontalAlignment.Right;
            AutoMeasuresCount.Value = new decimal(new int[] { 4, 0, 0, 0 });
            AutoMeasuresCount.ValueChanged += AutoMeasuresCount_ValueChanged;
            // 
            // AutoFadeFlag
            // 
            AutoFadeFlag.AutoSize = true;
            AutoFadeFlag.ImeMode = ImeMode.NoControl;
            AutoFadeFlag.Location = new Point(6, 80);
            AutoFadeFlag.Name = "AutoFadeFlag";
            AutoFadeFlag.Size = new Size(80, 19);
            AutoFadeFlag.TabIndex = 13;
            AutoFadeFlag.Text = "Auto Time";
            AutoFadeFlag.UseVisualStyleBackColor = true;
            AutoFadeFlag.CheckedChanged += AutoFadeFlag_CheckedChanged;
            // 
            // PropTimeFlag
            // 
            PropTimeFlag.AutoSize = true;
            PropTimeFlag.ImeMode = ImeMode.NoControl;
            PropTimeFlag.Location = new Point(6, 51);
            PropTimeFlag.Name = "PropTimeFlag";
            PropTimeFlag.Size = new Size(120, 19);
            PropTimeFlag.TabIndex = 14;
            PropTimeFlag.Text = "Proportional Time";
            PropTimeFlag.TextAlign = ContentAlignment.MiddleCenter;
            PropTimeFlag.UseVisualStyleBackColor = true;
            PropTimeFlag.CheckedChanged += PropTimeFlag_CheckedChanged;
            // 
            // SetTimeFlag
            // 
            SetTimeFlag.AutoSize = true;
            SetTimeFlag.Checked = true;
            SetTimeFlag.ImeMode = ImeMode.NoControl;
            SetTimeFlag.Location = new Point(6, 22);
            SetTimeFlag.Name = "SetTimeFlag";
            SetTimeFlag.Size = new Size(70, 19);
            SetTimeFlag.TabIndex = 15;
            SetTimeFlag.TabStop = true;
            SetTimeFlag.Text = "Set Time";
            SetTimeFlag.UseVisualStyleBackColor = true;
            SetTimeFlag.CheckedChanged += SetTimeFlag_CheckedChanged;
            // 
            // FadeFlag
            // 
            FadeFlag.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            FadeFlag.AutoSize = true;
            FadeFlag.Checked = true;
            FadeFlag.CheckState = CheckState.Checked;
            FadeFlag.ImeMode = ImeMode.NoControl;
            FadeFlag.Location = new Point(566, 273);
            FadeFlag.Name = "FadeFlag";
            FadeFlag.Size = new Size(81, 19);
            FadeFlag.TabIndex = 17;
            FadeFlag.Text = "Fade Track";
            FadeFlag.UseVisualStyleBackColor = true;
            FadeFlag.CheckedChanged += FadeFlag_CheckedChanged;
            // 
            // CutStartSilence
            // 
            CutStartSilence.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CutStartSilence.AutoSize = true;
            CutStartSilence.ImeMode = ImeMode.NoControl;
            CutStartSilence.Location = new Point(566, 185);
            CutStartSilence.Name = "CutStartSilence";
            CutStartSilence.Size = new Size(165, 19);
            CutStartSilence.TabIndex = 18;
            CutStartSilence.Text = "Remove Silence from Start";
            CutStartSilence.UseVisualStyleBackColor = true;
            CutStartSilence.CheckedChanged += CutStartSilence_CheckedChanged;
            // 
            // StartButton
            // 
            StartButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            StartButton.ImeMode = ImeMode.NoControl;
            StartButton.Location = new Point(713, 415);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(75, 23);
            StartButton.TabIndex = 19;
            StartButton.Text = "Start";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // LoopCount
            // 
            LoopCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LoopCount.Location = new Point(655, 234);
            LoopCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            LoopCount.Name = "LoopCount";
            LoopCount.Size = new Size(44, 23);
            LoopCount.TabIndex = 20;
            LoopCount.Value = new decimal(new int[] { 2, 0, 0, 0 });
            LoopCount.ValueChanged += LoopCount_ValueChanged;
            // 
            // LoopCountUnit
            // 
            LoopCountUnit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LoopCountUnit.AutoSize = true;
            LoopCountUnit.ImeMode = ImeMode.NoControl;
            LoopCountUnit.Location = new Point(705, 236);
            LoopCountUnit.Name = "LoopCountUnit";
            LoopCountUnit.Size = new Size(38, 15);
            LoopCountUnit.TabIndex = 21;
            LoopCountUnit.Text = "Times";
            LoopCountUnit.Click += LoopCountUnit_Click;
            // 
            // CutEndSilence
            // 
            CutEndSilence.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CutEndSilence.AutoSize = true;
            CutEndSilence.ImeMode = ImeMode.NoControl;
            CutEndSilence.Location = new Point(566, 210);
            CutEndSilence.Name = "CutEndSilence";
            CutEndSilence.Size = new Size(161, 19);
            CutEndSilence.TabIndex = 22;
            CutEndSilence.Text = "Remove Silence from End";
            CutEndSilence.UseVisualStyleBackColor = true;
            CutEndSilence.CheckedChanged += CutEndSilence_CheckedChanged;
            // 
            // LoopFlag
            // 
            LoopFlag.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LoopFlag.AutoSize = true;
            LoopFlag.Checked = true;
            LoopFlag.CheckState = CheckState.Checked;
            LoopFlag.ImeMode = ImeMode.NoControl;
            LoopFlag.Location = new Point(566, 235);
            LoopFlag.Name = "LoopFlag";
            LoopFlag.Size = new Size(83, 19);
            LoopFlag.TabIndex = 23;
            LoopFlag.Text = "Loop Track";
            LoopFlag.UseVisualStyleBackColor = true;
            LoopFlag.CheckedChanged += LoopFlag_CheckedChanged;
            // 
            // JobQueueView
            // 
            JobQueueView.Columns.AddRange(new ColumnHeader[] { FileName, Size, FileType, Duration, SampleRate, BitDepth });
            JobQueueView.FullRowSelect = true;
            JobQueueView.GridLines = true;
            JobQueueView.Location = new Point(12, 90);
            JobQueueView.MinimumSize = new Size(445, 100);
            JobQueueView.Name = "JobQueueView";
            JobQueueView.Size = new Size(515, 347);
            JobQueueView.TabIndex = 24;
            JobQueueView.UseCompatibleStateImageBehavior = false;
            JobQueueView.View = View.Details;
            JobQueueView.SelectedIndexChanged += JobQueueView_SelectedIndexChanged;
            // 
            // FileName
            // 
            FileName.Text = "File Name";
            FileName.Width = 100;
            // 
            // FileType
            // 
            FileType.Text = "File Type";
            FileType.TextAlign = HorizontalAlignment.Center;
            FileType.Width = 58;
            // 
            // Duration
            // 
            Duration.Text = "Duration";
            Duration.TextAlign = HorizontalAlignment.Center;
            // 
            // SampleRate
            // 
            SampleRate.Text = "Sample Rate";
            SampleRate.TextAlign = HorizontalAlignment.Center;
            SampleRate.Width = 80;
            // 
            // BitDepth
            // 
            BitDepth.Text = "Bit Depth";
            BitDepth.TextAlign = HorizontalAlignment.Center;
            BitDepth.Width = 70;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            fileSystemWatcher1.Changed += fileSystemWatcher1_Changed;
            // 
            // JobEnqueuer
            // 
            JobEnqueuer.AutoUpgradeEnabled = false;
            JobEnqueuer.FileName = "SelectFiles";
            JobEnqueuer.Multiselect = true;
            JobEnqueuer.ShowPinnedPlaces = false;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(JobQueueView);
            Controls.Add(LoopFlag);
            Controls.Add(CutEndSilence);
            Controls.Add(LoopCountUnit);
            Controls.Add(LoopCount);
            Controls.Add(StartButton);
            Controls.Add(CutStartSilence);
            Controls.Add(FadeFlag);
            Controls.Add(FadeGroup);
            Controls.Add(AddFiles);
            Controls.Add(SaveSettings);
            Controls.Add(AutoConfig);
            MinimumSize = new Size(500, 400);
            Name = "MainMenu";
            Text = "Soundtrack Cleaner";
            FadeGroup.ResumeLayout(false);
            FadeGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SetTimeCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)AutoMeasuresCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)LoopCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox AutoConfig;
        private Button SaveSettings;
        private Button AddFiles;
        private GroupBox FadeGroup;
        private Label SetTimeCountUnit;
        private Label AutoMeasuresCountUnit;
        private NumericUpDown AutoMeasuresCount;
        private RadioButton AutoFadeFlag;
        private RadioButton PropTimeFlag;
        private RadioButton SetTimeFlag;
        private NumericUpDown SetTimeCount;
        private CheckBox FadeFlag;
        private CheckBox CutStartSilence;
        private Button StartButton;
        private NumericUpDown LoopCount;
        private Label LoopCountUnit;
        private CheckBox CutEndSilence;
        private CheckBox LoopFlag;
        private ListView JobQueueView;
        private FileSystemWatcher fileSystemWatcher1;
        private OpenFileDialog JobEnqueuer;
        private ColumnHeader FileName;
        private ColumnHeader Size;
        private ColumnHeader FileType;
        private ColumnHeader Duration;
        private ColumnHeader SampleRate;
        private ColumnHeader BitDepth;
    }
}