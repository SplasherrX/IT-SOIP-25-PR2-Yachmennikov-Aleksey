namespace ConsoleApp3
{
    internal class Program
    {
        unsafe static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //int number = 99;
            //int* ptr = &number; //Указатель на переменную 
            ///*
            // & - Взять адресс ячейки ОЗУ
            //* - Подставить адрес взятый &
            //* ptr = pointer - Указатель (переменная для адреса)
            // */
            //Console.WriteLine($"Значение  : {number}");
            //Console.WriteLine($"Адресс : {(ulong)ptr:X}");
            //Console.WriteLine($"Значение через указатель : {*ptr}"); // :X - TO HEX

            //*ptr = 100; //Разыменовывыние или получение доступа к значению
            //Console.WriteLine($"Новое значение переменной : {number}");


            //int** ptr2 = &ptr; //Указатель на указатель
            //Console.WriteLine($"Указатель на указатель : {**ptr2}");
            //**ptr2 = 67;
            //Console.WriteLine($"Исходная переменная : {number}");

            //int[] array = { 1, 2, 3, 4, 5 };
            //fixed (int* arrayptr = array)
            //{
            //    for (int i = 0; i < array.Length; i++)
            //    {
            //        Console.WriteLine($"Элемент {i}: *(p + {i}) = {*arrayptr + i}");
            //        *(arrayptr +  i) *=2;
            //    }
            //    Console.WriteLine($"Массив после изменений : {string.Join(",",array)}");
            //}

            //Console.ReadKey();

            /*
            int[] numbers = { 1, 2, 3, 4, 5 };

            Console.WriteLine($"До: {string.Join(",", numbers)}");

            fixed (int* p = numbers)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    *(p + i) += 10;
                }
            }
            Console.WriteLine($"После: {string.Join(",", numbers)}");
            */
            

            int x = 50;
            int* p = &x;
            int** pp = &p;

            Console.WriteLine($"Адреесс x : {(ulong)&x:X}");
            Console.WriteLine($"Адресс p : {(ulong)p:X}");
            Console.WriteLine($"Значение x до : {x}");
            **pp = 999;
            Console.WriteLine($"Значение x после изменения через **pp : {**pp}");

            Console.ReadLine();
        }
    }
}
