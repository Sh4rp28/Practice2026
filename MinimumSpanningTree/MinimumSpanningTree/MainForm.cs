using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MinimumSpanningTree.Algorithms;
using MinimumSpanningTree.Models;

namespace MinimumSpanningTree
{
    public partial class MainForm : Form
    {
        private Graph _graph = new Graph();
        private IMSTAlgorithm _currentAlgorithm;
        private List<Edge> _mstEdges = new List<Edge>();
        private int _mstTotalWeight = 0;

        // Состояния для интерактивного рисования
        private bool _isAddingVertex = false;
        private bool _isAddingEdge = false;
        private string _selectedVertex = null;

        // Для перетаскивания
        private bool _isDragging = false;
        private Vertex _draggedVertex = null;
        private Point _dragStartPoint;
        private Point _vertexStartLocation;

        // Для подсветки
        private Vertex _hoveredVertex = null;
        private Edge _hoveredEdge = null;

        // Для контекстного меню (сохраняем объекты отдельно)
        private Vertex _contextVertex = null;
        private Edge _contextEdge = null;

        // Контекстное меню
        private ContextMenuStrip _contextMenu = new ContextMenuStrip();
        private ToolStripMenuItem _editVertexItem = new ToolStripMenuItem("Редактировать вершину");
        private ToolStripMenuItem _deleteVertexItem = new ToolStripMenuItem("Удалить вершину");
        private ToolStripMenuItem _editEdgeItem = new ToolStripMenuItem("Редактировать вес ребра");
        private ToolStripMenuItem _deleteEdgeItem = new ToolStripMenuItem("Удалить ребро");
        private ToolStripMenuItem _addEdgeFromVertex = new ToolStripMenuItem("Добавить ребро от этой вершины");

        public MainForm()
        {
            InitializeComponent();
            _currentAlgorithm = new KruskalAlgorithm();

            // Подписываемся только на те события, которых нет в дизайнере
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.MouseLeave += PictureBox_MouseLeave;

            SetupContextMenu();

            UpdateStatus("Готов к работе. Используйте кнопки для добавления вершин и рёбер.");

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(pictureBox, "ЛКМ: перетащить вершину\nПКМ: редактировать/удалить");

            cmbAlgorithm.SelectedIndex = 0;
        }

        #region Настройка контекстного меню

        private void SetupContextMenu()
        {
            _contextMenu.Items.Add(_editVertexItem);
            _contextMenu.Items.Add(_deleteVertexItem);
            _contextMenu.Items.Add(new ToolStripSeparator());
            _contextMenu.Items.Add(_addEdgeFromVertex);
            _contextMenu.Items.Add(new ToolStripSeparator());
            _contextMenu.Items.Add(_editEdgeItem);
            _contextMenu.Items.Add(_deleteEdgeItem);

            _editVertexItem.Click += EditVertex_Click;
            _deleteVertexItem.Click += DeleteVertex_Click;
            _addEdgeFromVertex.Click += AddEdgeFromVertex_Click;
            _editEdgeItem.Click += EditEdge_Click;
            _deleteEdgeItem.Click += DeleteEdge_Click;
        }

        #endregion

        #region Обработчики контекстного меню

        private void EditVertex_Click(object sender, EventArgs e)
        {
            if (_contextVertex == null) return;

            string oldName = _contextVertex.Name;
            string newName = null;

            // Цикл для повторного ввода при ошибке
            while (true)
            {
                newName = GetUserInput("Редактирование вершины",
                    $"Введите новое имя для вершины '{oldName}':",
                    oldName);

                // Пользователь отменил операцию
                if (string.IsNullOrEmpty(newName))
                {
                    UpdateStatus("Редактирование вершины отменено");
                    _contextVertex = null;
                    return;
                }

                // Валидация имени вершины
                if (ValidateVertexName(newName, oldName))
                    break;
                // Если валидация не прошла, цикл продолжается
            }

            // Обновляем имя вершины
            _contextVertex.Name = newName;

            // Обновляем рёбра
            foreach (var edge in _graph.Edges.ToList())
            {
                if (edge.Vertex1 == oldName)
                    edge.Vertex1 = newName;
                if (edge.Vertex2 == oldName)
                    edge.Vertex2 = newName;
            }

            _graph.ClearMST();
            _mstEdges.Clear();
            _mstTotalWeight = 0;
            _contextVertex = null;
            pictureBox.Refresh();
            UpdateStatus($"Вершина переименована: {oldName} -> {newName}");
        }

