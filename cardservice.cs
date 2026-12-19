using BLACKJACK_FORMS;
using System;
using System.Collections.Generic;
using System.Text;
using static BLACKJACK_FORMS.cardservice;

namespace BLACKJACK_FORMS
{
    public class cardservice
    {
        public enum naipe { Copas, Paus, Ouros, Espada }
        public int Id { get; }                 // 0 a 51
        public naipe Naipe { get; }
        public int Valor { get; }

        public int Coluna => Valor;            // coluna 0 da folha é o verso, então A = 1 ... K = 13
        public int Linha => (int)Naipe;        // 0 copas, 1 ouros, 2 paus, 3 espadas

        // Pontos no blackjack: Ás = 1 (o 11 é decidido ao somar a mão), figuras (J, Q, K) = 10
        public int Pontos => Math.Min(Valor, 10);

        public cardservice(int id)
        {
            Id = id;
            Naipe = (naipe)(id / 13);
            Valor = id % 13 + 1;
        }
        public string Nome
        {
            get
            {
                string v = Valor switch { 1 => "Ás", 11 => "Valete", 12 => "Dama", 13 => "Rei", _ => Valor.ToString() };
                return $"{v} de {Naipe}";
            }
        }
        
        
    }

    
}
