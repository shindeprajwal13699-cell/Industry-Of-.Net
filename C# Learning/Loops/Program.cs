using System;
using Oops;

class sample{

    Class1 class1 = new Class1();
    public sample(){
        class1.name = "Prajwal";
    }


    public static void Main(){
        sample sample = new sample();
        Console.WriteLine(sample.class1.name);
        for(int i=0;i<8; i++){
            int Count = 10;
          for( int j =1; j<=10;j++){
               if(i +1 <=3 && j!= 5 && j!=6){
                  Console.Write(j+" ");
               }
               else if(i+1>=4 && i+1<=5) {
                  Console.Write(Count-- +" ");
               }
               else if(i+1==6 && Count!=2 && Count!=1){
                Console.Write(Count-- +" ");
               }
               else if(i+1==7){
                  Console.Write(Count-- +" ");
               }
               else if(i+1==8){
                 Console.Write(j+" ");
               }
            
          }
          Console.WriteLine();
        }
    }
}
