using System;

namespace degisken
{
    class Program
    {
        static void Main(string[] args)
        {
            byte b = 5; //1 byte
            sbyte c = 5; //1 byte
            short sshort = 5; // 2 byte

            char ch = '2';          //2 byte
            string s = "Aybike";    //Sınırsız

            bool b1 = true;
            bool b2 = false;

            DateTime dt = DateTime.Now;

            Console.WriteLine(dt);

            object o1 = "x";         //string
            object o2 = 'y';        //char
            object o3 = 4;         //int
            object o4 = 5.3;      //decimal


            //String İfadeler
            string st1 = "";
            string st2 = null;
            string st3 = string.Empty;
            string st4 = "Aybike Akgöbek";
            string ad = "Aybike";
            string soyad = "Akgöbek";
            string TamAd = ad + " " + soyad;


            //integar tanımlama işlmeleri
            int i1 = 5;
            int i2 = 3;
            int i3 = i1 * i2;

            //Değişken Dönüşümleri
            string st5 = "20";
            int i4 = 20;

            string YeniDeger = st5 + i4.ToString();
            Console.WriteLine(YeniDeger);                   //2020 yazıyor

            int YeniDeger2 = i4 + Convert.ToInt32(st5);
            Console.WriteLine(YeniDeger2);                  //40 yazıyor

            int YeniDeger3= i4 + int.Parse(st5);            
            Console.WriteLine(YeniDeger3);                  //40 yazıyor

            string datetime = DateTime.Now.ToString("dd/MM/yyyy");
            Console.WriteLine(datetime);

            string hour = DateTime.Now.ToString("HH:mm");
            Console.WriteLine(hour);


            Console.WriteLine("Hello Word");
            string value=Console.ReadLine();
            Console.WriteLine(value);





        }
    }
}
