namespace Plant_automaton
{
    public partial class Form1 : Form
    {
        List<Plant> plantsList = new List<Plant>();

        public Form1()
        {
            InitializeComponent();
            ShowInfo();
        }

        private void btnRefill_Click(object sender, EventArgs e)
        {
            this.plantsList.Clear();
            var rnd = new Random();
            for (var i = 0; i < 10; i++)
            {
                switch (rnd.Next() % 3)
                {
                    case 0:
                        this.plantsList.Add(new Flower
                        {
                            height = rnd.Next() % 101
                        });
                        break;
                    case 1:
                        this.plantsList.Add(new Shrub
                        {
                            height = rnd.Next() % 101
                        });
                        break;
                    case 2:
                        this.plantsList.Add(new Tree
                        {
                            height = rnd.Next() % 101
                        });
                        break;
                }
            }
            ShowInfo();
        }

        private void ShowInfo()
        {
            int flowersCount = 0;
            int shrubsCount = 0;
            int treesCount = 0;

            foreach (var plant in this.plantsList)
            {
                if (plant is Flower)
                {
                    flowersCount += 1;
                }
                else if (plant is Shrub)
                {
                    shrubsCount += 1;
                }
                else if (plant is Tree)
                {
                    treesCount += 1;
                }
            }

            txtInfo.Text = "Цветок\tКустарник\tДерево";
            txtInfo.Text += "\n";
            txtInfo.Text += String.Format("{0}\t{1}\t\t{2}", flowersCount, shrubsCount, treesCount);
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            if (this.plantsList.Count == 0)
            {
                txtOut.Text = "Тут только пустота";
                return;
            }

            var plant = this.plantsList[0];
            this.plantsList.RemoveAt(0);

            //if (plant is Flower)
            //{
            //    txtOut.Text = "Цветок (っ＾▿＾)💨";
            //}
            //else if (plant is Shrub) {
            //    txtOut.Text = "Кустарник (>‿◠)✌";
            //}
            //else if (plant is Tree)
            //{
            //    txtOut.Text = "Деревооо (ɔ◔‿◔)ɔ ♥";
            //}
            txtOut.Text = plant.GetInfo();
            ShowInfo();
        }
    }
}
