using System;
using System.Collections.Generic;
using System.Linq;

namespace BLACKJACK_FORMS
{
    public enum ResultadoRodada { JogadorVence, BotVence, Empate }

    /// <summary>
    /// Regras de pontuação do blackjack e a IA do bot.
    /// </summary>
    public static class thebot
    {
        public const int Limite = 21;
        public const int MaxCartas = 5;           // quantidade de slots de carta por mão

        private const int PararDaCasa = 17;       // se o jogador estourou, o bot joga como a "casa"
        private const double RiscoMaximoNoEmpate = 0.35;

        /// <summary>
        /// Soma a mão. O Ás vale 1, e um (e só um) Ás vira 11 se isso não estourar.
        /// </summary>
        public static int Pontuar(IEnumerable<cardservice> mao)
        {
            int total = 0, ases = 0;
            foreach (var carta in mao)
            {
                total += carta.Pontos;
                if (carta.Valor == 1) ases++;
            }
            if (ases > 0 && total + 10 <= Limite)
                total += 10;
            return total;
        }

        /// <summary>
        /// Decide se o bot compra mais uma carta. O jogador já terminou a vez dele,
        /// então o bot enxerga a mão final dele e joga em cima disso:
        ///  - jogador estourou: o bot já ganhou, só cumpre a jogada normal da casa (compra até 17);
        ///  - bot na frente: para (comprar só traz risco);
        ///  - bot atrás: parar é derrota certa, então compra;
        ///  - empate: compra só se a chance de estourar (calculada com as cartas ainda não vistas) for baixa.
        /// </summary>
        public static bool DeveComprar(IReadOnlyList<cardservice> maoBot, IReadOnlyList<cardservice> maoJogador)
        {
            int bot = Pontuar(maoBot);
            int jogador = Pontuar(maoJogador);

            if (bot >= Limite || maoBot.Count >= MaxCartas)
                return false;

            if (jogador > Limite)
                return bot < PararDaCasa;

            if (bot > jogador)
                return false;

            if (bot < jogador)
                return true;

            return ChanceDeEstourar(maoBot, maoJogador) < RiscoMaximoNoEmpate;
        }

        /// <summary>
        /// Probabilidade de a próxima carta fazer o bot estourar, considerando as cartas
        /// que ele ainda não viu (baralho de 52 menos as cartas que estão na mesa).
        /// </summary>
        public static double ChanceDeEstourar(IReadOnlyList<cardservice> maoBot, IReadOnlyList<cardservice> maoJogador)
        {
            var vistas = new HashSet<int>(maoBot.Select(c => c.Id).Concat(maoJogador.Select(c => c.Id)));
            int restantes = 0, estouram = 0;

            for (int id = 0; id < 52; id++)
            {
                if (vistas.Contains(id)) continue;
                restantes++;
                if (Pontuar(maoBot.Append(new cardservice(id))) > Limite)
                    estouram++;
            }

            return restantes == 0 ? 1.0 : (double)estouram / restantes;
        }

        public static ResultadoRodada Resolver(IReadOnlyList<cardservice> maoJogador, IReadOnlyList<cardservice> maoBot)
        {
            int jogador = Pontuar(maoJogador);
            int bot = Pontuar(maoBot);

            if (jogador > Limite) return ResultadoRodada.BotVence;
            if (bot > Limite) return ResultadoRodada.JogadorVence;
            if (jogador > bot) return ResultadoRodada.JogadorVence;
            if (bot > jogador) return ResultadoRodada.BotVence;
            return ResultadoRodada.Empate;
        }
    }
}