        private void DeleteVertex_Click(object sender, EventArgs e)
        {
            if (_contextVertex == null) return;

            var result = MessageBox.Show($"Удалить вершину '{_contextVertex.Name}' и все связанные с ней рёбра?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string vertexName = _contextVertex.Name;

                _graph.Edges.RemoveAll(edge => edge.Vertex1 == vertexName || edge.Vertex2 == vertexName);
                _graph.Vertices.Remove(_contextVertex);

                _mstEdges.Clear();
                _mstTotalWeight = 0;
                _contextVertex = null;
                _hoveredVertex = null;

                pictureBox.Refresh();
                UpdateStatus($"Удалена вершина '{vertexName}' и все связанные с ней рёбра");
            }
        }

        private void AddEdgeFromVertex_Click(object sender, EventArgs e)
        {
            if (_contextVertex == null) return;

            _isAddingEdge = true;
            _isAddingVertex = false;
            _selectedVertex = _contextVertex.Name;

            btnAddEdge.BackColor = Color.LightGreen;
            btnAddVertex.BackColor = SystemColors.Control;

            _contextVertex = null;
            UpdateStatus($"Выбрана вершина '{_selectedVertex}'. Кликните на вторую вершину.");
            pictureBox.Refresh();
        }

        private void EditEdge_Click(object sender, EventArgs e)
        {
            if (_contextEdge == null) return;

            int newWeight = 0;

            // Цикл для повторного ввода при ошибке
            while (true)
            {
                string weightStr = GetUserInput("Редактирование веса ребра",
                    $"Изменить вес ребра {_contextEdge.Vertex1} - {_contextEdge.Vertex2} (текущий вес: {_contextEdge.Weight}):",
                    _contextEdge.Weight.ToString(), true);

                // Пользователь отменил операцию
                if (string.IsNullOrEmpty(weightStr))
                {
                    UpdateStatus("Редактирование веса отменено");
                    _contextEdge = null;
                    return;
                }

                // Валидация веса
                if (ValidateWeight(weightStr, out newWeight))
                    break;
                // Если валидация не прошла, цикл продолжается
            }

            _contextEdge.Weight = newWeight;

            _graph.ClearMST();
            _mstEdges.Clear();
            _mstTotalWeight = 0;

            _contextEdge = null;
            pictureBox.Refresh();
            UpdateStatus($"Вес ребра изменён на {newWeight}");
        }

        private void DeleteEdge_Click(object sender, EventArgs e)
        {
            if (_contextEdge == null) return;

            var result = MessageBox.Show($"Удалить ребро {_contextEdge.Vertex1} - {_contextEdge.Vertex2} (вес: {_contextEdge.Weight})?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _graph.Edges.Remove(_contextEdge);

                _mstEdges.Clear();
                _mstTotalWeight = 0;
                _contextEdge = null;
                _hoveredEdge = null;

                pictureBox.Refresh();
                UpdateStatus("Ребро удалено");
            }
        }

        #endregion

        #region Обработчики событий (старые методы)

        private void BtnAddVertex_Click(object sender, EventArgs e)
        {
            _isAddingVertex = !_isAddingVertex;
            _isAddingEdge = false;
            _selectedVertex = null;

            btnAddVertex.BackColor = _isAddingVertex ? Color.LightGreen : SystemColors.Control;
            btnAddEdge.BackColor = SystemColors.Control;

            UpdateStatus(_isAddingVertex ? "Кликните на поле, чтобы добавить вершину" : "Режим добавления вершин отключён");
        }

        private void BtnAddEdge_Click(object sender, EventArgs e)
        {
            _isAddingEdge = !_isAddingEdge;
            _isAddingVertex = false;
            _selectedVertex = null;

            btnAddEdge.BackColor = _isAddingEdge ? Color.LightGreen : SystemColors.Control;
            btnAddVertex.BackColor = SystemColors.Control;

            UpdateStatus(_isAddingEdge ? "Кликните на первую вершину, затем на вторую" : "Режим добавления рёбер отключён");
        }

