namespace Compnay_Annual_Revenue
{
    public partial class Form1 : Form
    {
        #region Variables

        Graphics g;

        // Company Name Data
        string vCompanyName;
        Color vCompanyColor;
        Brush vCompanyBrush;
        Point vCompanyPoint;
        // Company Title Data
        string vCompanyTitle;
        Color vCompanyTitleColor;
        Brush vCompanyTitleBrush;


        // grid data
        int vGridRows;
        int vGridColumns;
        int vGridCellWidth;
        int vGridCellHeight;
        int vGridStartX;
        int vGridStartY;
        Pen vGridPen;
        Font vGridFont;

        Brush vHeaderBrush;
        string[,] vGridData;
        Rectangle vRowsRect;

        // data for the chart
        int[] vChart_Xaxis_Data;
        int[] vChart_Yaxis_Data;

        int vChartStartX;
        int vChartStartY;

        Point vChartStartPoint;
        Point vChartEnd_Yaxis_Point;
        Point vChartEnd_Xaxis_Point;

        Pen vChartPen;
        Brush vChartBrush;
        Font vChartFont;


        Pen vBar_Pen;
        Color vChartColor;
        Brush vBar_Brush;


        #endregion
        public Form1()
        {
            InitializeComponent();
            g = this.CreateGraphics();
            intit_Form();
        }

        #region Functions
        
        private void intit_Form()
        {
            vCompanyName = "ABC Company";
            vCompanyTitle = " Annual Revenue";
            vCompanyColor = Color.Tomato;
            vCompanyBrush = new SolidBrush(vCompanyColor);

            vCompanyTitleColor = Color.Black;
            vCompanyTitleBrush = new SolidBrush(vCompanyTitleColor);

            // grid data initialization
            vGridRows = 10;
            vGridColumns = 2;
            vGridCellWidth = 100;
            vGridCellHeight = 30;
            vGridStartX = this.Width - 300;
            vGridStartY = vCompanyPoint.Y + 100;

            vGridPen = new Pen(Color.Black);
            vGridFont = new Font("Arial", 12);


            vHeaderBrush = new SolidBrush(Color.Violet);

            // chart data initialization
            vChart_Xaxis_Data = new int[] { 150, 170, 180, 175, 200, 250, 210, 240, 280, 140 };
            vChart_Yaxis_Data = new int[] { 1988, 1989, 1990, 1991, 1992, 1993, 1994, 1995, 1996, 1997 };

            vChartStartX = 50;
            vChartStartY = this.Height - 100;

            vChartStartPoint = new Point(vChartStartX, vChartStartY);
            vChartEnd_Yaxis_Point = new Point(vChartStartX, vChartStartY - 420);
            vChartEnd_Xaxis_Point = new Point(vChartStartX + 400, vChartStartY);

            vChartPen = new Pen(Color.Blue, 3);
            vChartColor = Color.Blue;
            vChartBrush = new SolidBrush(vChartColor);
            vChartFont = new Font("Arial", 12);

        }
        private void DrawCompanyName()
        {
            Font vCompanyFont = new Font("Arial", 24);
            SizeF vCompanySize = g.MeasureString(vCompanyName, vCompanyFont);
            vCompanyPoint = new Point((this.Width - (int)vCompanySize.Width) / 2, 20);
            g.DrawString(vCompanyName, vCompanyFont, vCompanyBrush, vCompanyPoint);
        }

        private void DrawCompanyTitle()
        {
            Font vCompanyTitleFont = new Font("Arial", 18);
            SizeF vCompanyTitleSize = g.MeasureString(vCompanyTitle, vCompanyTitleFont);

            Point vCompanyTitlePoint = new Point((this.Width - (int)vCompanyTitleSize.Width) / 2, vCompanyPoint.Y + 40);
            g.DrawString(vCompanyTitle, vCompanyTitleFont, vCompanyTitleBrush, vCompanyTitlePoint);
        }

