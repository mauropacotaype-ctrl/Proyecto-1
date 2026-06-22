using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
namespace Primer_juego
{


    public enum TipoEnemigo
    {
        Normal, Boss
    }
    internal class Enemigo
    {
        public bool Vivo { get; set; }

        public float Vida { get; set; }
        public Point Posicion { get; set; }
        public Ventana VentanaC { get; set; }
        public ConsoleColor Color { get; set; }
        public TipoEnemigo TipoEnemigoE { get; set; }
        public List<Point> PosicionesEnemigo { get; set; }

        public Enemigo(Point posicion, ConsoleColor color, Ventana ventana, TipoEnemigo tipoEnemigo )

        {
            Posicion = posicion;
            Color = color;
            VentanaC = ventana;
            TipoEnemigoE = tipoEnemigo;
            Vivo = true;
            Vida = 100;
            PosicionesEnemigo = new List<Point>();



        }



        public void Dibujar()
        {

            switch ( TipoEnemigoE)
            {
                case TipoEnemigo.Normal:
                    DibujoNormal();
                    break;
                case TipoEnemigo.Boss:
                    DibujoBoss();
                    break;

            }

        }

        public void DibujoNormal()
        {
            Console.ForegroundColor = Color;
            int X = Posicion.X;
            int Y = Posicion.Y;

            Console.SetCursorPosition(X+1, Y);
            Console.Write("▄▄");
            Console.SetCursorPosition(X, Y + 1);
            Console.Write("████");
            Console.SetCursorPosition(X, Y + 2);
            Console.Write("▀  ▀");

            PosicionesEnemigo.Clear();

            PosicionesEnemigo.Add( new Point(X + 1, Y));
            PosicionesEnemigo.Add(new Point(X + 2, Y));

            PosicionesEnemigo.Add(new Point(X, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 1, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 2, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 3, Y + 1)); 

            PosicionesEnemigo.Add(new Point(X, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 3, Y + 2));

        }

        public void DibujoBoss()
        {
            Console.ForegroundColor = Color;
            int X = Posicion.X;
            int Y = Posicion.Y;

            Console.SetCursorPosition(X+1, Y);
            Console.Write("█▄▄▄▄█");
            Console.SetCursorPosition(X, Y + 1);
            Console.Write("██ ██ ██");
            Console.SetCursorPosition(X, Y + 2);
            Console.Write("█▀▀▀▀▀▀█");

            PosicionesEnemigo.Clear();

            PosicionesEnemigo.Add(new Point(X + 1, Y));
            PosicionesEnemigo.Add(new Point(X + 2, Y));
            PosicionesEnemigo.Add(new Point(X + 3, Y));
            PosicionesEnemigo.Add(new Point(X + 4, Y));
            PosicionesEnemigo.Add(new Point(X + 5, Y));
            PosicionesEnemigo.Add(new Point(X + 6, Y));

            PosicionesEnemigo.Add(new Point(X, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 1, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 3, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 4, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 6, Y + 1));
            PosicionesEnemigo.Add(new Point(X + 7, Y + 1));


            PosicionesEnemigo.Add(new Point(X, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 1, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 2, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 3, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 4, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 5, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 6, Y + 2));
            PosicionesEnemigo.Add(new Point(X + 7, Y + 2));
        }

        public void Borrar()
        {
            foreach (Point item in PosicionesEnemigo)
            {
                Console.SetCursorPosition(item.X, item.Y);
                Console.Write(" ");
            }
        }



    }
}

