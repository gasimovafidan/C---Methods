using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace MethodsC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1.Metod kitabın adını və müəllifini qəbul etsin. Etiketdə kitabın adı birinci sətirdə, müəllifi isə ikinci sətirdə göstərilsin.
            //Console.Write("Kitabin adini daxil edin:");
            //string name= Console.ReadLine();
            //Console.Write("Kitabin muellifini daxil edin:");
            //string author= Console.ReadLine();

            //void
            //PrintBookLabel(name, author);

            //return
            //string result= CreateBookLabel(name, author);
            //Console.WriteLine(result);
            #endregion

            #region 2.Metod bir məhsulun qiymətini və sayını qəbul edib sifarişin ümumi məbləğini hesablasın.
            //Console.Write("Mehsulun qiymetini daxil edin:");
            //decimal price = Convert.ToDecimal(Console.ReadLine());
            //Console.Write("Mehsulun sayini daxil edin:");
            //int count = Convert.ToInt32(Console.ReadLine());

            //void
            //PrintOrderTotal(price, count);

            //return
            //decimal result = CalculateTotal(price, count);
            //Console.WriteLine(result);
            #endregion

            #region 3.Metod günlərin sayını və hər gün yığılan məbləği qəbul etsin. Dövr vasitəsilə hər günün sonunda yığılan ümumi məbləği hesablasın.
            //Console.Write("Gunlerin sayini daxil edin:");
            //int days= Convert.ToInt32(Console.ReadLine());
            //Console.Write("Mebleg:");
            //int amount= Convert.ToInt32(Console.ReadLine());

            //void
            //PrintSavingsPlan(days, amount);

            //return
            //string plan= CreateSavingsPlan(days, amount);
            //Console.WriteLine(plan);
            #endregion

            #region 4.Metod bir şifrə qəbul etsin. Şifrə ən azı 8 simvoldan ibarətdirsə və içində ən azı bir rəqəm varsa, tələblərə uyğundur.
            //Console.Write("Sifreni daxil edin:");
            //string password= Console.ReadLine();

            //void
            //PrintPasswordResult(password);

            //return
            //bool result= IsValidPassword(password);
            //Console.WriteLine(result);
            #endregion

            #region 5.Metod tamaşaçıların yaşlarından ibarət massiv qəbul etsin. Biletin qiyməti yaşa görə dəyişir: 12 yaşdan kiçiklər üçün 4 AZN, 12–64 yaş aralığı üçün 8 AZN, 65 yaş və yuxarı üçün 6 AZN
            //Console.Write("Tamasaci sayini daxil edin:");
            //int n= Convert.ToInt32(Console.ReadLine());
            //int[] ages= new int[n];
            //for(int i=0; i < n; i++)
            //{
            //    Console.WriteLine($"{i+1}-ci tamasacinin yasini daxil edin:");
            //    ages[i]= Convert.ToInt32(Console.ReadLine());
            //}

            //void
            //PrintReceipt(ages);

            //return
            //decimal result= CalculateGroupTotal(ages);
            //Console.WriteLine($"Bilet sayi:{ages.Length}");
            //Console.WriteLine($"Yekun mebleg:{result}");
            #endregion

            #region 6.Metod ən azı bir elementi olan int[] massivini qəbul etsin. Elementlərin cəmini onların sayına bölərək ədədi ortanı hesablasın.Məsələn, [2, 3] üçün nəticə 2.5 olsun.
            //Console.Write("Massivin olcusunu daxil edin:");
            //int n= Convert.ToInt32(Console.ReadLine());
            //int[] numbers= new int[n];
            //for(int i=0; i<numbers.Length; i++)
            //{
            //    Console.Write($"{i+1}-ci elementi daxil edin:");
            //    numbers[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //void
            //PrintAverage(numbers);

            //return
            //double result= CalculateAverage(numbers);
            //Console.WriteLine(result);
            #endregion

            #region 7.Metod int[] massivi qəbul etsin. Nəticədə hər mənfi ədədin yerində 0 olsun. Məsələn, [-3,5, -1, 2] üçün nəticə[0, 5, 0, 2] olsun.
            //Console.Write("Massivin olcusunu daxil edin:");
            //int n= Convert.ToInt32(Console.ReadLine());
            //int[] numbers= new int[n];
            //for(int i=0; i<numbers.Length; i++)
            //{
            //    Console.Write($"{i + 1}-ci elementi daxil edin:");
            //    numbers[i]= Convert.ToInt32(Console.ReadLine());
            //}

            //void
            //PrintWithNegativesReplaced(numbers);

            //return
            //int[] result= ReplaceNegativesWithZero(numbers);
            //foreach(int i in result)
            //{
            //    Console.Write(i+", ");
            //}
            #endregion

            #region 8.Metod ən azı iki günün temperaturunu saxlayan int[] massivi qəbul etsin. İkinci gündən başlayaraq hər günün temperaturundan əvvəlki günün temperaturunu çıxsın. Məsələn, [18, 21, 19, 19] üçün nəticə[3, -2, 0] olsun.
            //Console.WriteLine("Massivin olcusunu daxil edin:");
            //int n= Convert.ToInt32(Console.ReadLine());
            //int[] temperatures= new int[n];
            //for(int i=0; i<temperatures.Length; i++)
            //{
            //        Console.Write($"{i + 1}-ci elementi daxil edin:");
            //        temperatures[i]= Convert.ToInt32(Console.ReadLine());
            //}

            //void
            //PrintTemperatureChanges(temperatures);

            //return
            //int[] result= GetTemperatureChanges(temperatures);
            //foreach(int i in result)
            //{
            //    Console.Write(i+", ");
            //}
            #endregion
        }
        #region 1
        //static void PrintBookLabel(string title, string author)
        //{
        //    Console.WriteLine(title);
        //    Console.WriteLine(author);
        //}

        //static string CreateBookLabel(string title, string author)
        //{
        //    return title + "-- " + author;
        //}
        #endregion

        #region 2
        //static void PrintOrderTotal(decimal p, int c)
        //{
        //    Console.WriteLine(p * c);
        //}

        //static decimal CalculateTotal(decimal p, int c)
        //{
        //    return p * c;
        //}
        #endregion

        #region 3
        //static void PrintSavingsPlan(int days, double dailyAmount)
        //{
        //    double total = 0;
        //    for (int i = 1; i <= days; i++)
        //    {
        //        total = total + dailyAmount;
        //        Console.WriteLine($"{i}-ci gun yigilan umumi mebleg:{total}");
        //    }
        //}

        //static string CreateSavingsPlan(int days, double dailyAmount)
        //{
        //    double total = 0;
        //    string result = "";
        //    for(int i=1;i<=days;i++)
        //    {
        //        total += dailyAmount;
        //        result=result+i+"-ci gun yigilan mebleg:"+total+" ";
        //    }
        //    return result;
        //}

        #endregion

        #region 4
        //static void PrintPasswordResult(string password)
        //{
        //    bool hasDigit= false;
        //    for(int i=0; i<password.Length; i++)
        //    {
        //        if (password[i]>='0' && password[i] <= '9')
        //        {
        //            hasDigit = true;
        //            break;
        //        }
        //    }
        //    if(password.Length>=8 && hasDigit)
        //    {
        //        Console.WriteLine("Sifre uygundur");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Sifre uygun deyil");
        //    }
        //}

        //static bool IsValidPassword(string password)
        //{
        //    bool hasDigit= false;
        //    for(int i=0; i<password.Length; i++)
        //    {
        //        if (password[i]>='0' && password[i] <= '9')
        //        {
        //            hasDigit = true;
        //            break;
        //        }

        //    }
        //    if (password.Length >= 8 && hasDigit)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        #endregion

        #region 5
        //static void PrintReceipt(int[] ages)
        //{
        //    int ticketCount = ages.Length;
        //    int total = 0;
        //    for(int i=0; i<ages.Length; i++)
        //    {
        //        if (ages[i] < 12)
        //        {
        //            total += 4;
        //        }
        //        else if (ages[i] <= 64)
        //        {
        //            total += 8;
        //        }
        //        else
        //        {
        //            total += 6;
        //        }
        //    }
        //    Console.WriteLine($"Bilet sayi:{ticketCount}");
        //    Console.WriteLine($"Yekun mebleg:{total}");
        //}

        //static decimal GetTicketPrice(int age)
        //{
        //    if (age < 12)
        //    {
        //        return 4m;
        //    }
        //    else if (age <= 64)
        //    {
        //        return 8m;
        //    }
        //    else
        //    {
        //        return 6m;
        //    }
        //}

        //static decimal CalculateGroupTotal(int[] ages)
        //{
        //    decimal total = 0;
        //    for(int i=0; i < ages.Length; i++)
        //    {
        //        total += GetTicketPrice(ages[i]);
        //    }
        //    return total;
        //}
        #endregion

        #region 6
        //static void PrintAverage(int[] arr)
        //{
        //    double sum = 0;
        //    double eo;
        //    for(int i=0; i<arr.Length; i++)
        //    {
        //        sum += arr[i];
        //    }
        //    eo=sum/arr.Length;
        //    Console.WriteLine(eo);
        //}

        //static double CalculateAverage(int[] arr)
        //{
        //    double sum = 0;
        //    for(int i=0; i<arr.Length; i++)
        //    {
        //        sum += arr[i];
        //    }
        //    return sum / arr.Length;
        //}
        #endregion

        #region 7
        //static void PrintWithNegativesReplaced(int[] arr)
        //{
        //    for(int i=0; i<arr.Length; i++)
        //    {
        //        if(arr[i] < 0)
        //        {
        //            arr[i] = 0;
        //        }
        //        Console.Write(arr[i]+", ");
        //    }

        //}

        //static int[] ReplaceNegativesWithZero(int[] arr)
        //{
        //    for(int i=0; i<arr.Length; i++)
        //    {
        //        if (arr[i] < 0)
        //        {
        //            arr[i] = 0;
        //        }

        //    }
        //    return arr;
        //}
        #endregion

        #region 8
        //static void PrintTemperatureChanges(int[] arr)
        //{
        //    for(int i=0; i<arr.Length-1; i++)
        //    {
        //        arr[i]= arr[i+1]-arr[i];
        //        Console.Write(arr[i]+", ");
        //    }
        //}

        //static int[] GetTemperatureChanges(int[] arr)
        //{
        //    int[] temp= new int[arr.Length-1];
        //    for (int i=0; i<arr.Length-1; i++)
        //    {
        //        temp[i] = arr[i + 1] - arr[i];
        //    }
        //    return temp;
        //}
        #endregion
    }
}
