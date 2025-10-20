using System.Windows.Forms;

namespace Curs3AI //vrem sa implementam operatorii genetici
{
    public partial class Form1 : Form //algoritm genetic static (se mai poate si messy)
    {
        static Random rnd = new Random();
        int n;
        float[,] A;
        float[] T;
        float[] solutieTest;
        List<float[]> popSolutii = new List<float[]>();
        List<float[]> popIntermediara = new List<float[]>();
        int Npopulatie = 1_000, Kpopulatie = 20;
        float x = 200;
        void ordPop()
        {
            popSolutii.Sort(delegate (
                float[] a, float[] b
            )
            { return FunctieAdecvPatrate(a).CompareTo(FunctieAdecvPatrate(b)); });
        }

        float[] clonePop(float[] p)
        {
            float[] res = new float[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                res[i] = p[i];
            }
            return res;
        }

        void selectPop() {
            popIntermediara.Clear();
            for (int i = 0; i < Kpopulatie; i++) {
                popIntermediara.Add(clonePop(popSolutii[i]));
            }
            popSolutii.Clear();
        }

        float[] incrucisare(float[] sol1, float[] sol2) 
        {
            int a = rnd.Next(1, sol1.Length-1);
            float[] res = new float[sol1.Length];
            for (int i = 0; i < sol1.Length; i++) {
                if (i < a) res[i] = sol1[i];
                else res[i] = sol2[i];
            }
            return res;
        }

        float[] mutatie(float[] sol1) {
            int a = rnd.Next(0, sol1.Length);
            float v = rnd.Next(-(int)x, (int)x+1);
            float[] res = new float[sol1.Length];
            for (int i = 0; i < sol1.Length; i++)
            {
                if (i != a) res[i] = sol1[i];
                else res[i] += v;
            }
            return res;
        }

        public void recombinare()
        {
            for (int i = 0; i < Npopulatie; i++) {
                int ix1, ix2;
                do
                {
                    ix1 = rnd.Next(Kpopulatie);
                    ix2 = rnd.Next(Kpopulatie);
                } while (ix1 == ix2);
                popSolutii.Add(mutatie(incrucisare(popIntermediara[ix1], popIntermediara[ix2])));
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        float[] initSol()
        {
            float[] v = new float[n];
            for (int i = 0; i < n; i++)
            {
                v[i] = rnd.Next(-200, 201);
            }
            return v;
        }

        float FunctieAdecv(float[] X)
        {
            float sg = 0;
            for (int j = 0; j < n; j++)
            {
                float sp = 0;
                for (int i = 0; i < n; i++)
                {
                    sp += A[j, i] * X[i] - T[j];

                }
                sg += Math.Abs(sp);
            }
            return sg;
        }

        float FunctieAdecvPatrate(float[] X)
        {
            float sg = 0;
            for (int j = 0; j < n; j++)
            {
                float sp = 0;
                for (int i = 0; i < n; i++)
                {
                    sp += A[j, i] * X[i] - T[j];

                }
                sg += sp * sp;
            }
            return sg;
        }

        public void Init()
        {
            TextReader load = new StreamReader(@"../../../DateIn.txt");
            List<string> data = new List<string>();
            string buffer;
            while ((buffer = load.ReadLine()) != null)
            {
                data.Add(buffer);
            }

            n = data.Count - 1;

            A = new float[data.Count - 1, data.Count - 1];
            T = new float[data.Count - 1];

            for (int i = 0; i < data.Count - 1; i++)
            {
                string[] local = data[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < data.Count - 1; j++)
                {
                    A[i, j] = float.Parse(local[j]);
                }
            }

            for (int i = 0; i < data.Count - 1; i++)
            {
                string buffer2 = "";
                for (int j = 0; j < data.Count - 1; j++)
                {
                    buffer2 += A[i, j] + " ";
                }
                listBox1.Items.Add(buffer2);
            }

            string[] buffer3 = data[data.Count - 1].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < data.Count - 1; i++)
            {
                T[i] = float.Parse(buffer3[i]);
            }

            foreach (float f in T)
            {
                listBox1.Items.Add(f);
            }

            solutieTest = new float[n];

        }

        void initPop()
        {
            for (int i = 0; i < Npopulatie; i++)
            {
                popSolutii.Add(initSol());
            }
        }

        void afisareSol(float[] v)
        {
            string buf = "";
            for (int i = 0; i < v.Length; i++)
            {
                buf += v[i] + " ";
            }
            buf += "[" + FunctieAdecvPatrate(v) + "]";
            listBox1.Items.Add(buf);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Init();
            initPop();
            for (int i = 0; i < 1000; i++)
            {
                ordPop();
                selectPop();
                recombinare();
                

                if (i % 10 == 0) {
                    listBox1.Items.Add(" ");
                    x -= 1;
                    for (int j = 0; j < 10; j++) afisareSol(popIntermediara[j]);
                }
            }
            listBox1.Items.Add("ultima: ");
            for (int j = 0; j < 10; j++) afisareSol(popIntermediara[j]);
        }
    }
}

