using System;
using System.Drawing;
using System.Windows.Forms;

namespace FreelancePlatform
{
    public class CustomDateTimePicker : DateTimePicker
    {
        public CustomDateTimePicker()
        {
            // Allow custom drawing
            SetStyle(ControlStyles.UserPaint, true);

            // Colors
            BackColor = Color.DarkSlateBlue;
            ForeColor = Color.White;

            // Font
            Font = new Font(
                "Times New Roman",
                18F,
                FontStyle.Bold
            );

            // Date format
            Format = DateTimePickerFormat.Long;

            // Size
            Size = new Size(513, 42);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // -----------------------------
            // 1. Draw background
            // -----------------------------
            using (SolidBrush backgroundBrush =
                   new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(
                    backgroundBrush,
                    ClientRectangle
                );
            }

            // -----------------------------
            // 2. Get selected date
            // -----------------------------
            string dateText = Value.ToString(
                "dd MMMM yyyy"
            );

            // -----------------------------
            // 3. Draw date text
            // -----------------------------
            Rectangle textArea = new Rectangle(
                10,
                0,
                Width - 50,
                Height
            );

            TextRenderer.DrawText(
                e.Graphics,
                dateText,
                Font,
                textArea,
                ForeColor,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter
            );

            // -----------------------------
            // 4. Draw dropdown arrow
            // -----------------------------
            int arrowCenterX = Width - 22;
            int arrowCenterY = Height / 2;

            Point[] arrowPoints =
            {
                new Point(
                    arrowCenterX - 6,
                    arrowCenterY - 3
                ),

                new Point(
                    arrowCenterX + 6,
                    arrowCenterY - 3
                ),

                new Point(
                    arrowCenterX,
                    arrowCenterY + 4
                )
            };

            using (SolidBrush arrowBrush =
                   new SolidBrush(Color.White))
            {
                e.Graphics.FillPolygon(
                    arrowBrush,
                    arrowPoints
                );
            }

            // -----------------------------
            // 5. Draw white border
            // -----------------------------
            ControlPaint.DrawBorder(
                e.Graphics,
                ClientRectangle,
                Color.White,
                ButtonBorderStyle.Solid
            );
        }

        protected override void OnValueChanged(EventArgs eventargs)
        {
            base.OnValueChanged(eventargs);

            // Redraw when a new date is selected
            Invalidate();
        }
    }
}