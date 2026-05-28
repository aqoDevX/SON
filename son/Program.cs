namespace son
{
    internal class Program
    {
        static void Main(string[] args)
        {
              //1  
                 
        {
            static void Main (string[] args)
            {

                int[] arr = { 5, -4, 8, -1, -9 };


                Duzelt(arr);



                for (int i = 0; i < arr.Length; i++)
                {

                    Console.WriteLine(arr[i]);

                }

            }



            static void Duzelt(int[] arr)
            {

                for (int i = 0; i < arr.Length; i++)
                {

                    if (arr[i] < 0)
                    {

                        arr[i] = arr[i] * -1;

                    }

                }

            }

        }

            //2
            static void Main1(string[] args)
            {

                string soz = "salam";

                bool cavab = Yoxla(soz);

                Console.WriteLine(cavab);

            }



            static bool Yoxla(string soz)
            {

                string yeni = soz.Replace("a", "");


                if (soz != yeni)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

        }

        //6 

        static void Main6(string[] args)
        {

            int[] arr = { 10, 20, 30, 40 };

            double orta = Ortalama(arr);

            Console.WriteLine(orta);

        }



    

        static double Ortalama(int[] arr)
        {

            int cem = 0;


            for (int i = 0; i < arr.Length; i++)
            {

                cem = cem + arr[i];

            }


            double orta = cem / arr.Length;

            return orta;

        }



    }
}
