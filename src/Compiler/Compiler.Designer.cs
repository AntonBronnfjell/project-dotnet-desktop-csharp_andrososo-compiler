namespace Compiler
{
    partial class Compiler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Compiler));
            this.splitContainerCompiler = new System.Windows.Forms.SplitContainer();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.buttonParser = new System.Windows.Forms.Button();
            this.buttonLexAnalyzer = new System.Windows.Forms.Button();
            this.dataGridToken = new System.Windows.Forms.DataGridView();
            this.dataGridSymbol = new System.Windows.Forms.DataGridView();
            this.dataGridError = new System.Windows.Forms.DataGridView();
            this.richTextCode = new System.Windows.Forms.RichTextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerCompiler)).BeginInit();
            this.splitContainerCompiler.Panel1.SuspendLayout();
            this.splitContainerCompiler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.toolStripContainer1.ContentPanel.SuspendLayout();
            this.toolStripContainer1.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridToken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSymbol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridError)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerCompiler
            // 
            this.splitContainerCompiler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerCompiler.Location = new System.Drawing.Point(0, 0);
            this.splitContainerCompiler.Name = "splitContainerCompiler";
            this.splitContainerCompiler.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerCompiler.Panel1
            // 
            this.splitContainerCompiler.Panel1.Controls.Add(this.splitContainerMain);
            this.splitContainerCompiler.Size = new System.Drawing.Size(1140, 526);
            this.splitContainerCompiler.SplitterDistance = 497;
            this.splitContainerCompiler.TabIndex = 0;
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.toolStripContainer1);
            this.splitContainerMain.Size = new System.Drawing.Size(1140, 497);
            this.splitContainerMain.SplitterDistance = 1110;
            this.splitContainerMain.TabIndex = 0;
            // 
            // toolStripContainer1
            // 
            this.toolStripContainer1.BottomToolStripPanelVisible = false;
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Controls.Add(this.buttonParser);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.buttonLexAnalyzer);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.dataGridToken);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.dataGridSymbol);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.dataGridError);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.richTextCode);
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(1110, 473);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.LeftToolStripPanelVisible = false;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.RightToolStripPanelVisible = false;
            this.toolStripContainer1.Size = new System.Drawing.Size(1110, 497);
            this.toolStripContainer1.TabIndex = 0;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.menuStrip1);
            // 
            // buttonParser
            // 
            this.buttonParser.Location = new System.Drawing.Point(204, 425);
            this.buttonParser.Name = "buttonParser";
            this.buttonParser.Size = new System.Drawing.Size(186, 45);
            this.buttonParser.TabIndex = 5;
            this.buttonParser.Text = "Analizar Sintatico";
            this.buttonParser.UseVisualStyleBackColor = true;
            this.buttonParser.Click += new System.EventHandler(this.buttonParser_Click);
            // 
            // buttonLexAnalyzer
            // 
            this.buttonLexAnalyzer.Location = new System.Drawing.Point(12, 425);
            this.buttonLexAnalyzer.Name = "buttonLexAnalyzer";
            this.buttonLexAnalyzer.Size = new System.Drawing.Size(186, 45);
            this.buttonLexAnalyzer.TabIndex = 4;
            this.buttonLexAnalyzer.Text = "Analizar Lexico";
            this.buttonLexAnalyzer.UseVisualStyleBackColor = true;
            this.buttonLexAnalyzer.Click += new System.EventHandler(this.buttonLexAnalyzer_Click);
            // 
            // dataGridToken
            // 
            this.dataGridToken.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridToken.Location = new System.Drawing.Point(856, 3);
            this.dataGridToken.Name = "dataGridToken";
            this.dataGridToken.Size = new System.Drawing.Size(240, 416);
            this.dataGridToken.TabIndex = 3;
            // 
            // dataGridSymbol
            // 
            this.dataGridSymbol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridSymbol.Location = new System.Drawing.Point(605, 3);
            this.dataGridSymbol.Name = "dataGridSymbol";
            this.dataGridSymbol.Size = new System.Drawing.Size(240, 416);
            this.dataGridSymbol.TabIndex = 2;
            // 
            // dataGridError
            // 
            this.dataGridError.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridError.Location = new System.Drawing.Point(0, 269);
            this.dataGridError.Name = "dataGridError";
            this.dataGridError.Size = new System.Drawing.Size(599, 150);
            this.dataGridError.TabIndex = 1;
            // 
            // richTextCode
            // 
            this.richTextCode.Location = new System.Drawing.Point(0, 3);
            this.richTextCode.Name = "richTextCode";
            this.richTextCode.Size = new System.Drawing.Size(599, 260);
            this.richTextCode.TabIndex = 0;
            this.richTextCode.Text = "";
            this.richTextCode.SelectionChanged += new System.EventHandler(this.richTextCode_SelectionChanged);
            this.richTextCode.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.richTextCode_PreviewKeyDown);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1110, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.fileToolStripMenuItem.Text = "Archivo";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.openToolStripMenuItem.Text = "Abrir";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.saveToolStripMenuItem.Text = "Guardar";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // Compiler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 526);
            this.Controls.Add(this.splitContainerCompiler);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Compiler";
            this.Text = "Compi";
            this.Load += new System.EventHandler(this.Compiler_Load);
            this.splitContainerCompiler.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerCompiler)).EndInit();
            this.splitContainerCompiler.ResumeLayout(false);
            this.splitContainerMain.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.toolStripContainer1.ContentPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridToken)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSymbol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridError)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainerCompiler;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.RichTextBox richTextCode;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridError;
        private System.Windows.Forms.Button buttonParser;
        private System.Windows.Forms.Button buttonLexAnalyzer;
        private System.Windows.Forms.DataGridView dataGridToken;
        private System.Windows.Forms.DataGridView dataGridSymbol;
    }
}

