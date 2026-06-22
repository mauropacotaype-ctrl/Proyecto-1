using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
namespace Primer_juego
{
    internal class Ventana
    {

        public int Ancho { get; set; }
        public int Altura { get; set; }

        public Point LimiteSuperior { get; set; }
        public Point LimiteInferior { get; set; }
        public ConsoleColor Color { get; set; }
    

        public Ventana(int ancho, int altura, ConsoleColor color, Point limiteSuperior , Point limiteInferior)
        {
            Ancho = ancho;
            Altura = altura;
            Color = color;
            Init();

            LimiteInferior = limiteInferior;
            LimiteSuperior = limiteSuperior;
        }

        private void Init()
        {   
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
            Console.SetWindowSize(Ancho, Altura);
            Console.SetBufferSize(Ancho, Altura);
            Console.Title = "Nave";
            Console.BackgroundColor = Color;
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(0, 0);
            
            
        }
        public void DibujarMarco()
        {

           
            for ( int i = LimiteSuperior.X; i <= LimiteInferior.X; i++)
            {
                Console.SetCursorPosition(i, LimiteSuperior.Y);
                Console.Write("═");
                Console.SetCursorPosition(i, LimiteInferior.Y);
                Console.Write("═");
            }
            for (int i = LimiteSuperior.Y; i <= LimiteInferior.Y; i++)
            {
                Console.SetCursorPosition(LimiteSuperior.X, i);
                Console.Write("║");
                Console.SetCursorPosition(LimiteInferior.X, i);
                Console.Write("║");
            }
            Console.SetCursorPosition(LimiteSuperior.X, LimiteSuperior.Y);
            Console.Write("╔");
            Console.SetCursorPosition(LimiteInferior.X, LimiteSuperior.Y);
            Console.Write("╗");
            Console.SetCursorPosition(LimiteSuperior.X, LimiteInferior.Y);
            Console.Write("╚");
            Console.SetCursorPosition(LimiteInferior.X, LimiteInferior.Y);
            Console.Write("╝");
        }


    }


}


  



