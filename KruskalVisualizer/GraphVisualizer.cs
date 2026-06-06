using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace KruskalVisualizer
{
    /// <summary>
    /// Custom Panel responsible for drawing the graph and highlighting MST edges step by step.
    /// </summary>
    public class GraphVisualizer : Panel
    {
        // ── State ────────────────────────────────────────────────────────────
        private List<VisualEdge>         _allEdges         = new();
        private List<VisualEdge>         _mstEdges         = new();
        private HashSet<VisualEdge>      _highlightedEdges = new();
        private Dictionary<string, PointF> _nodePositions  = new();

        // ── Visual constants ─────────────────────────────────────────────────
        private const float NODE_RADIUS    = 26f;
        private const float EDGE_NORMAL_W  = 1.8f;
        private const float EDGE_MST_W     = 4.5f;

        private static readonly Color ColBackground = Color.FromArgb(15, 15, 25);
        private static readonly Color ColNode        = Color.FromArgb(40, 70, 140);
        private static readonly Color ColNodeBorder  = Color.FromArgb(100, 150, 255);
        private static readonly Color ColEdgeNormal  = Color.FromArgb(65, 65, 95);
        private static readonly Color ColEdgeMst     = Color.FromArgb(50, 215, 115);
        private static readonly Color ColWeightNorm  = Color.FromArgb(170, 170, 210);

        // ── Public properties ────────────────────────────────────────────────
        public bool IsComplete    => _mstEdges.Count > 0 && _highlightedEdges.Count >= _mstEdges.Count;
        public int  StepsDone     => _highlightedEdges.Count;
        public int  TotalSteps    => _mstEdges.Count;
        public int  CurrentWeight => _mstEdges.Take(_highlightedEdges.Count).Sum(e => e.Weight);

        public GraphVisualizer()
        {
            DoubleBuffered = true;
            BackColor      = ColBackground;
            ResizeRedraw   = true;
        }

        // ── Public API ───────────────────────────────────────────────────────

        public void LoadGraph(List<VisualEdge> allEdges)
        {
            _allEdges         = allEdges;
            _mstEdges         = new List<VisualEdge>();
            _highlightedEdges = new HashSet<VisualEdge>();
            CalculateLayout();
            Invalidate();
        }

        public void SetMstOrder(List<VisualEdge> orderedMstEdges)
        {
            _mstEdges = orderedMstEdges;
        }

        /// <summary>Highlights the next MST edge. Returns false when already complete.</summary>
        public bool StepForward(out VisualEdge? addedEdge)
        {
            addedEdge = null;
            if (IsComplete) return false;

            addedEdge = _mstEdges[_highlightedEdges.Count];
            _highlightedEdges.Add(addedEdge);
            Invalidate();
            return true;
        }

        public void ShowAllMst()
        {
            _highlightedEdges = new HashSet<VisualEdge>(_mstEdges);
            Invalidate();
        }

        public void Reset()
        {
            _highlightedEdges.Clear();
            Invalidate();
        }

        // ── Layout ───────────────────────────────────────────────────────────

        private void CalculateLayout()
        {
            var nodes = _allEdges
                .SelectMany(e => new[] { e.Source, e.Destination })
                .Distinct()
                .OrderBy(n => n)
                .ToList();

            _nodePositions.Clear();
            int n = nodes.Count;
            if (n == 0) return;

            float cx = Math.Max(ClientSize.Width,  300) / 2f;
            float cy = Math.Max(ClientSize.Height, 300) / 2f;
            float r  = Math.Min(cx, cy) * 0.70f;

            for (int i = 0; i < n; i++)
            {
                double angle = 2 * Math.PI * i / n - Math.PI / 2;
                _nodePositions[nodes[i]] = new PointF(
                    cx + r * (float)Math.Cos(angle),
                    cy + r * (float)Math.Sin(angle));
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CalculateLayout();
        }

        // ── Painting ─────────────────────────────────────────────────────────

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (_allEdges.Count == 0)
            {
                DrawPlaceholder(g);
                return;
            }

            // 1. Non-MST edges (dim, behind everything)
            foreach (var edge in _allEdges)
                if (!_highlightedEdges.Contains(edge))
                    DrawEdge(g, edge, ColEdgeNormal, EDGE_NORMAL_W, false);

            // 2. MST edges highlighted on top
            foreach (var edge in _highlightedEdges)
                DrawEdge(g, edge, ColEdgeMst, EDGE_MST_W, true);

            // 3. Nodes on top of all edges
            foreach (var kvp in _nodePositions)
                DrawNode(g, kvp.Key, kvp.Value);
        }

        private void DrawPlaceholder(Graphics g)
        {
            const string msg = "Enter edges above and click  Load Graph";
            using var font  = new Font("Segoe UI", 13f, FontStyle.Italic);
            using var brush = new SolidBrush(Color.FromArgb(80, 110, 190));
            var sz = g.MeasureString(msg, font);
            g.DrawString(msg, font, brush,
                (ClientSize.Width  - sz.Width)  / 2f,
                (ClientSize.Height - sz.Height) / 2f);
        }

        private void DrawEdge(Graphics g, VisualEdge edge, Color color, float thickness, bool isMst)
        {
            if (!_nodePositions.TryGetValue(edge.Source,      out PointF src)) return;
            if (!_nodePositions.TryGetValue(edge.Destination, out PointF dst)) return;

            // Soft glow underneath MST edges
            if (isMst)
            {
                using var glow = new Pen(Color.FromArgb(50, color), thickness + 8f);
                glow.StartCap = LineCap.Round;
                glow.EndCap   = LineCap.Round;
                g.DrawLine(glow, src, dst);
            }

            using var pen = new Pen(color, thickness);
            pen.StartCap = LineCap.Round;
            pen.EndCap   = LineCap.Round;
            g.DrawLine(pen, src, dst);

            // Weight label — offset perpendicular so it doesn't sit on the line
            float mx  = (src.X + dst.X) / 2f;
            float my  = (src.Y + dst.Y) / 2f;
            float dx  = dst.Y - src.Y;
            float dy  = src.X - dst.X;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len > 0.001f) { dx /= len; dy /= len; }
            mx += dx * 13f;
            my += dy * 13f;

            string lbl = edge.Weight.ToString();
            using var lf = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var lb = new SolidBrush(isMst ? ColEdgeMst : ColWeightNorm);
            var sz = g.MeasureString(lbl, lf);
            g.DrawString(lbl, lf, lb, mx - sz.Width / 2f, my - sz.Height / 2f);
        }

        private void DrawNode(Graphics g, string name, PointF pos)
        {
            var rect = new RectangleF(
                pos.X - NODE_RADIUS, pos.Y - NODE_RADIUS,
                NODE_RADIUS * 2,     NODE_RADIUS * 2);

            // Drop shadow
            using var shadow = new SolidBrush(Color.FromArgb(55, 0, 0, 0));
            g.FillEllipse(shadow, rect.X + 4, rect.Y + 4, rect.Width, rect.Height);

            // Body
            using var fill = new SolidBrush(ColNode);
            g.FillEllipse(fill, rect);

            // Border — brighter if this node is part of a highlighted edge
            bool active = _highlightedEdges.Any(e => e.Source == name || e.Destination == name);
            using var border = new Pen(active ? ColEdgeMst : ColNodeBorder, active ? 2.5f : 1.8f);
            g.DrawEllipse(border, rect);

            // Node label
            using var font  = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var brush = new SolidBrush(Color.White);
            var sz = g.MeasureString(name, font);
            g.DrawString(name, font, brush,
                pos.X - sz.Width  / 2f,
                pos.Y - sz.Height / 2f);
        }
    }
}