        private void DrawGrid()
        {
            vGridData = new string[10, 2]
            {
                { "1988", "150" },
                { "1989", "170" },
                { "1990", "180" },
                { "1991", "175" },
                { "1992", "200" },
                { "1993", "250" },
                { "1994", "210" },
                { "1995", "240" },
                { "1996", "280" },
                { "1997", "140" }
            };

            // Draw headers

            // first we create a reacngles for the headers

            // now we start the header cells with x and add the width of the cell for the next cell
            Rectangle headerYearRect = new Rectangle(vGridStartX, vGridStartY, vGridCellWidth, vGridCellHeight);
            Rectangle headerAnnualRect = new Rectangle(vGridStartX + vGridCellWidth, vGridStartY, vGridCellWidth, vGridCellHeight);

            // draw the rectangles
            g.DrawRectangle(vGridPen, headerYearRect);
            g.DrawRectangle(vGridPen, headerAnnualRect);

            // draw the header text
            g.DrawString("Year", vGridFont, vHeaderBrush, headerYearRect);
            g.DrawString("Annual", vGridFont, vHeaderBrush, headerAnnualRect);

            // increase the y position for the next row
            vGridStartY += vGridCellHeight;
            var currentX = vGridStartX;
            for (int i = 0; i < vGridRows; i++)
            {
                for (int j = 0; j < vGridColumns; j++)
                {
                    vRowsRect = new Rectangle(vGridStartX, vGridStartY, vGridCellWidth, vGridCellHeight);
                    g.DrawRectangle(vGridPen, vRowsRect);
                    g.DrawString(vGridData[i, j], vGridFont, Brushes.Black, vRowsRect);
                    vGridStartX += vGridCellWidth;
                }
                vGridStartY += vGridCellHeight;
                vGridStartX = currentX;
            }

        }


        public void DrawChart()
        {
            // Draw Y axis
            g.DrawLine(vChartPen, vChartStartPoint, vChartEnd_Yaxis_Point);
            // Draw X axis
            g.DrawLine(vChartPen, vChartStartPoint, vChartEnd_Xaxis_Point);
            // Draw Y axis labels as years 

            List<Point> YearDataPoint = new List<Point>();
            var startY = vChartStartY - 10;

            for (int i = 0; i < vChart_Yaxis_Data.Length; i++)
            {
                g.DrawString(vChart_Yaxis_Data[i].ToString(), vChartFont, vChartBrush, vChartStartX - 50, startY - 10);
                YearDataPoint.Add(new Point(vChartStartX, startY));
                startY -= 40;
            }

            // Draw X axis labels as revenue
            List<Point> RevenueDataPoint = new List<Point>();
            var startX = vChartStartX + 10;
            for (int i = 0; i < vChart_Xaxis_Data.Length; i++)
            {
                g.DrawString(vChart_Xaxis_Data[i].ToString(), vChartFont, vChartBrush, startX - 10, vChartStartY + 10);
                RevenueDataPoint.Add(new Point(startX, vChartStartY));
                startX += 40;
            }

            // add bars to the chart
            for (int i = 0; i < vChart_Xaxis_Data.Length; i++)
            {
                // height from the point of the year to the point of the revenue
                int barHeight = Math.Abs(YearDataPoint[i].Y - RevenueDataPoint[i].Y);

                var vSize = new Size(4, barHeight);

                var barLinePoint = new Point(RevenueDataPoint[i].X, YearDataPoint[i].Y);
                Rectangle barRect = new Rectangle(barLinePoint, vSize);
                g.FillRectangle(vChartBrush, barRect);
                //g.DrawRectangle(vChartPen, barRect);

            }

        }

        #endregion
        #region Events

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawCompanyName();
            DrawCompanyTitle();

            DrawGrid();
            DrawChart();
        }

        #endregion

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch ((int)e.KeyChar)
            {
                case 2: // Blue
                    {
                        vChartColor = Color.Blue;
                        break;
                    }
                case 7: // Green
                    {
                        vChartColor = Color.Green;
                        break;
                    }
                case 18: // Red
                    {
                        vChartColor = Color.Red;
                        break;
                    }
            }
            vChartBrush = new SolidBrush(vChartColor);
            Invalidate();
        }
    }
}
