using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Kruskal_sMSTAlgorithm;

namespace KruskalVisualizer
{
    public partial class Form1 : Form
    {
        // ── Fields ────────────────────────────────────────────────────────────
        private readonly GraphVisualizer _visualizer;
        private List<VisualEdge> _allVisualEdges = new();
        private List<VisualEdge> _mstVisualEdges = new();

        // Controls
        private readonly TextBox _edgeInput;
        private readonly Button  _loadBtn;
        private readonly Button  _stepBtn;
        private readonly Button  _runAllBtn;
        private readonly Button  _resetBtn;
        private readonly Label   _statusLabel;
        private readonly Label   _weightLabel;

        // ── Constructor ───────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();

            // ── Form settings ────────────────────────────────────────────────
            Text          = "Kruskal's MST Visualizer";
            Size          = new Size(1050, 740);
            MinimumSize   = new Size(800, 600);
            BackColor     = Color.FromArgb(20, 20, 32);
            ForeColor     = Color.White;
            StartPosition = FormStartPosition.CenterScreen;

            // ── Top input panel ──────────────────────────────────────────────
            var topPanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 115,
                BackColor = Color.FromArgb(26, 26, 42),
                Padding   = new Padding(14, 8, 14, 8)
            };

            var inputLabel = new Label
            {
                Text      = "Edges  —  one per line, format:   SOURCE  DEST  WEIGHT   (e.g.  A B 4)",
                ForeColor = Color.FromArgb(150, 160, 210),
                Font      = new Font("Segoe UI", 9f),
                AutoSize  = true,
                Location  = new Point(14, 10)
            };

            _edgeInput = new TextBox
            {
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical,
                Size        = new Size(610, 72),
                Location    = new Point(14, 32),
                BackColor   = Color.FromArgb(35, 35, 55),
                ForeColor   = Color.FromArgb(220, 230, 255),
                Font        = new Font("Consolas", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                // Default sample graph (classic 9-node textbook example)
                Text        = "A B 4\r\nA H 8\r\nB C 8\r\nB H 11\r\nC D 7\r\nC F 4\r\nC I 2\r\nD E 9\r\nD F 14\r\nE F 10\r\nF G 2\r\nG H 1\r\nG I 6\r\nH I 7"
            };

            _loadBtn   = MakeButton("Load Graph",   Color.FromArgb(45, 95, 195),  new Point(638, 32));
            _stepBtn   = MakeButton("Next Step  ▶", Color.FromArgb(35, 150, 80),  new Point(638, 72));
            _runAllBtn = MakeButton("Run All  ⏩",   Color.FromArgb(130, 70, 175), new Point(754, 32));
            _resetBtn  = MakeButton("Reset  ↺",     Color.FromArgb(155, 50, 50),  new Point(754, 72));

            _stepBtn.Enabled   = false;
            _runAllBtn.Enabled = false;
            _resetBtn.Enabled  = false;

            _loadBtn.Click   += OnLoadGraph;
            _stepBtn.Click   += OnStep;
            _runAllBtn.Click += OnRunAll;
            _resetBtn.Click  += OnReset;

            topPanel.Controls.AddRange(new Control[]
                { inputLabel, _edgeInput, _loadBtn, _stepBtn, _runAllBtn, _resetBtn });

            // ── Bottom status bar ────────────────────────────────────────────
            var bottomPanel = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 38,
                BackColor = Color.FromArgb(26, 26, 42)
            };

            _statusLabel = new Label
            {
                Text      = "Enter edges above and click  Load Graph.",
                ForeColor = Color.FromArgb(140, 160, 220),
                Font      = new Font("Segoe UI", 9.5f),
                AutoSize  = true,
                Location  = new Point(14, 11)
            };

            _weightLabel = new Label
            {
                Text      = "",
                ForeColor = Color.FromArgb(50, 215, 115),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                AutoSize  = true,
                Location  = new Point(520, 11)
            };

            bottomPanel.Controls.AddRange(new Control[] { _statusLabel, _weightLabel });

            // ── Graph visualizer (fills remaining space) ─────────────────────
            _visualizer = new GraphVisualizer { Dock = DockStyle.Fill };

