using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace aplicatie_concurs
{
    public partial class Form2 : Form
    {
        bool orientat;
        List<string> listaAlgoritmiOrientati = new List<string> { "BFS", "DFS", "Plus-minus", "Dijkstra" };
        List<string> listaAlgoritmiNeorientati = new List<string> { "BFS", "DFS", "Dijkstra" };
        Graf graf;
        GrafLogic logica;
        int nextId;
        Nod nodStart = null;

        List<int> pasi = new List<int>();
        int pasulCurent = 0;
        HashSet<int> noduriVizitate = new HashSet<int>();

        public Form2(bool tip)
        {
            InitializeComponent();
            orientat = tip;
            graf = new Graf(orientat);
            logica = new GrafLogic(tip: orientat);
            if (orientat)
                label2.Text = "Graf orientat";
            else
                label2.Text = "Graf neorientat";
        }

        private void subItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem itemApasat = (ToolStripMenuItem)sender;
            string numeSelectat = itemApasat.Text;
            //aici apelam algoritmii (caut cu un foreach pe liste si vad ce si cum)
        }

        private void meniul()
        {
            selectareAlgoritmToolStripMenuItem.DropDownItems.Clear();
            if (orientat)
            {
                foreach (string nume in listaAlgoritmiOrientati)
                {
                    ToolStripMenuItem subItem = new ToolStripMenuItem(nume);
                    subItem.Click += (sender, e) =>
                    {
                        ToolStripMenuItem obiectApasat = (ToolStripMenuItem)sender;
                        MessageBox.Show("Ai selectat algoritmul: " + obiectApasat.Text);
                    };
                    selectareAlgoritmToolStripMenuItem.DropDownItems.Add(subItem);
                }
            }
            else
            {
                foreach (string nume in listaAlgoritmiNeorientati)
                {
                    ToolStripMenuItem subItem = new ToolStripMenuItem(nume);
                    subItem.Click += (sender, e) =>
                    {
                        ToolStripMenuItem obiectApasat = (ToolStripMenuItem)sender;
                        MessageBox.Show("Ai selectat algoritmul: " + obiectApasat.Text);
                    };
                    selectareAlgoritmToolStripMenuItem.DropDownItems.Add(subItem);
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            meniul();
        }

        void ActualizeazaDataGrid()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            int n = graf.noduri.Count;
            if (n == 0) return;

            // coloane
            for (int i = 0; i < n; i++)
                dataGridView1.Columns.Add(
                    graf.noduri[i].eticheta.ToString(),
                    graf.noduri[i].eticheta.ToString());

            // randuri
            for (int i = 0; i < n; i++)
            {
                DataGridViewRow rand = new DataGridViewRow();
                rand.HeaderCell.Value = graf.noduri[i].eticheta.ToString();

                object[] valori = new object[n];
                for (int j = 0; j < n; j++)
                    valori[j] = logica.ExistaMuchie(
                        graf.noduri[i].id,
                        graf.noduri[j].id) ? 1 : 0;

                rand.CreateCells(dataGridView1, valori);
                dataGridView1.Rows.Add(rand);
            }
        }

        void ForceDirectedLayout()
        {
            int n = graf.noduri.Count;
            if (n == 0) return;

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;
            float raza = 22f;

            Random rnd = new Random();
            double[] x = new double[n];
            double[] y = new double[n];

            for (int i = 0; i < n; i++)
            {
                double unghi = 2 * Math.PI * i / n;
                x[i] = w / 2 + (w / 3) * Math.Cos(unghi);
                y[i] = h / 2 + (h / 3) * Math.Sin(unghi);
            }

            double k = Math.Sqrt((w * h) / (double)n);
            double temperatura = w / 10.0;

            for (int iter = 0; iter < 400; iter++)
            {
                double[] dx = new double[n];
                double[] dy = new double[n];

                // REPULSIE
                for (int i = 0; i < n; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        double deltaX = x[i] - x[j];
                        double deltaY = y[i] - y[j];
                        double dist = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
                        if (dist < 0.01) dist = 0.01;

                        double forta = (k * k) / dist;
                        double fx = deltaX / dist * forta;
                        double fy = deltaY / dist * forta;

                        dx[i] += fx; dy[i] += fy;
                        dx[j] -= fx; dy[j] -= fy;
                    }
                }

                // ATRACTIE
                foreach (var m in graf.muchii)
                {
                    int i = graf.noduri.IndexOf(m.sursa);
                    int j = graf.noduri.IndexOf(m.destinatie);

                    double deltaX = x[i] - x[j];
                    double deltaY = y[i] - y[j];
                    double dist = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
                    if (dist < 0.01) dist = 0.01;

                    double forta = (dist * dist) / k;
                    double fx = deltaX / dist * forta;
                    double fy = deltaY / dist * forta;

                    dx[i] -= fx; dy[i] -= fy;
                    dx[j] += fx; dy[j] += fy;
                }

                // MUTARE
                for (int i = 0; i < n; i++)
                {
                    double depl = Math.Sqrt(dx[i] * dx[i] + dy[i] * dy[i]);
                    if (depl < 0.01) depl = 0.01;

                    x[i] += dx[i] / depl * Math.Min(depl, temperatura);
                    y[i] += dy[i] / depl * Math.Min(depl, temperatura);

                    x[i] = Math.Max(raza, Math.Min(w - raza, x[i]));
                    y[i] = Math.Max(raza, Math.Min(h - raza, y[i]));
                }

                temperatura *= 0.95;
            }

            // Aplica pozitiile noi
            for (int i = 0; i < n; i++)
            {
                graf.noduri[i].x = (float)x[i];
                graf.noduri[i].y = (float)y[i];
            }

            pictureBox1.Invalidate();
        }

        void CircularLayout()
        {
            int n = graf.noduri.Count;
            if (n == 0) return;

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;

            float razaCerc = Math.Min(w, h) / 2 - 50f;

            for (int i = 0; i < n; i++)
            {
                double unghi = 2 * Math.PI * i / n;
                graf.noduri[i].x = (float)(w / 2 + razaCerc * Math.Cos(unghi));
                graf.noduri[i].y = (float)(h / 2 + razaCerc * Math.Sin(unghi));
            }

            pictureBox1.Invalidate();
        }

        void BFSLayout()
        {
            int n = graf.noduri.Count;
            if (n == 0) return;

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;

            // pasul 1: BFS - gaseste nivelul fiecarui nod
            Dictionary<int, int> nivel = new Dictionary<int, int>();//retine pentru fiecare nod nivelul pe care va fi desenat
            Queue<int> coada = new Queue<int>();//primul intrat primul iesit!

            int idStart = graf.noduri[0].id;//lucrez cu id ul nodului
            coada.Enqueue(idStart);//il bag in coada
            nivel[idStart] = 0;//si ii dau nivelul 0 (ca-i primul)

            while (coada.Count > 0)
            {
                int back = coada.Dequeue();//il scot pe primul
                foreach (int vecin in logica.GetVecini(back))//ma duc pe vecinii lui
                {
                    if (!nivel.ContainsKey(vecin))//daca n are nivel
                    {
                        nivel[vecin] = nivel[back] + 1;//nivelul lui e nivelul tatalui + 1
                        coada.Enqueue(vecin);//il bag in coada si continui pana cand nu mai e nimic in ea (adica nu mai sunt noduri nevizitate)
                    }
                }
            }

            // noduri neconectate (daca graful nu e conex)
            foreach (Nod nod in graf.noduri)
                if (!nivel.ContainsKey(nod.id))
                    nivel[nod.id] = -1; // le punem separat

            // pasul 2: grupeaza nodurile pe nivele
            Dictionary<int, List<Nod>> peNivel = new Dictionary<int, List<Nod>>();
            foreach (Nod nod in graf.noduri)
            {
                int nv = nivel[nod.id];
                if (!peNivel.ContainsKey(nv))
                    peNivel[nv] = new List<Nod>();
                peNivel[nv].Add(nod);
            }

            // pasul 3: calculeaza pozitiile
            int nrNivele = 0;
            foreach (var key in nivel.Values)
                if (key > nrNivele) nrNivele = key;
            nrNivele++;

            float spatiuVertical = (h - 100f) / nrNivele;//distanta dintre randuri

            foreach (var kvp in peNivel)
            {
                int nv = kvp.Key;
                List<Nod> noduriPeNivel = kvp.Value;
                int cnt = noduriPeNivel.Count;

                float spatiuOrizontal = w / (cnt + 1f);//distanta dintre coloane

                for (int i = 0; i < cnt; i++)
                {
                    if (nv == -1) // neconectate, le punem jos
                    {
                        noduriPeNivel[i].x = spatiuOrizontal * (i + 1);
                        noduriPeNivel[i].y = h - 40f;
                    }
                    else
                    {
                        noduriPeNivel[i].x = spatiuOrizontal * (i + 1);
                        noduriPeNivel[i].y = 50f + nv * spatiuVertical;
                    }
                }
            }

            pictureBox1.Invalidate();
        }

        private Nod GasesteNod(Point p)
        {
            foreach (Nod n in graf.noduri)
            {
                float dx = n.x - p.X;
                float dy = n.y - p.Y;
                if (dx * dx + dy * dy <= 22 * 22)
                    return n;
            }
            return null;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            Nod nod = GasesteNod(e.Location);

            if (e.Button == MouseButtons.Left)
            {
                if (nod == null) // click pe gol -> nod nou
                {
                    Nod nou = new Nod();
                    nou.id = nextId++;
                    nou.eticheta = graf.noduri.Count + 1;
                    nou.x = e.X;
                    nou.y = e.Y;

                    graf.noduri.Add(nou);
                    logica.AdaugaNod(nou.id);
                }
                else // click pe nod -> incepe muchie
                {
                    nodStart = nod;
                }
            }

            if (e.Button == MouseButtons.Right)
            {
                if (nod != null)
                {
                    graf.muchii.RemoveAll(m =>
                m.sursa == nod || m.destinatie == nod);

                    graf.noduri.Remove(nod);
                    logica.StergeNod(nod.id);

                    // renumerotare etichete
                    for (int i = 0; i < graf.noduri.Count; i++)
                        graf.noduri[i].eticheta = i + 1;
                }
            }

            pictureBox1.Invalidate();
            ActualizeazaDataGrid();
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && nodStart != null)
            {
                Nod destinatie = GasesteNod(e.Location);

                if (destinatie != null && destinatie != nodStart)
                {
                    if (!logica.ExistaMuchie(nodStart.id, destinatie.id))
                    {
                        Muchie m = new Muchie();
                        m.sursa = nodStart;
                        m.destinatie = destinatie;

                        graf.muchii.Add(m);
                        logica.AdaugaMuchie(nodStart.id, destinatie.id);
                    }
                }

                nodStart = null;

                pictureBox1.Invalidate();
                ActualizeazaDataGrid();
            }
        }

        private void DeseneazaSageata(Graphics g, Nod sursa, Nod destinatie)
        {
            float raza = 22f;

            // directia muchiei
            float dx = destinatie.x - sursa.x;
            float dy = destinatie.y - sursa.y;
            double lungime = Math.Sqrt(dx * dx + dy * dy);
            if (lungime < 0.01) return;

            // normalizam
            float ux = (float)(dx / lungime);
            float uy = (float)(dy / lungime);

            // punctul unde linia atinge cercul destinatie
            float vx = destinatie.x - ux * raza;
            float vy = destinatie.y - uy * raza;

            // cele doua puncte ale sageții
            float lungimeSageata = 12f;
            float latimeSageata = 6f;

            float p1x = vx - ux * lungimeSageata + uy * latimeSageata;
            float p1y = vy - uy * lungimeSageata - ux * latimeSageata;

            float p2x = vx - ux * lungimeSageata - uy * latimeSageata;
            float p2y = vy - uy * lungimeSageata + ux * latimeSageata;

            g.FillPolygon(Brushes.Black, new PointF[]
            {
        new PointF(vx, vy),
        new PointF(p1x, p1y),
        new PointF(p2x, p2y)
            });
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (var m in graf.muchii)
            {
                g.DrawLine(Pens.Black, m.sursa.x, m.sursa.y,
                    m.destinatie.x, m.destinatie.y);
                if (orientat)
                    DeseneazaSageata(g, m.sursa, m.destinatie);
            }

            float raza = 22f;
            foreach (Nod n in graf.noduri)
            {
                Brush culoare = (n == nodStart) ? Brushes.Orange : Brushes.White;

                // cerc alb cu contur negru
                g.FillEllipse(culoare,
                    n.x - raza, n.y - raza,
                    raza * 2, raza * 2);

                g.DrawEllipse(Pens.Black,
                    n.x - raza, n.y - raza,
                    raza * 2, raza * 2);

                // eticheta in centru
                string text = n.eticheta.ToString();
                SizeF dim = g.MeasureString(text, Font);
                Font font = new Font("Arial", 10, FontStyle.Bold);
                g.DrawString(text, font, Brushes.Black,
                    n.x - dim.Width / 2,
                    n.y - dim.Height / 2);
            }
        }

        private void falFrumosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reseteaza()
        {
            graf = new Graf(orientat);
            logica = new GrafLogic(tip: orientat);
            nextId = 1;
            nodStart = null;
            pictureBox1.Invalidate();
            meniul();
            ActualizeazaDataGrid();
        }

        private void schimbaTipulDeGrafToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult drs = MessageBox.Show("Esti sigur?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drs == DialogResult.Yes)
            {
                orientat = !orientat;
                reseteaza();
                if (orientat)
                    label2.Text = "Graf orientat";
                else
                    label2.Text = "Graf neorientat";
            }
        }

        void IncarcaGrafPredefinit(string tip)
        {
            reseteaza();
            int w = pictureBox1.Width;
            int h = pictureBox1.Height;

            if (tip == "ciclu")
            {
                int n = 6;
                for (int i = 0; i < n; i++)
                {
                    double unghi = 2 * Math.PI * i / n;
                    Nod nod = new Nod();
                    nod.id = nextId++;
                    nod.eticheta = graf.noduri.Count + 1;
                    nod.x = (float)(w / 2 + (w / 3) * Math.Cos(unghi));
                    nod.y = (float)(h / 2 + (h / 3) * Math.Sin(unghi));
                    graf.noduri.Add(nod);
                    logica.AdaugaNod(nod.id);
                }
                for (int i = 0; i < n; i++)
                {
                    Nod sursa = graf.noduri[i];
                    Nod dest = graf.noduri[(i + 1) % n];
                    graf.muchii.Add(new Muchie { sursa = sursa, destinatie = dest });
                    logica.AdaugaMuchie(sursa.id, dest.id);
                }
            }
            else if (tip == "complet")
            {
                int n = 5;
                for (int i = 0; i < n; i++)
                {
                    double unghi = 2 * Math.PI * i / n;
                    Nod nod = new Nod();
                    nod.id = nextId++;
                    nod.eticheta = graf.noduri.Count + 1;
                    nod.x = (float)(w / 2 + (w / 3) * Math.Cos(unghi));
                    nod.y = (float)(h / 2 + (h / 3) * Math.Sin(unghi));
                    graf.noduri.Add(nod);
                    logica.AdaugaNod(nod.id);
                }
                for (int i = 0; i < n; i++)
                    for (int j = i + 1; j < n; j++)
                    {
                        graf.muchii.Add(new Muchie { sursa = graf.noduri[i], destinatie = graf.noduri[j] });
                        logica.AdaugaMuchie(graf.noduri[i].id, graf.noduri[j].id);
                    }
            }
            else if (tip == "arbore")
            {
                // arbore binar cu 7 noduri
                int[,] muchiiArbore = { { 0, 1 }, { 0, 2 }, { 1, 3 }, { 1, 4 }, { 2, 5 }, { 2, 6 } };
                PointF[] pozitii = {
            new PointF(w/2, 80),
            new PointF(w/3, 200), new PointF(2*w/3, 200),
            new PointF(w/5, 350), new PointF(2*w/5, 350),
            new PointF(3*w/5, 350), new PointF(4*w/5, 350)
        };
                for (int i = 0; i < 7; i++)
                {
                    Nod nod = new Nod();
                    nod.id = nextId++;
                    nod.eticheta = graf.noduri.Count + 1;
                    nod.x = pozitii[i].X;
                    nod.y = pozitii[i].Y;
                    graf.noduri.Add(nod);
                    logica.AdaugaNod(nod.id);
                }
                for (int i = 0; i < muchiiArbore.GetLength(0); i++)
                {
                    Nod sursa = graf.noduri[muchiiArbore[i, 0]];
                    Nod dest = graf.noduri[muchiiArbore[i, 1]];
                    graf.muchii.Add(new Muchie { sursa = sursa, destinatie = dest });
                    logica.AdaugaMuchie(sursa.id, dest.id);
                }
            }

            ActualizeazaDataGrid();
            pictureBox1.Invalidate();
        }

        private void cicluToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IncarcaGrafPredefinit("ciclu");
        }

        private void arboreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IncarcaGrafPredefinit("arbore");
        }

        private void completToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IncarcaGrafPredefinit("complet");
        }

        private void forceDirectedLayoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForceDirectedLayout();
        }

        private void circularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CircularLayout();
        }

        private void tipArboreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BFSLayout();
        }

        private void stergeGrafulToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reseteaza();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pasulCurent >= pasi.Count)
            {
                timer1.Stop();
                return;
            }

            noduriVizitate.Add(pasi[pasulCurent]);
            pasulCurent++;
            pictureBox1.Invalidate();
        }
    }
}
