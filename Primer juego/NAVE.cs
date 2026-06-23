using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Primer_juego
{
    internal class NAVE
    {

        public float Vida { get; set; }
        public Point Posicion { get; set; }
        public ConsoleColor Color { get; set; }
        public Ventana VentanaC { get; set; }
        public List <Point> PosicionesNave { get; set; }
        public List <bala> Balas { get; set; }
        public float SobreCarga { get; set; }
        public bool SobrecargadaCond { get; set; }

        public float BalaEspecial { get; set; }
        public NAVE(Point posicion, ConsoleColor color, Ventana ventana)
        {
            Vida = 100;
            Posicion = posicion;
            Color = color;
            VentanaC = ventana;

            PosicionesNave = new List<Point>();
            Balas = new List<bala>();
          
        }






        public void dibujar()
        {
           
            Console.ForegroundColor = Color;
            int X = Posicion.X;
            int Y = Posicion.Y;

            Console.SetCursorPosition(X + 3, Y);
            Console.Write("A");
            Console.SetCursorPosition(X + 1, Y + 1);
            Console.Write("<{x}> ");
            Console.SetCursorPosition(X, Y + 2);
            Console.Write("± W W ±");

            PosicionesNave.Clear();

            PosicionesNave.Add( new Point(X+3, Y));

            PosicionesNave.Add(new Point(X + 1, Y + 1));
            PosicionesNave.Add(new Point(X + 2, Y + 1));
            PosicionesNave.Add(new Point(X + 3, Y + 1));
            PosicionesNave.Add(new Point(X + 4, Y + 1));
            PosicionesNave.Add(new Point(X + 5, Y + 1));

            PosicionesNave.Add(new Point(X, Y + 2));
            PosicionesNave.Add(new Point(X + 2, Y + 2));
            PosicionesNave.Add(new Point(X + 4, Y + 2));
            PosicionesNave.Add(new Point(X + 6, Y + 2));

        }



        public void Borrar()
        {
            foreach (var item in PosicionesNave)
            {
                Console.SetCursorPosition(item.X, item.Y);
                Console.Write(" ");
            }

        }






        public void Teclado(ref Point distancia, int velocidad)
        {
            ConsoleKeyInfo tecla = Console.ReadKey(true);

            if (tecla.Key == ConsoleKey.W)
                distancia = new Point(0, -1);
            if (tecla.Key == ConsoleKey.S)
                distancia = new Point(0, 1);
            if (tecla.Key == ConsoleKey.D)
                distancia = new Point(1, 0);
            if (tecla.Key == ConsoleKey.A)
                distancia = new Point(-1, 0);
            


            distancia.X *= velocidad;
            distancia.Y *= velocidad;
        

            if ( tecla.Key == ConsoleKey.RightArrow)
            {


                if ( !SobrecargadaCond)
                {
                    bala bala = new bala(new Point(Posicion.X + 6, Posicion.Y + 2), ConsoleColor.White, TipoBala.Normal);
                    Balas.Add(bala);

                    SobreCarga += 1.2f;
                    if (SobreCarga >= 100)
                    {
                        SobrecargadaCond = true;
                        SobreCarga = 100;
                    }
                }
            }

            if (tecla.Key == ConsoleKey.LeftArrow)
            {   
                if (!SobrecargadaCond )
                {
                    bala bala = new bala(new Point(Posicion.X, Posicion.Y + 2), ConsoleColor.White, TipoBala.Normal);
                    Balas.Add(bala);

                    SobreCarga += 1.2f;
                    if (SobreCarga >= 100)
                    {
                        SobrecargadaCond = true;
                        SobreCarga = 100;
                    }   
                }
                
            }

            if (tecla.Key == ConsoleKey.UpArrow)
            {

                if ( BalaEspecial >= 100)
                {
                    bala bala = new bala(new Point(Posicion.X + 2, Posicion.Y - 2), ConsoleColor.White, TipoBala.Especial);
                    Balas.Add(bala);
                    BalaEspecial = 0;

                }

            }







        }
        public void Colisiones(Point distancia)
        {
            Point posicionAux = new Point(Posicion.X + distancia.X, Posicion.Y + distancia.Y);
            if (posicionAux.X <= VentanaC.LimiteSuperior.X)
                posicionAux.X = VentanaC.LimiteSuperior.X + 1;
            if (posicionAux.X +6 >= VentanaC.LimiteInferior.X)
                posicionAux.X= VentanaC.LimiteInferior.X - 6 - 1;
            if (posicionAux.Y <= (VentanaC.LimiteSuperior.Y) + 15)  // Limite superior de la ventana + el espacio que ocupa la nave
                posicionAux.Y = (VentanaC.LimiteSuperior.Y +1) +15;  // Limite inferior de la ventana - el espacio que ocupa la nave
            if (posicionAux.Y +2 >= VentanaC.LimiteInferior.Y)
                posicionAux.Y = VentanaC.LimiteInferior.Y - 3;
            Posicion = posicionAux;

        }






        public void Informacion()

        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(VentanaC.LimiteSuperior.X, VentanaC.LimiteSuperior.Y-1);
            Console.Write("VIDA " + (int)Vida + "%  ");

            if (SobreCarga <= 0)
                SobreCarga = 0;
            else
                SobreCarga -= 0.0007f;

            if (SobreCarga <= 70)
                SobrecargadaCond = false;
            
                if (SobrecargadaCond)
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ForegroundColor = ConsoleColor.White;

           
                Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(VentanaC.LimiteSuperior.X + 13, VentanaC.LimiteSuperior.Y - 1);
            Console.Write("SOBRECARGA: " + (int)SobreCarga + " %  ");

            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition( VentanaC.LimiteSuperior.X+32, VentanaC.LimiteSuperior.Y - 1);
            Console.Write("BALA ESPECIAL: " + (int)BalaEspecial + " %  ");
            if (BalaEspecial >= 100)
                BalaEspecial = 100;
            else
                BalaEspecial += 0.0005f;
        }











        public void Mover(int velocidad)
        {
            if (Console.KeyAvailable)
            {
                Borrar();
                Point distancia = new Point();
                Teclado ( ref distancia, velocidad);
                Colisiones(distancia);
                dibujar();
            }

            Informacion();    

        }
        public void DIsparar()
        {
            for ( int i = 0; i < Balas.Count; i++)
            {
               if (Balas[i].Mover(1, VentanaC.LimiteSuperior.Y))
                    
                    {
                    Balas.Remove(Balas[i]);
                    }
                
            }
        }







        public void Muerte ()
        {
            Console.ForegroundColor = Color;
            foreach (Point item in PosicionesNave)

            {

                Console.SetCursorPosition(item.X, item.Y);
                Console.Write("X");
                Thread.Sleep(200);
            }


            foreach(Point item in PosicionesNave)

            {

                Console.SetCursorPosition(item.X, item.Y);
                Console.Write(" ");
                Thread.Sleep(200);
            }









        }












        }

}




    


