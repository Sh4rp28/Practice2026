namespace MinimumSpanningTree
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            splitContainer = new SplitContainer();
            leftPanel = new Panel();
            groupResults = new GroupBox();
            txtLog = new RichTextBox();
            groupAlgorithms = new GroupBox();
            cmbAlgorithm = new ComboBox();
            btnRunAlgorithm = new Button();
            groupEdges = new GroupBox();
            btnAddEdge = new Button();
            btnClearGraph = new Button();
            groupVertices = new GroupBox();
            btnAddVertex = new Button();
            btnLoadSample = new Button();
            lblTitle = new Label();
            pictureBox = new PictureBox();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            groupResults.SuspendLayout();
            groupAlgorithms.SuspendLayout();
            groupEdges.SuspendLayout();
            groupVertices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 0);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(leftPanel);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(pictureBox);
            splitContainer.Size = new Size(1384, 639);
            splitContainer.SplitterDistance = 380;
            splitContainer.SplitterWidth = 3;
            splitContainer.TabIndex = 0;
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.WhiteSmoke;
            leftPanel.Controls.Add(groupResults);
            leftPanel.Controls.Add(groupAlgorithms);
            leftPanel.Controls.Add(groupEdges);
            leftPanel.Controls.Add(groupVertices);
            leftPanel.Controls.Add(btnLoadSample);
            leftPanel.Controls.Add(lblTitle);
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(10);
            leftPanel.Size = new Size(380, 639);
            leftPanel.TabIndex = 0;
            // 
            // groupResults
            // 
            groupResults.Controls.Add(txtLog);
            groupResults.Dock = DockStyle.Fill;
            groupResults.Location = new Point(10, 370);
            groupResults.Name = "groupResults";
            groupResults.Padding = new Padding(5);
            groupResults.Size = new Size(360, 259);
            groupResults.TabIndex = 0;
            groupResults.TabStop = false;
            groupResults.Text = "Результаты";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.White;
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.Location = new Point(5, 21);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(350, 233);
            txtLog.TabIndex = 1;
            txtLog.Text = "";
            // 
            // groupAlgorithms
            // 
            groupAlgorithms.Controls.Add(cmbAlgorithm);
            groupAlgorithms.Controls.Add(btnRunAlgorithm);
            groupAlgorithms.Dock = DockStyle.Top;
            groupAlgorithms.Location = new Point(10, 260);
            groupAlgorithms.Name = "groupAlgorithms";
            groupAlgorithms.Padding = new Padding(5);
            groupAlgorithms.Size = new Size(360, 110);
            groupAlgorithms.TabIndex = 1;
            groupAlgorithms.TabStop = false;
            groupAlgorithms.Text = "Алгоритмы";
            // 
            // cmbAlgorithm
            // 
            cmbAlgorithm.Dock = DockStyle.Top;
            cmbAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlgorithm.Items.AddRange(new object[] { "Алгоритм Краскала", "Алгоритм Прима" });
            cmbAlgorithm.Location = new Point(5, 51);
            cmbAlgorithm.Margin = new Padding(5);
            cmbAlgorithm.Name = "cmbAlgorithm";
            cmbAlgorithm.Size = new Size(350, 23);
            cmbAlgorithm.TabIndex = 0;
            cmbAlgorithm.SelectedIndexChanged += CmbAlgorithm_SelectedIndexChanged;
            // 
            // btnRunAlgorithm
            // 
            btnRunAlgorithm.BackColor = Color.LightGreen;
            btnRunAlgorithm.Dock = DockStyle.Top;
            btnRunAlgorithm.Location = new Point(5, 21);
            btnRunAlgorithm.Margin = new Padding(5);
            btnRunAlgorithm.Name = "btnRunAlgorithm";
            btnRunAlgorithm.Size = new Size(350, 30);
            btnRunAlgorithm.TabIndex = 1;
            btnRunAlgorithm.Text = "Запустить алгоритм";
            btnRunAlgorithm.UseVisualStyleBackColor = false;
            btnRunAlgorithm.Click += BtnRunAlgorithm_Click;
            // 
            // groupEdges
            // 
            groupEdges.Controls.Add(btnAddEdge);
            groupEdges.Controls.Add(btnClearGraph);
            groupEdges.Dock = DockStyle.Top;
            groupEdges.Location = new Point(10, 150);
            groupEdges.Name = "groupEdges";
            groupEdges.Padding = new Padding(5);
            groupEdges.Size = new Size(360, 110);
            groupEdges.TabIndex = 2;
            groupEdges.TabStop = false;
            groupEdges.Text = "Рёбра";
            // 
            // btnAddEdge
            // 
            btnAddEdge.Dock = DockStyle.Top;
            btnAddEdge.Location = new Point(5, 51);
            btnAddEdge.Margin = new Padding(5);
            btnAddEdge.Name = "btnAddEdge";
            btnAddEdge.Size = new Size(350, 30);
            btnAddEdge.TabIndex = 0;
            btnAddEdge.Text = "Добавить ребро (выбрать вершины)";
            btnAddEdge.Click += BtnAddEdge_Click;
            // 
            // btnClearGraph
            // 
            btnClearGraph.BackColor = Color.LightCoral;
            btnClearGraph.Dock = DockStyle.Top;
            btnClearGraph.Location = new Point(5, 21);
            btnClearGraph.Margin = new Padding(5);
            btnClearGraph.Name = "btnClearGraph";
            btnClearGraph.Size = new Size(350, 30);
            btnClearGraph.TabIndex = 1;
            btnClearGraph.Text = "Очистить граф";
            btnClearGraph.UseVisualStyleBackColor = false;
            btnClearGraph.Click += BtnClearGraph_Click;
            // 
            // groupVertices
            // 
            groupVertices.Controls.Add(btnAddVertex);
            groupVertices.Dock = DockStyle.Top;
            groupVertices.Location = new Point(10, 70);
            groupVertices.Name = "groupVertices";
            groupVertices.Padding = new Padding(5);
            groupVertices.Size = new Size(360, 80);
            groupVertices.TabIndex = 3;
            groupVertices.TabStop = false;
            groupVertices.Text = "Вершины";
            // 
            // btnAddVertex
            // 
            btnAddVertex.Dock = DockStyle.Top;
            btnAddVertex.Location = new Point(5, 21);
            btnAddVertex.Margin = new Padding(5);
            btnAddVertex.Name = "btnAddVertex";
            btnAddVertex.Size = new Size(350, 30);
            btnAddVertex.TabIndex = 0;
            btnAddVertex.Text = "Добавить вершину (клик на поле)";
            btnAddVertex.Click += BtnAddVertex_Click;
            // 
            // btnLoadSample
            // 
            btnLoadSample.BackColor = Color.LightYellow;
            btnLoadSample.Dock = DockStyle.Top;
            btnLoadSample.Location = new Point(10, 40);
            btnLoadSample.Margin = new Padding(5);
            btnLoadSample.Name = "btnLoadSample";
            btnLoadSample.Size = new Size(360, 30);
            btnLoadSample.TabIndex = 4;
            btnLoadSample.Text = "Загрузить пример";
            btnLoadSample.UseVisualStyleBackColor = false;
            btnLoadSample.Click += BtnLoadSample_Click;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 30);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Редактор графа";
            // 
            // pictureBox
            // 
            pictureBox.BackColor = Color.White;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new Point(0, 0);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(1001, 639);
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            pictureBox.Paint += PictureBox_Paint;
            pictureBox.MouseClick += PictureBox_MouseClick;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1384, 22);
            statusStrip.TabIndex = 1;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(394, 17);
            statusLabel.Text = "Готов к работе. Используйте кнопки для добавления вершин и рёбер.";
            // 
            // MainForm
            // 
            ClientSize = new Size(1384, 661);
            Controls.Add(splitContainer);
            Controls.Add(statusStrip);
            MinimumSize = new Size(800, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Практика 2026, Степанов 23ВП2, Минимальное остовное дерево";
            Resize += MainForm_Resize;
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            groupResults.ResumeLayout(false);
            groupAlgorithms.ResumeLayout(false);
            groupEdges.ResumeLayout(false);
            groupVertices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        // Объявление всех контролов
        private SplitContainer splitContainer;
        private Panel leftPanel;
        private Label lblTitle;
        private Button btnLoadSample;
        private GroupBox groupVertices;
        private Button btnAddVertex;
        private GroupBox groupEdges;
        private Button btnAddEdge;
        private Button btnClearGraph;
        private GroupBox groupAlgorithms;
        private ComboBox cmbAlgorithm;
        private Button btnRunAlgorithm;
        private GroupBox groupResults;
        private RichTextBox txtLog;
        private PictureBox pictureBox;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
    }
}