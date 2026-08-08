using System;
using System.Collections.Generic;
using System.Text;


namespace PokerFit.models
{
    internal class Player
    {
        public int _PlayerId;
        public string _Name;
        public double _Money;
        public List<Token> _TokensList;
        public List<Card> _Deck;

        public Player(int playerId, string name, double money) {
            this._PlayerId = playerId;
            this._Name = name;
            this._Money = money;
        }

        public int PlayerId
        {
            get { return _PlayerId; }
            set { _PlayerId = value; }
        }

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public double Money
        {
            get { return _Money; }
            set { _Money = value; }
        }
        public List<Token> TokensList
        {
            get { return _TokensList; }
            set { _TokensList = value; }
        }
        public List<Card> Deck
        {
            get { return _Deck; }
            set { _Deck = value; }
        }

    }
}