        private void BtnClearGraph_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите очистить граф?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _graph = new Graph();
                _mstEdges.Clear();
                _mstTotalWeight = 0;
                _selectedVertex = null;
                _isAddingEdge = false;
                _isAddingVertex = false;
                _isDragging = false;
                _draggedVertex = null;
                _contextVertex = null;
                _contextEdge = null;
                _hoveredVertex = null;
                _hoveredEdge = null;

                btnAddVertex.BackColor = SystemColors.Control;
                btnAddEdge.BackColor = SystemColors.Control;

                txtLog.Clear();
                pictureBox.Refresh();

                UpdateStatus("Граф очищен");
            }
        }

        private void BtnRunAlgorithm_Click(object sender, EventArgs e)
        {
            if (_graph.Vertices.Count < 2)
            {
                MessageBox.Show("Добавьте хотя бы 2 вершины, соединённых ребром!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_graph.Edges.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно ребро между двумя вершинами!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _graph.ClearMST();

                var watch = System.Diagnostics.Stopwatch.StartNew();
                var result = _currentAlgorithm.FindMST(_graph);
                watch.Stop();

                _mstEdges = result.mstEdges;
                _mstTotalWeight = result.totalWeight;

                foreach (var edge in _graph.Edges)
                {
                    edge.IsInMST = _mstEdges.Contains(edge);
                }

                txtLog.Clear();
                txtLog.AppendText($"=== {_currentAlgorithm.Name} ===\n");
                txtLog.AppendText($"Время выполнения: {watch.ElapsedMilliseconds} мс\n");
                txtLog.AppendText($"Всего вершин: {_graph.Vertices.Count}\n");
                txtLog.AppendText($"Всего рёбер: {_graph.Edges.Count}\n\n");

                if (_mstEdges.Count > 0)
                {
                    txtLog.AppendText("Рёбра в минимальном острове:\n");
                    foreach (var edge in _mstEdges.OrderBy(e => e.Weight))
                    {
                        txtLog.AppendText($"  {edge}\n");
                    }
                    txtLog.AppendText($"Рёбер в графе: {_mstEdges.Count}\n");
                    txtLog.AppendText($"Общий вес: {_mstTotalWeight}");
                }
                else
                {
                    txtLog.AppendText("Граф не связный! Минимальный остов не найден.");
                }

                pictureBox.Refresh();
                UpdateStatus($"Алгоритм выполнен за {watch.ElapsedMilliseconds} мс");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении алгоритма: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentAlgorithm = cmbAlgorithm.SelectedIndex == 0
                ? new KruskalAlgorithm()
                : new PrimAlgorithm();

            _graph.ClearMST();
            _mstEdges.Clear();
            _mstTotalWeight = 0;
            pictureBox.Refresh();

            UpdateStatus($"Выбран {_currentAlgorithm.Name}");
        }

        private void BtnLoadSample_Click(object sender, EventArgs e)
        {
            LoadSampleGraph();
            UpdateStatus("Загружен пример графа из книги Кормена");
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            pictureBox.Refresh();
        }

        #endregion

        #region Рисование графа

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            // Рисуем рёбра
            foreach (var edge in _graph.Edges)
            {
                var v1 = _graph.Vertices.FirstOrDefault(v => v.Name == edge.Vertex1);
                var v2 = _graph.Vertices.FirstOrDefault(v => v.Name == edge.Vertex2);
                if (v1 == null || v2 == null) continue;

                bool isHovered = _hoveredEdge == edge;
                bool isInMST = edge.IsInMST;

                Color color;
                int thickness;

                if (isHovered)
                {
                    color = Color.Orange;
                    thickness = 6;
                }
                else if (isInMST)
                {
                    color = Color.Green;
                    thickness = 4;
                }
                else
                {
                    color = Color.Black;
                    thickness = 2;
                }

                using (var pen = new Pen(color, thickness))
                {
                    if (edge.IsInMST)
                        pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
                    g.DrawLine(pen, v1.Location, v2.Location);
                }

                // Рисуем вес ребра
                var midPoint = new Point(
                    (v1.Location.X + v2.Location.X) / 2,
                    (v1.Location.Y + v2.Location.Y) / 2 - 12
                );

                Color weightColor = isHovered ? Color.Red : Color.Blue;

                using (var font = new Font("Arial", 10, FontStyle.Bold))
                using (var brush = new SolidBrush(weightColor))
                using (var backBrush = new SolidBrush(Color.White))
                using (var borderPen = new Pen(Color.LightGray, 1))
                {
                    var size = g.MeasureString(edge.Weight.ToString(), font);
                    var rect = new RectangleF(midPoint.X - size.Width / 2 - 4,
                        midPoint.Y - 4, size.Width + 8, size.Height + 8);

                    g.FillRectangle(backBrush, rect);
                    if (isHovered)
                    {
                        using (var highlightPen = new Pen(Color.Orange, 2))
                            g.DrawRectangle(highlightPen, rect.X, rect.Y, rect.Width, rect.Height);
                    }
                    else
                    {
                        g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);
                    }

                    g.DrawString(edge.Weight.ToString(), font, brush, midPoint,
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                }
            }

            // Рисуем вершины
            foreach (var vertex in _graph.Vertices)
            {
                bool isHovered = _hoveredVertex == vertex;
                bool isSelected = _selectedVertex == vertex.Name;
                bool isDragged = _draggedVertex == vertex;

                var rect = new Rectangle(vertex.Location.X - 22, vertex.Location.Y - 22, 44, 44);

                Color fillColor;
                if (isDragged)
                    fillColor = Color.Orange;
                else if (isHovered)
                    fillColor = Color.LightYellow;
                else if (isSelected)
                    fillColor = Color.LightGreen;
                else
                    fillColor = Color.LightBlue;

                using (var gradient = new System.Drawing.Drawing2D.LinearGradientBrush(
                    rect, fillColor, isDragged ? Color.OrangeRed : Color.DodgerBlue, 45))
                {
                    g.FillEllipse(gradient, rect);
                }

                Color borderColor = isDragged ? Color.Red : (isHovered ? Color.Orange : (isSelected ? Color.Green : Color.DarkBlue));
                int borderWidth = isDragged ? 4 : (isHovered ? 3 : 2);

                using (var pen = new Pen(borderColor, borderWidth))
                {
                    g.DrawEllipse(pen, rect);
                }

                using (var font = new Font("Arial", 10, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(vertex.Name, font, brush, rect, sf);
                }

                if (isHovered && !isDragged)
                {
                    using (var font = new Font("Arial", 8, FontStyle.Italic))
                    using (var brush = new SolidBrush(Color.Gray))
                    {
                        g.DrawString("⇱", font, brush,
                            new PointF(vertex.Location.X + 25, vertex.Location.Y - 25));
                    }
                }
            }

            if (_graph.Vertices.Count == 0)
            {
                using (var font = new Font("Arial", 14, FontStyle.Italic))
                using (var brush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("Кликните \"Добавить вершину\",\nзатем кликните на этом поле\n\nПКМ для редактирования/удаления",
                        font, brush,
                        new PointF(pictureBox.Width / 2 - 120, pictureBox.Height / 2 - 50));
                }
            }
        }

        #endregion

        #region Взаимодействие с мышью

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            // ПКМ - показываем контекстное меню
            if (e.Button == MouseButtons.Right)
            {
                if (!_isAddingVertex && !_isAddingEdge)
                {
                    ShowContextMenu(e.Location);
                }
                return;
            }

            // Левая кнопка - перетаскивание
            if (e.Button == MouseButtons.Left && !_isAddingVertex && !_isAddingEdge)
            {
                var vertex = GetVertexAt(e.Location);
                if (vertex != null)
                {
                    _isDragging = true;
                    _draggedVertex = vertex;
                    _dragStartPoint = e.Location;
                    _vertexStartLocation = vertex.Location;
                    pictureBox.Cursor = Cursors.SizeAll;
                    pictureBox.Refresh();
                    UpdateStatus($"Перетаскивание вершины '{vertex.Name}'...");
                }
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            // Перетаскивание
            if (_isDragging && _draggedVertex != null)
            {
                int deltaX = e.X - _dragStartPoint.X;
                int deltaY = e.Y - _dragStartPoint.Y;

                var newLocation = new Point(
                    _vertexStartLocation.X + deltaX,
                    _vertexStartLocation.Y + deltaY
                );

                newLocation.X = Math.Max(25, Math.Min(pictureBox.Width - 25, newLocation.X));
                newLocation.Y = Math.Max(25, Math.Min(pictureBox.Height - 25, newLocation.Y));

                _draggedVertex.Location = newLocation;
                pictureBox.Refresh();
                return;
            }

            var vertex = GetVertexAt(e.Location);
            var edge = GetEdgeAt(e.Location);

            if (vertex != null || edge != null)
                pictureBox.Cursor = Cursors.Hand;
            else
                pictureBox.Cursor = Cursors.Default;
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isDragging && _draggedVertex != null)
            {
                _isDragging = false;
                _draggedVertex = null;
                pictureBox.Cursor = Cursors.Default;
                var clickedVertex = GetVertexAt(e.Location);
                if (clickedVertex != null)
                {
                    int edgeCount = _graph.Edges.Count(e => e.Vertex1 == clickedVertex.Name || e.Vertex2 == clickedVertex.Name);
                    UpdateStatus($"Выбрана вершина '{clickedVertex.Name}' (рёбер: {edgeCount}, координаты: {clickedVertex.Location.X}, {clickedVertex.Location.Y})");
                }
                pictureBox.Refresh();
            }
        }

        private void PictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            // Обрабатываем только левый клик (правый уже обработан в MouseDown)
            if (e.Button == MouseButtons.Left)
            {
                if (_isDragging) return;

                if (_isAddingVertex)
                {
                    AddVertexAt(e.Location);
                }
                else if (_isAddingEdge)
                {
                    HandleEdgeClick(e.Location);
                }
            }
        }

        private void PictureBox_MouseLeave(object sender, EventArgs e)
        {
            _hoveredVertex = null;
            _hoveredEdge = null;
            if (!_isDragging)
            {
                pictureBox.Refresh();
            }
        }

        #endregion

        #region Вспомогательные методы для работы с мышью

        private Vertex GetVertexAt(Point location)
        {
            return _graph.Vertices.FirstOrDefault(v =>
                Math.Abs(v.Location.X - location.X) < 22 &&
                Math.Abs(v.Location.Y - location.Y) < 22);
        }

        private Edge GetEdgeAt(Point location)
        {
            foreach (var edge in _graph.Edges)
            {
                var v1 = _graph.Vertices.FirstOrDefault(v => v.Name == edge.Vertex1);
                var v2 = _graph.Vertices.FirstOrDefault(v => v.Name == edge.Vertex2);
                if (v1 == null || v2 == null) continue;

                float distance = DistanceToSegment(location, v1.Location, v2.Location);
                if (distance < 8)
                {
                    return edge;
                }
            }
            return null;
        }

        private float DistanceToSegment(Point p, Point a, Point b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;

            if (dx == 0 && dy == 0)
                return (float)Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y));

            float t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / (dx * dx + dy * dy);
            t = Math.Max(0, Math.Min(1, t));

            float nearestX = a.X + t * dx;
            float nearestY = a.Y + t * dy;

            return (float)Math.Sqrt((p.X - nearestX) * (p.X - nearestX) +
                                   (p.Y - nearestY) * (p.Y - nearestY));
        }

        private void ShowContextMenu(Point location)
        {
            // Сохраняем объекты в отдельные переменные для контекстного меню
            _contextVertex = GetVertexAt(location);
            _contextEdge = GetEdgeAt(location);

            // Обновляем подсветку
            _hoveredVertex = _contextVertex;
            _hoveredEdge = _contextEdge;

            _editVertexItem.Visible = _contextVertex != null;
            _deleteVertexItem.Visible = _contextVertex != null;
            _addEdgeFromVertex.Visible = _contextVertex != null;
            _editEdgeItem.Visible = _contextEdge != null;
            _deleteEdgeItem.Visible = _contextEdge != null;

            if (_contextVertex != null)
            {
                _editVertexItem.Text = $"Редактировать вершину '{_contextVertex.Name}'";
                _deleteVertexItem.Text = $"Удалить вершину '{_contextVertex.Name}'";
                _addEdgeFromVertex.Text = $"Добавить ребро от '{_contextVertex.Name}'";
            }

            if (_contextEdge != null)
            {
                _editEdgeItem.Text = $"Редактировать вес ({_contextEdge.Weight})";
                _deleteEdgeItem.Text = $"Удалить ребро {_contextEdge.Vertex1}-{_contextEdge.Vertex2}";
            }

            if (_contextVertex != null || _contextEdge != null)
            {
                _contextMenu.Show(pictureBox, location);
            }
            else
            {
                UpdateStatus("Кликните на вершину или ребро для редактирования");
            }
        }

        #endregion

        #region Методы добавления элементов

        private void AddVertexAt(Point location)
        {
            string name = "";

            while (true)
            {
                name = GetUserInput("Название вершины", "Введите название вершины:",
                    $"V{_graph.Vertices.Count + 1}");

                if (string.IsNullOrEmpty(name))
                {
                    _isAddingVertex = false;
                    btnAddVertex.BackColor = SystemColors.Control;
                    UpdateStatus("Добавление вершины отменено");
                    return;
                }

                // Валидация имени вершины
                if (ValidateVertexName(name, null))
                    break;
                // Если валидация не прошла, цикл продолжается
            }

            // Добавляем вершину
            _graph.AddVertex(name, location);
            pictureBox.Refresh();
            UpdateStatus($"Добавлена вершина '{name}'");

            _isAddingVertex = false;
            btnAddVertex.BackColor = SystemColors.Control;
        }

        private void HandleEdgeClick(Point location)
        {
            var clickedVertex = GetVertexAt(location);

            if (clickedVertex == null)
            {
                UpdateStatus("Кликните на вершину (в пределах круга)");
                return;
            }

            if (_selectedVertex == null)
            {
                _selectedVertex = clickedVertex.Name;
                pictureBox.Refresh();
                UpdateStatus($"Выбрана вершина '{_selectedVertex}'. Кликните на вторую вершину.");
                return;
            }

            if (_selectedVertex == clickedVertex.Name)
            {
                MessageBox.Show("Нельзя создать ребро из вершины в саму себя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _selectedVertex = null;
                pictureBox.Refresh();
                return;
            }

            // Проверка на существующее ребро
            if (_graph.Edges.Any(e =>
                (e.Vertex1 == _selectedVertex && e.Vertex2 == clickedVertex.Name) ||
                (e.Vertex1 == clickedVertex.Name && e.Vertex2 == _selectedVertex)))
            {
                MessageBox.Show($"Ребро между {_selectedVertex} и {clickedVertex.Name} уже существует!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _selectedVertex = null;
                pictureBox.Refresh();
                return;
            }

            // Запрос веса с валидацией
            while (true)
            {
                string weightStr = GetUserInput("Вес ребра",
                    $"Введите вес ребра {_selectedVertex} - {clickedVertex.Name}:", "1", true);

                if (string.IsNullOrEmpty(weightStr))
                {
                    _selectedVertex = null;
                    _isAddingEdge = false;
                    btnAddEdge.BackColor = SystemColors.Control;
                    pictureBox.Refresh();
                    UpdateStatus("Добавление ребра отменено");
                    return;
                }

                if (ValidateWeight(weightStr, out int weight))
                {
                    _graph.AddEdge(_selectedVertex, clickedVertex.Name, weight);
                    _isAddingEdge = false;
                    btnAddEdge.BackColor = SystemColors.Control;

                    pictureBox.Refresh();
                    UpdateStatus($"Добавлено ребро {_selectedVertex} - {clickedVertex.Name} ({weight})");
                    break;
                }
                // Если валидация не прошла, цикл продолжается
            }

            _selectedVertex = null;
            pictureBox.Refresh();
        }

        #endregion

        #region Методы валидации

        /// <summary>
        /// Валидация имени вершины
        /// </summary>
        /// <param name="name">Проверяемое имя</param>
        /// <param name="oldName">Старое имя (для редактирования, может быть null)</param>
        /// <returns>true если имя валидно, иначе false</returns>
        private bool ValidateVertexName(string name, string oldName)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Название вершины не может быть пустым или состоять только из пробелов!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Проверяем, что имя не занято другой вершиной (при редактировании исключаем саму себя)
            if (_graph.Vertices.Any(v => v.Name == name && (oldName == null || v.Name != oldName)))
            {
                MessageBox.Show($"Вершина с названием '{name}' уже существует! Введите другое название.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Валидация веса ребра
        /// </summary>
        /// <param name="weightStr">Строка с весом</param>
        /// <param name="weight">Выходной параметр с числовым значением</param>
        /// <returns>true если вес валиден, иначе false</returns>
        private bool ValidateWeight(string weightStr, out int weight)
        {
            weight = 0;

            if (string.IsNullOrWhiteSpace(weightStr))
            {
                MessageBox.Show("Вес не может быть пустым!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(weightStr, out weight))
            {
                MessageBox.Show("Введите корректное целое число!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (weight <= 0)
            {
                MessageBox.Show("Вес должен быть положительным числом (больше 0)!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        #endregion

        #region Вспомогательные методы

        private string GetUserInput(string title, string prompt, string defaultValue, bool onlyDigits = false)
        {
            using (var dialog = new Form())
            {
                dialog.Text = title;
                dialog.Size = new Size(400, 160);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var label = new Label
                {
                    Text = prompt,
                    Dock = DockStyle.Top,
                    Padding = new Padding(10, 15, 10, 5),
                    Height = 60,
                    AutoSize = false
                };

                var textBox = new TextBox
                {
                    Text = defaultValue,
                    Location = new Point(10, 55),
                    Size = new Size(365, 30),
                    Font = new Font("Arial", 11)
                };

                if (onlyDigits)
                {
                    textBox.KeyPress += (s, e) =>
                    {
                        // Разрешаем только цифры и Backspace
                        if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                        {
                            e.Handled = true;
                        }
                    };
                }

                var buttonPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 45,
                    Padding = new Padding(10)
                };

                var okButton = new Button
                {
                    Text = "OK",
                    Dock = DockStyle.Right,
                    Width = 80,
                    Height = 30,
                    DialogResult = DialogResult.OK
                };

                var cancelButton = new Button
                {
                    Text = "Отмена",
                    Dock = DockStyle.Right,
                    Width = 80,
                    Height = 30,
                    Margin = new Padding(5, 0, 5, 0),
                    DialogResult = DialogResult.Cancel
                };

                buttonPanel.Controls.Add(okButton);
                buttonPanel.Controls.Add(cancelButton);
                dialog.Controls.Add(buttonPanel);
                dialog.Controls.Add(textBox);
                dialog.Controls.Add(label);

                dialog.AcceptButton = okButton;
                dialog.CancelButton = cancelButton;

                if (dialog.ShowDialog() == DialogResult.OK)
                    return textBox.Text;

                return null;
            }
        }

        private void UpdateStatus(string message)
        {
            if (statusLabel != null)
                statusLabel.Text = message;
        }

        private void LoadSampleGraph()
        {
            _graph = new Graph();
            _mstEdges.Clear();
            _mstTotalWeight = 0;
            _selectedVertex = null;
            _isAddingEdge = false;
            _isAddingVertex = false;
            _isDragging = false;
            _draggedVertex = null;
            _contextVertex = null;
            _contextEdge = null;
            _hoveredVertex = null;
            _hoveredEdge = null;

            btnAddVertex.BackColor = SystemColors.Control;
            btnAddEdge.BackColor = SystemColors.Control;

            var locations = new Dictionary<string, Point>
            {
                {"a", new Point(100, 100)},
                {"b", new Point(300, 50)},
                {"c", new Point(500, 100)},
                {"d", new Point(650, 250)},
                {"e", new Point(500, 400)},
                {"f", new Point(300, 400)},
                {"g", new Point(100, 250)},
                {"h", new Point(250, 200)},
                {"i", new Point(450, 250)}
            };

            foreach (var loc in locations)
                _graph.AddVertex(loc.Key, loc.Value);

            var sampleEdges = new[]
            {
                ("a", "b", 4), ("a", "h", 8),
                ("b", "c", 8), ("b", "h", 11),
                ("c", "d", 7), ("c", "f", 4), ("c", "i", 2),
                ("d", "e", 9), ("d", "f", 14),
                ("e", "f", 10),
                ("f", "g", 2),
                ("g", "h", 1), ("g", "i", 6),
                ("h", "i", 7)
            };

            foreach (var (v1, v2, w) in sampleEdges)
                _graph.AddEdge(v1, v2, w);

            txtLog.Clear();
            pictureBox.Refresh();

            UpdateStatus($"Загружен пример графа из книги Кормена ({_graph.Vertices.Count} вершин, {_graph.Edges.Count} рёбер)");
        }

        #endregion
    }
}