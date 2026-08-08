using System;
using System.Collections.Generic;
using System.Text;

namespace PokerFit.models
{
    internal class Card
    {
        private int _CardId;
        private int _CardValue;
        private string _CardName;

        public Card(int cardId, int cardValue, string cardName) { 
            this._CardId = cardId;
            this._CardValue = cardValue;
            this._CardName = cardName;
        }

        public int CardId 
        { 
            get { return this._CardId; } 
            set { this._CardId = value; }
        }

        public int CardValue
        {
            get { return this._CardValue; }
            set { this._CardValue = value; }
        }

        public string CardName
        {
            get { return this._CardName; }
            set { this._CardName = value; }
        }
    }
}
