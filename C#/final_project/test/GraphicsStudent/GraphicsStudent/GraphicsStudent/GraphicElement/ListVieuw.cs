using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GraphicsStudent.GraphicElement
{
    [ToolboxItem(true)] // Rend l'élément visible dans la boîte à outils
    [DesignerCategory("Code")] 
    public class ListViewAI : ListView
    {
        private Color borderColor = Color.MediumSlateBlue;
        private int borderRadius = 15;
        private Color backgroundColor = Color.White;
        private Color selectedItemColor = Color.LightBlue;

        // Propriétés pour personnaliser la couleur de la bordure, le rayon, et la couleur de sélection
        [Category("Custom Design")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; this.Invalidate(); }
        }

        [Category("Custom Design")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set { borderRadius = value < 1 ? 1 : value; this.Invalidate(); }
        }

        [Category("Custom Design")]
        public Color BackgroundColor
        {
            get { return backgroundColor; }
            set { backgroundColor = value; this.Invalidate(); }
        }

        [Category("Custom Design")]
        public Color SelectedItemColor
        {
            get { return selectedItemColor; }
            set { selectedItemColor = value; this.Invalidate(); }
        }

        public ListViewAI()
        {
            this.OwnerDraw = true;
            this.DoubleBuffered = true;
            this.View = View.Details;
            this.BackColor = backgroundColor;
            this.BorderStyle = BorderStyle.None;
        }

        protected override void OnDrawItem(DrawListViewItemEventArgs e)
        {
            if (e.Item.Selected)
            {
                e.Graphics.FillRectangle(new SolidBrush(selectedItemColor), e.Bounds);
            }
            else
            {
                e.Graphics.FillRectangle(new SolidBrush(backgroundColor), e.Bounds);
            }
            e.Graphics.DrawString(e.Item.Text, e.Item.Font, new SolidBrush(e.Item.ForeColor), e.Bounds);
            e.DrawFocusRectangle();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = GetRoundedPath(this.ClientRectangle, borderRadius))
            using (Pen penBorder = new Pen(borderColor, 2))
            {
                this.Region = new Region(path);
                e.Graphics.DrawPath(penBorder, path);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Rectangle arcRect = new Rectangle(rect.Location, new Size(diameter, diameter));

            path.AddArc(arcRect, 180, 90);
            arcRect.X = rect.Right - diameter;
            path.AddArc(arcRect, 270, 90);
            arcRect.Y = rect.Bottom - diameter;
            path.AddArc(arcRect, 0, 90);
            arcRect.X = rect.Left;
            path.AddArc(arcRect, 90, 90);

            path.CloseFigure();
            return path;
        }

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            using (SolidBrush backBrush = new SolidBrush(borderColor))
            using (SolidBrush foreBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
                e.Graphics.DrawString(e.Header.Text, e.Font, foreBrush, e.Bounds, StringFormat.GenericDefault);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}
