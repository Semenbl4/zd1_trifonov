using zd1_cat_trifonov;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Введите количество котов");
        int k =Convert.ToInt32(Console.ReadLine());//ввод количества
        for (int i=0;i<=k;i++)//созданние кол-ва объектов которые мы ввели выше
        {
            Console.Write("Введите имя: ");

            string name=Console.ReadLine();//ввод имени
            while(name.Length == 0)//проверка на пустоту строки
            {
                Console.WriteLine("Пустая строка, Введите имя");
                name = Console.ReadLine();
            }
            Cat cat=new Cat(name);//создание объекта
            while (cat.Name == null)//проверка на корректность ввода если будут цифры то попросит ввести еще раз
            {
                Console.WriteLine("Неккоректный ввод, Введите имя");
                name = Console.ReadLine();
                cat = new Cat(name);
            }
            Console.Write("Введите вес: ");
            double ves=Convert.ToDouble(Console.ReadLine());//ввод ввеса
            cat.Ves = ves;//присваивание значения
            cat.VesInfo();//показ веса
            cat.Meow();//мяяу
        }
        Console.ReadKey();
    }
}