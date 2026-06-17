using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intro261
{
    internal class Game
    {
        private string[] texts;

        private int life;

        private int[] enemyLifes;

        private int enemyTurn;

        public void Execute()
        {
            PlayRPG();
        }

        private void PlayRPG()
        {
            life = 10;
            enemyLifes = new int[3];
            enemyLifes[0] = 3;
            enemyLifes[1] = 2;
            enemyLifes[2] = 3;
            enemyTurn = 0;

            while (IsEnemyAlive() && life > 0)
            {
                PlayerTurn();
                if(IsEnemyAlive())
                {
                    EnemyTurn();
                }
            }
        }

        private void PlayerTurn()
        {
            Console.WriteLine($"Tienes {life} de vida");
            Console.WriteLine($"Introduce el número del enemigo a atacar:");
            for(int i = 0; i < enemyLifes.Length; i++)
            {
                Console.WriteLine($"{i}: Vida: {enemyLifes[i]}");
            }

            int selected = int.Parse(Console.ReadLine());
            if (selected >= 0 && selected < enemyLifes.Length) 
            {
                enemyLifes[selected]--;
            }
            else
            {
                Console.WriteLine("Enemigo no existe");
            }
        }

        private void EnemyTurn()
        {

        }

        private bool IsEnemyAlive()
        {
            for(int i=0;i<enemyLifes.Length; i++)
            {
                if (enemyLifes[i] > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private void Play()
        {
            texts = new string[6];
            texts[0] = "Inició el juego:";
            texts[1] = "Entras al bosque";
            texts[2] = "Ves un ave";
            texts[3] = "El ave te ataca";
            texts[4] = "Mueres";
            texts[5] = "Se acabó el juego";
            ShowStory(texts);
        }

        private void ShowStory(string[] story)
        {
            for (int i = 0; i < story.Length; i++)
            {
                Console.WriteLine(story[i]);
                Continue();
            }
        }

        private void Continue()
        {
            Console.WriteLine("Presiona una tecla para continuar");
            Console.ReadKey();
        }


    }
}
