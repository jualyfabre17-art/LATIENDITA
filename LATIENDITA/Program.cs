//Jualy Fabre
//productos
using System.Drawing;

Console.WriteLine("Bienvenido a la TIENDITA, todo en un solo lugar...");
string[] products = new string[] {"Lechoza", "Pan  ", "Leche"};
int ganancias = 0;
int totalVentas = 0;
int[] price = {85, 95, 100 };
int[] stock = { 15, 60, 100 };
bool continuar = true;
int stockx = stock[0];
int stock2 = stock[1];
int stock3 = stock[2];
int gain = 0;
int gain2 = 0;
int gain3 = 0;
//interaccion con el programa
do {
    Console.WriteLine(" ");
    Console.WriteLine("Ingrese el numero de la opcion");
    Console.WriteLine("1.Mostrar productos");
    Console.WriteLine("2.Vender producto");
    Console.WriteLine("3.Reabastecer inventario");
    Console.WriteLine("4.Reporte de ganancias");
    Console.WriteLine("5.Salir de la app");
    Console.Write(">");
    string opt = Console.ReadLine(); 

    switch (opt)
    {
        case "1":
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"{"Productos",-12} | {products[0],-13} | {products[1],-13} | {products[2],-13}|");
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();

            Console.WriteLine($"{"Precio",-12} | {price[0],-10} RD$| {price[1],-10} RD$| {price[2],-10}RD$|");
            Console.WriteLine($"{"Restante",-12} | {stock[0],-13} | {stock[1],-13} | {stock[2],-13}|");
            Console.WriteLine($"{"Ganancias",-12} | {gain,-13} | {gain2,-13} | {gain3,-13}|");

            for (int i = 0; i < products.Length; i++)
            {
                if (stock[i] <= 3)
                {
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{products[i],-12} | {stock[i],-13} | [STOCK BAJO]");
                    Console.ResetColor();
                }

            }
            break;
        case "2":
            Console.Write("Ingrese el nombre del producto ->");
            string name = Console.ReadLine().ToLower();
            Console.Write("Cuantos va a llevar? ->");
            int count = int.Parse(Console.ReadLine());
            do {
                
                if (name == "lechoza")
                {
                    if (count > stock[0])
                    {
                        Console.WriteLine($"No hay suficiente stock, stock actual: {stock[0]}");
                    }
                    else
                    {
                        Console.WriteLine($"Elegiste {products[0]}");
                        Console.WriteLine($"Cantidad: {count}");

                        stock[0] -= count;

                        gain += 85 * count;

                        ganancias += gain;
                        totalVentas++;
                        Console.WriteLine($"Venta exitosa. Stock restante: {stock[0]}");
                        Console.WriteLine($"Ganancia de esta operación: {85 * count} pesos");

                        break; 
                    }
                }
                else if (name == "pan") 
                {
                    if(count > stock[1])
                    {
                        Console.WriteLine($"No hay suficiente stock, stock actual: {stock2}");
                    }
                    else { 
                    Console.WriteLine($"Elegiste {products[1]}");
                    Console.WriteLine($"Cantidad {count}");
                        stock[1] -= count;

                        gain2 += 95 * count;

                        ganancias += gain2;
                        totalVentas++;
                        Console.WriteLine($"Venta exitosa. Stock restante: {stock[1]}");
                        Console.WriteLine($"Ganancia de esta operación: {95 * count} pesos");
                    }
                    break;
                }
                else if (name == "leche")
                { 
                    if(count > stock[2])
                    {
                        Console.WriteLine($"No hay suficiente stock, stock actual: {stock3}");
                    }
                    else { 
                    Console.WriteLine($"Elegiste {products[2]}");
                    Console.WriteLine($"Cantidad {count}");
                        stock[2] -= count;

                        gain3 += 100 * count;

                        ganancias += gain3;
                        totalVentas++;
                        Console.WriteLine($"Venta exitosa. Stock restante: {stock[2]}");
                        Console.WriteLine($"Ganancia de esta operación: {100 * count} pesos");
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("Esa opcion no existe, verifique el listado de productos");
                    break;
                }
               
            } while (true);
            break;
            case "3":
            Console.Write("Ingrese el producto que va a reabastecer ->");
            string rehab = Console.ReadLine().ToLower();
            Console.Write("Ingrese la cantidad ->");
            int cant = int.Parse(Console.ReadLine());

            if (rehab == "lechoza")
            {
                 stock[0] +=cant ;
                Console.WriteLine($"{products[0]} reabastecida correctamente");
            }
            else if (rehab == "pan")
            {
                stock[1] += cant;
                Console.WriteLine($"{products[1]} reabastecido correctamente");
            }
            else if(rehab == "leche")
            {
                stock[2] += cant;
                Console.WriteLine($"{products[2]} reabastecida correctamente");
            }
            break;
        //REPORTE DE GANANCIAS
        case "4":
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine($"[Ganancias] | {ganancias,-12} |");
            Console.WriteLine($"[Ventas]    |  {totalVentas,-11} |");
            Console.ResetColor();
            break;
        case "5":
            
            Console.WriteLine("Desea salir? (Si-No)");
            string userOpt =Console.ReadLine().ToLower();

            if(userOpt == "si")
            {
                Console.WriteLine("Gracias por comprar en latiendita");
                continuar = false;
            }
            else
            {
                continuar = true;
            }
            break;
            
            
    }
} while (continuar);