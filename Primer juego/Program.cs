using Primer_juego;
using System.Drawing;


Ventana ventana;
NAVE nave;



void Inciar()
{
    Ventana ventana = new Ventana(170, 150, ConsoleColor.Black, new Point(5, 0), new Point(120, 100));
    ventana.DibujarMarco();
    nave = new NAVE(new Point(80, 30), ConsoleColor.White, ventana);
    nave.dibujar();
}

Inciar();
Console.ReadKey();