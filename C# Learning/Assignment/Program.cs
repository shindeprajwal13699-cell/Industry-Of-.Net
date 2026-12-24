// class Sample{

//     static void Main()
//     {
//        System.Console.WriteLine("Enter a number: ");
//        int number = Convert.ToInt32(Console.ReadLine());
//        int result;

//        if(number <= 500){
//          result = 1000;
//        }
//        else{
//           int remainder = number % 1000;
          
//           if(remainder < 500){
//              result = number - remainder;
//           }
//           else{
//                result = number + (1000 - remainder);
//           }
//        }

//        System.Console.WriteLine("Result: " + result);
//     }
// }

// Days Hours Minutes and Seconds Calculator from seconds : 288970

class Sample{

    static void Main()
    {
        int seconds = 288970;

        int days = seconds / (24 * 3600);
        seconds %= (24 * 3600);
        int hours = seconds / 3600;
        seconds %= 3600;
        int minutes = seconds / 60;
        seconds %= 60;

        System.Console.WriteLine($"Days: {days}, Hours: {hours}, Minutes: {minutes}, Seconds: {seconds}");
    }
}