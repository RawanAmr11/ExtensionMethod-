using System;
using System.Reflection.Metadata.Ecma335;

class Program
{
    static void Main()
    {   
        //extenison methods 
        int x = 5;
        Console.WriteLine(x.isGreater(10));


        string text = "120";
        Console.WriteLine(text.IsNumber());

        var Message = "Welcome to our very fisrt web session";
        Console.WriteLine(Message.Length); // length de  built-in property msh function 
        Console.WriteLine(Message.WordCount());

        DateTime today = DateTime.Now;
        bool res = today.WeekendDAY();
        Console.WriteLine(res);


        //Anonymous object 

        Person p = new Person();
        p.Name = "Rawan";
        p.Age = "25";

        Person p1 = new Person();
        p1.Name = "Adel";
        p1.Age = "18";

        //same as 

        var person = new { Name = "Rawan", Age = "Msh h2oloko brdo" }; 
         Console.WriteLine(person.Name);
        //  عملت كلاس لوحدي ف الخلفية بس ملوش اسم 
        // I have to use (var) لأن الكلاس ملوش اسم
        // الvalues read only , I can't change it  بعد ما اعملها 
        // بنستخدمها كتير ف  LINQ ودة اهم استخدام ليها 

     #region Lambda expression  

        Func<int, int> square = x => x * x;

        Console.WriteLine(square(5));
         
        //add two numbers
        Func<int, int, int> add = (x, y) => x + y;

        Console.WriteLine(add(3, 4)); 
       
       //bool 

        Func<int, bool> isEven = x => x % 2 == 0;

        Console.WriteLine(isEven(6));

        //without parameters
        Action greet = () => Console.WriteLine("Hello");

        greet(); 

        //aktar mn sentence 
        Func<int, int, int> multiply = (x, y) =>
        {
            int result = x * y;
            return result;
        };

        Console.WriteLine(multiply(3, 4)); 

        //lambda with list 

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        numbers.ForEach(n => Console.WriteLine(n));

        #endregion

    }
}

#region ExtentionMethods
static class ExtensionMethods
{
    public static bool isGreater(this int no1, int no2)
    {
        return no1 > no2;
    } 

    public static bool IsNumber(this string text)
    {
        return int.TryParse(text, out int n);
    }


    public static int WordCount (this string text)
    {
        if(!string.IsNullOrEmpty(text))
        {
            string[] words= text.Split(' ');
            return words.Length;
        } 
        return 0;
    }

    public static bool WeekendDAY(this DateTime date)
    {

        return date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday;
    }

}
#endregion


#region Anonymous object 
class Person
{
    public string Name { get; set; }
    public string Age { get; set; }
}

#endregion