            Controls.Add(_visualizer);
            Controls.Add(topPanel);
            Controls.Add(bottomPanel);
        }

        // ── Button factory ────────────────────────────────────────────────────
        private static Button MakeButton(string text, Color back, Point location)
        {
            return new Button
            {
                Text      = text,
                Size      = new Size(110, 34),
                Location  = location,
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
        }

        // ── Event handlers ────────────────────────────────────────────────────

        private void OnLoadGraph(object? sender, EventArgs e)
        {
            _allVisualEdges.Clear();
            _mstVisualEdges.Clear();

            // ── Parse input lines ────────────────────────────────────────────
            var lines = _edgeInput.Text
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            var graph = new Graph<string>();

            foreach (var line in lines)
            {
                var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3) continue;
                if (!int.TryParse(parts[2], out int weight)) continue;

                string src = parts[0].ToUpper();
                string dst = parts[1].ToUpper();

                graph.AddEdge(src, dst, weight);
                _allVisualEdges.Add(new VisualEdge(src, dst, weight));
            }

            if (_allVisualEdges.Count == 0)
            {
                SetStatus("⚠  No valid edges found.  Format:  A B 4", Color.FromArgb(220, 110, 40));
                return;
            }

            // ── Run Kruskal's algorithm (unchanged logic) ────────────────────
            var kruskal   = new KruskalAlgorithm<string>(graph);
            var mstResult = kruskal.FindMinimumSpanningTree();

            foreach (var algoEdge in mstResult.GetEdges())
            {
                // Match each algorithm result edge back to a VisualEdge instance
                var match = _allVisualEdges.FirstOrDefault(ve =>
                    (ve.Source == algoEdge.Source.Value && ve.Destination == algoEdge.Destination.Value
                  || ve.Source == algoEdge.Destination.Value && ve.Destination == algoEdge.Source.Value)
                  && ve.Weight == algoEdge.Weight);

                if (match != null)
                    _mstVisualEdges.Add(match);
            }

            // ── Hand data to visualizer ──────────────────────────────────────
            _visualizer.LoadGraph(_allVisualEdges);
            _visualizer.SetMstOrder(_mstVisualEdges);

            _stepBtn.Enabled   = true;
            _runAllBtn.Enabled = true;
            _resetBtn.Enabled  = true;

            int nodeCount = graph.GetVertices().Count;
            SetStatus(
                $"Graph loaded  —  {nodeCount} nodes,  {_allVisualEdges.Count} edges,  " +
                $"MST will have {_mstVisualEdges.Count} edges.  Press  Next Step  to begin.",
                Color.FromArgb(140, 160, 220));
            _weightLabel.Text = "";
        }

        private void OnStep(object? sender, EventArgs e)
        {
            _visualizer.StepForward(out var added);

            if (added != null)
            {
                SetStatus(
                    $"Step {_visualizer.StepsDone} / {_visualizer.TotalSteps}  —  Added:  {added}",
                    Color.FromArgb(50, 215, 115));
                _weightLabel.Text = $"MST weight so far:  {_visualizer.CurrentWeight}";
            }

            if (_visualizer.IsComplete)
                MarkComplete();
        }

        private void OnRunAll(object? sender, EventArgs e)
        {
            _visualizer.ShowAllMst();
            MarkComplete();
        }

        private void OnReset(object? sender, EventArgs e)
        {
            _visualizer.Reset();
            _stepBtn.Enabled   = true;
            _runAllBtn.Enabled = true;
            SetStatus("Graph reset.  Press  Next Step  to begin again.", Color.FromArgb(140, 160, 220));
            _weightLabel.Text = "";
        }

        private void MarkComplete()
        {
            _stepBtn.Enabled   = false;
            _runAllBtn.Enabled = false;
            int total = _mstVisualEdges.Sum(v => v.Weight);
            SetStatus($"✔  MST complete!   {_mstVisualEdges.Count} edges   |   Total weight: {total}",
                Color.FromArgb(50, 215, 115));
            _weightLabel.Text = $"Total MST weight:  {total}";
        }

        private void SetStatus(string text, Color color)
        {
            _statusLabel.Text      = text;
            _statusLabel.ForeColor = color;
        }
    }
}
