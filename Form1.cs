namespace Alberi_WinForm
{
    public partial class Form1 : Form
    {
        Dictionary<string, TreeNode> nodi = new Dictionary<string, TreeNode>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLeggi_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            nodi.Clear();

            string path = txtPercorsoFile.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show($"File: {path} non trovato");
                return;
            }

            foreach (string riga in File.ReadAllLines(path))
            {
                if (string.IsNullOrEmpty(riga))
                    continue;

                string[] parti = riga.Split(';');

                if (parti.Length != 2)
                    continue;

                string padre = parti[0];
                string figlio = parti[1];

                if (!nodi.ContainsKey(padre))
                    nodi[padre] = new TreeNode(padre);

                if (!nodi.ContainsKey(figlio))
                    nodi[figlio] = new TreeNode(figlio);

                TreeNode nodoPadre = nodi[padre];
                TreeNode nodoFiglio = nodi[figlio];

                if (nodoFiglio != nodoPadre && nodoFiglio.Parent == null)
                    nodoPadre.Nodes.Add(nodoFiglio);
            }

            // Aggiungiamo i nodi radice alla TreeView
            foreach (var nodo in nodi.Values)
            {
                if (nodo.Parent == null)
                    treeView1.Nodes.Add(nodo);
            }

            treeView1.ExpandAll();
        }
    }
}
