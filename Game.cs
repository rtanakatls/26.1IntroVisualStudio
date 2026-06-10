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

        public void Execute()
        {
            Play();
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
