using Primer_juego;
using System.Drawing;


Ventana ventana;
NAVE nave;
Enemigo enemigo1;
Enemigo enemigo2;  
Enemigo enemigoboss;
bool jugar = true;


void Inciar()
{
    Ventana ventana = new Ventana(200, 190, ConsoleColor.Black, new Point(5, 3), new Point(150, 50));
    ventana.DibujarMarco();
    nave = new NAVE(new Point(84, 40), ConsoleColor.White, ventana);
    nave.dibujar();
    enemigo1 = new Enemigo(new Point(85, 10), ConsoleColor.Red, ventana, TipoEnemigo.Normal);
    enemigo1.Dibujar();
    enemigo2 = new Enemigo(new Point(50, 10), ConsoleColor.Magenta, ventana, TipoEnemigo.Normal);
    enemigo2.Dibujar();
    enemigoboss = new Enemigo(new Point(120, 10), ConsoleColor.Yellow, ventana, TipoEnemigo.Boss);
    

}  

void Game()
{
    while (jugar)
    { 
        enemigo1.Mover();
        enemigo2.Mover();

        nave.Mover(1);
        nave.DIsparar();
        if ( nave.Vida <= 0)
        {
            jugar = false;
            nave.Muerte();
        }
    }

}



Inciar();
Game();
Console.ReadKey();