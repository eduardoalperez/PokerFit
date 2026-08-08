using System;
using System.Collections.Generic;
using System.Text;

namespace PokerFit.models
{
    internal class Game
    {
        private int _GameId;
        private List<Card> _Cards;
        private Player _Player;
        private Player _Croupier;

        public Game(int gameId) {
            this._GameId = gameId;
        }

        public int GameId 
        { 
            get { return this._GameId; }
            set { this._GameId = value; }
        }
        
        public List<Card> Cards
        {
            get { return this._Cards; }
            set { this._Cards = value; }
        }
        
        public Player Player
        {
            get { return this._Player; }
            set { this._Player = value; }
        }

        public Player Croupier
        {
            get { return this._Croupier; }
            set { this._Croupier = value; }
        }


    }
}
