using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Primer_juego
{
    internal class NAVE
    {

        public float Vida { get; set; }
        public Point Posicion { get; set; }
        public ConsoleColor Color { get; set; }
        public Ventana VentanaC { get; set; }

        public NAVE(Point posicion, ConsoleColor color, Ventana ventana)
        {
            Vida = 100;
            Posicion = posicion;
            Color = color;
            VentanaC = ventana;
        }
        public void dibujar()
        {
            Console.ForegroundColor = Color;
            int x = Posicion.X;
            int y = Posicion.Y;

            Console.SetCursorPosition(x+3, y - 6);
            Console.Write("▲");
            Console.SetCursorPosition(x + 1, y - 5);
            Console.Write("<{x}>");
            Console.SetCursorPosition(x, y - 4);
            Console.Write("± W-W ±"); 
        }
    }
}
