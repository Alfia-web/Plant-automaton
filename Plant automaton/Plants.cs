using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_automaton
{

    public class Plant
    {
        public float height = 0;
        public virtual String GetInfo()
        {
            var str = String.Format("\nМой рост {0} см!", this.height);
            return str;
        }
    }
    public enum TreeType { хвойное, лиственное };
    public enum FlowerType { пион, роза, тюльпан, орхидея, хризантема,
    гербера, лилия, ирис,гортензия, альстромерия, гвоздика, ромашка};

    public class Flower : Plant
    {
        public int numberPetals;
        public string color;
        public FlowerType flowerType;

        public override String GetInfo()
        {
            var str =  "Я цветок (っ＾▿＾)💨";
            str += base.GetInfo();
            str += String.Format("\nУ меня {0} лепесточков ~", this.numberPetals);
            str += String.Format("\nЯ {0}", this.color);
            str += String.Format("\nА вообще я {0} ✿", this.flowerType);
            return str; 
        }

        public static Flower Generate()
        {
            var rnd = new Random();
            return new Flower
            {
                height = rnd.Next() % 101,
                numberPetals = rnd.Next() % 101,
                flowerType = (FlowerType)rnd.Next(12)
            };
        }
    };

    public class Shrub : Plant
    {
        public bool hasFlower;
        public int numberBranches;

        public override String GetInfo()
        {
            var str = "Я кустарник (>‿◠)✌";
            str += base.GetInfo();
            str += String.Format("\nУ меня правда {0} цветки/а ~", this.hasFlower);
            str += String.Format("\nИ у меня точно есть {0} веточек ≧◉◡◉≦", this.numberBranches);
            return str;
        }
    }

    public class Tree : Plant
    {
        public TreeType type = TreeType.хвойное;
        public float radius;

        public override String GetInfo()
        {
            var str = "Я деревооо (ɔ◔‿◔)ɔ ♥";
            str += base.GetInfo();
            str += String.Format("\nЯ {0} ~", this.type);
            str += String.Format("\nИ у меня радиус {0} см ☜", this.radius);
            return str;
        }
    }

}