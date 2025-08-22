using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Hola Mundo");
        Console.WriteLine("Jhon Siles");
        // aprendiendo variables
        int edad = 17;
        // tipo de dato decimal
        double precio = 2.5;
        // tipo de dato texto
        string nombre = "jhon";
        // tipo de dato booleano - falso o verdad
        bool verdad = true;
        bool falso = false;
        
        // imprimendo las variables
        Console.WriteLine ($"La edad del compñero es: {edad} "); 
        Console.WriteLine ($"El precio de la salchipapa en dolar es: {precio} ");
        Console.WriteLine ($"Mi nombre es: {nombre} ");
        Console.WriteLine ($"Estoy esdudiando? : {verdad} ");
        Console.WriteLine ($"Estoy en casa? : {falso} ");

        // ingresando desde consola
        Console.WriteLine ("Ingrese el primer número: ");
        string dato1 =  Console.ReadLine();
        int dato_convertido  = int.Parse(dato1);
        Console.WriteLine ("Ingrese el segundo número: ");
        string dato2 = Console.ReadLine();
        int dato_convertido2 = int.Parse(dato2);

        // aplicando operaciones matematicas
        int sumando = dato_convertido + dato_convertido2 ;
        int restando = dato_convertido - dato_convertido2 ;
        double diviendo = (double)dato_convertido/dato_convertido2 ;
        int multiplicando = dato_convertido*dato_convertido2 ;
        int residuo = dato_convertido % dato_convertido2 ;

        // Imprimiendo los datos procesados
        Console.WriteLine($"La suma es: {sumando} ");
        Console.WriteLine($"La resta es: {restando} ");
        Console.WriteLine($"La division es: {diviendo} ");
        Console.WriteLine($"La multiplicacion es: {multiplicando} ");
        Console.WriteLine($"El residuo de la division es: {residuo} ");

        // calcular el valor total a pagar en un restaurante incluyendo la propina,
        // sabiendo que la propina puede ser cualquier procentaje

        Console.WriteLine ("Ingrese su cuenta: ");
        string cuenta =  Console.ReadLine();
        int cuenta_convertido  = int.Parse(cuenta);
        Console.WriteLine ("Ingrese porcentaje de propina: ");
        string propina = Console.ReadLine();
        int propina_convertido = int.Parse(propina);
        // procesando datos
        double propina_obtenida = (double)(propina_convertido/100)*cuenta_convertido;
        // total a pagar
        
        double total_pagar = (double)(cuenta_convertido + propina_obtenida) ;
        // imprimiendo el resultado
        
        Console.WriteLine($"La propina es: {propina_obtenida}, y el pago total es: {total_pagar} ");
        



    }
}
