using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XmasTree
{


    public partial class Form2 : Form
    {
        private List<Part> parts = new List<Part>(); // パーツのリスト

        private int maxLevel = 5; // 再帰レベル

        private Random random = new Random(); // 乱数発生用

        private System.Drawing.Font font = new System.Drawing.Font("Comic Sans MS", 64); // 文字描画フォント

        public Form2() // コンストラクタ
        {
            InitializeComponent();

            MakeData(); // データ作成処理呼出し
        }

        private void MakeData() // データ作成
        {
            for (int x = 0; x < 6; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    parts.Add(new Part(MakeData(x, y, x % 2), new Pen(Brushes.Lime, 3), false));
                }
            }
        }

        private Point[] MakeData(int x, int y, int mode) // データ作成(木)
        {
            int xx = x * 256;
            int yy = y * 400;

            if (mode == 0)
            {
                return [
                    new Point(xx, yy),
                    new Point(xx + 256, 400 + yy),
                    new Point(xx - 256, 400 + yy),
                ];
            }
            else
            {
                return [
                    new Point(xx, yy + 400),
                    new Point(xx + 256, yy),
                    new Point(xx - 256, yy),
                ];
            }
        }

        private void Form2_Paint(object sender, PaintEventArgs e) // 画面描画処理
        {
            var g = e.Graphics;

            foreach (Part p in parts)
            {
                DrawGasket(g, p.PP, p.Pen!, 0);
                DrawSGasket(g, p.PP, p.Pen!, p.WithSnow, 0);
            }
        }

        private void DrawSGasket(Graphics g, Point[] pp, Pen pen, bool withSnow, int level) // シェルピンスキーのギャスケットを描く
        {
            if (level == maxLevel) return; // 指定した再帰レベルに到達したら何もせずreturn

            // 3辺のそれぞれの中点を求める
            Point[] mp = new Point[3];
            for (int i = 1; i <= pp.Length; i++)
            {
                int idx1 = i - 1;
                int idx2 = i == pp.Length ? 0 : i;
                mp[i - 1] = GetMiddlePoint(pp[idx1], pp[idx2]);
            }
            DrawGasket(g, mp, pen, level);

            // 3頂点と中点を基に新たな三角形を3つ定義する
            Point[] pp1 = { pp[0], mp[0], mp[2] };
            Point[] pp2 = { mp[0], pp[1], mp[1] };
            Point[] pp3 = { mp[2], mp[1], pp[2] };

            // 定義した新たな三角形でシェルピンスキーのギャスケットを描く
            DrawSGasket(g, pp1, random.Next(0, 100) < 30 && withSnow ? Pens.White : pen, withSnow, level + 1);
            DrawSGasket(g, pp2, random.Next(0, 100) < 30 && withSnow ? Pens.White : pen, withSnow, level + 1);
            DrawSGasket(g, pp3, random.Next(0, 100) < 30 && withSnow ? Pens.White : pen, withSnow, level + 1);
        }

        private void DrawGasket(Graphics g, Point[] pp, Pen pen, int level) // 三角形を描く
        {
            g.DrawPolygon(pen, pp);
        }

        private Point GetMiddlePoint(Point p1, Point p2) // 中点を求める
        {
            return new Point(CalcAverage(p1.X, p2.X), CalcAverage(p1.Y, p2.Y));
        }

        private int CalcAverage(int v1, int v2) // 2値の平均を求める
        {
            return (int)((v1 + v2) / 2.0);
        }
    }
}
