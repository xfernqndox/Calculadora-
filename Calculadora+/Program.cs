// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ingrese el primero numero: ");
int numero1 = int.Parse(Console.ReadLine());
System.Console.WriteLine("Ingrese el segundo numero: ");
int numero2 = int.Parse(Console.ReadLine());

int opcion = 0;
while(opcion!=5)
{
System.Console.WriteLine("Elija una operacion: ");
System.Console.WriteLine("1.Sumar ");
System.Console.WriteLine("2.Restar ");
System.Console.WriteLine("3.Multiplicar ");
System.Console.WriteLine("4.Dividir ");
System.Console.WriteLine("5.Salir ");

opcion=int.Parse(Console.ReadLine());
    switch(opcion)
{
    case 1:
    System.Console.WriteLine("La suma es "+ (numero1+numero2));
    break;
    case 2:
    System.Console.WriteLine("La resta es " + (numero1-numero2));
    break;
    case 3:
    System.Console.WriteLine("La multiplicacion es " + (numero1*numero2));
    break;
    case 4:
    System.Console.WriteLine("La divicion es " + (numero1/numero2));
    break;
    case 5:
    System.Console.WriteLine("Gracias por usar la calculadora");
    break;
}

}




