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

        enum Direccion
        {
            Arriba, Abajo, Izquierda, Derecha
        }
        public bool Vivo { get; set; }

        public float Vida { get; set; }
        public Point Posicion { get; set; }
        public Ventana VentanaC { get; set; }
        public ConsoleColor Color { get; set; }
        public TipoEnemigo TipoEnemigoE { get; set; }
        public List<Point> PosicionesEnemigo { get; set; }


        private Direccion _direcion ;
        private DateTime _tiempoDireccion;
        private float _tiempoDirecionAleatorio;

        private DateTime _tiempoMovimiento;
        public Enemigo(Point posicion, ConsoleColor color, Ventana ventana, TipoEnemigo tipoEnemigo )

        {
            Posicion = posicion;
            Color = color;
            VentanaC = ventana;
            TipoEnemigoE = tipoEnemigo;
            Vivo = true;
            Vida = 100;
            _direcion = Direccion.Derecha;
            _tiempoDireccion = DateTime.Now;
            _tiempoDirecionAleatorio = 1000;
            _tiempoMovimiento = DateTime.Now;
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





        


        public void Colisiones(Point posicionAux)
        {
            int ancho = 3;
            if(TipoEnemigoE == TipoEnemigo.Boss)
                ancho = 7;
           
            if (posicionAux.X <= VentanaC.LimiteSuperior.X + 2)
            
                _direcion = Direccion.Derecha; 
            
            if (posicionAux.X + ancho >= VentanaC.LimiteInferior.X - 2 )
                _direcion = Direccion.Izquierda;
   
            if (posicionAux.Y <= VentanaC.LimiteSuperior.Y + 1)
                _direcion = Direccion.Abajo;
            
            if (posicionAux.Y + 2 >= VentanaC.LimiteInferior.Y - 30 )
            _direcion = Direccion.Arriba;

            Posicion = posicionAux;


        }

        





        





        public void Movimiento(ref Point posicionAux)
        {
            switch (_direcion)
            {
                case Direccion.Derecha:
                    posicionAux.X += 1;
                    break;
                case Direccion.Izquierda:
                    posicionAux.X -= 1;
                    break;
                case Direccion.Arriba:
                    posicionAux.Y -= 1;
                    break;
                case Direccion.Abajo:
                    posicionAux.Y += 1;
                    break;
            }




        }



        public void Mover()
        {

            int tiempo = 50;
            if (TipoEnemigoE == TipoEnemigo.Boss)
                tiempo = 25;

            if (DateTime.Now > _tiempoMovimiento.AddMilliseconds(tiempo))
            {
                Borrar();
                DIreccionAleatoria();
                Point posicionAux = Posicion;
                Movimiento(ref posicionAux);
                Colisiones(posicionAux);
                Dibujar();
                _tiempoMovimiento = DateTime.Now;
            }

        }


        public void DIreccionAleatoria()
        {
            

            if (DateTime.Now > _tiempoDireccion.AddMilliseconds(_tiempoDirecionAleatorio) && (_direcion == Direccion.Derecha || _direcion == Direccion.Izquierda))

            {
                Random random = new Random();
                int numAleatorio = random.Next(1, 5);
                switch (numAleatorio)
                {
                    case 1:
                        _direcion = Direccion.Derecha;
                        break;
                    case 2:
                        _direcion = Direccion.Izquierda;
                        break;
                    case 3:
                        _direcion = Direccion.Arriba;
                        break;
                    case 4:
                        _direcion = Direccion.Abajo;
                        break;
                }
                _tiempoDireccion = DateTime.Now;
                _tiempoDirecionAleatorio = random.Next(1000, 2000);


            }
            if (DateTime.Now > _tiempoDireccion.AddMilliseconds(400) && (_direcion == Direccion.Arriba || _direcion == Direccion.Abajo))

            {
                Random random = new Random();
                int numAleatorio = random.Next(1, 3);
                switch (numAleatorio)
                {
                    case 1:
                        _direcion = Direccion.Derecha;
                        break;
                    case 2:
                        _direcion = Direccion.Izquierda;
                        break;
                }
                _tiempoDireccion = DateTime.Now;

            }

        }





    }
}

