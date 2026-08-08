using System;
using System.Collections.Generic;
using System.Text;

/*
 1 - Blanco
 5 - Rojo
 100 - Azul
 250 - Gris
 1000 - Verde
 2000 - Celeste
 3000 - Negro
 */

namespace PokerFit.models
{
    internal class Token
    {
        public int _TokenId;
        public int _TokenValue;
        public string _TokenColor;

        public Token(int tokenId, int tokenValue, string tokenColor)
        {
            this._TokenId = tokenId;
            this._TokenValue = tokenValue;
            this._TokenColor = tokenColor;
        }

        public int TokenId 
        {
            get { return this._TokenId; }
            set { this._TokenId = value; }
        }
        
        public int TokenValue
        {
            get { return this._TokenValue; }
            set { this._TokenValue = value; }
        }
        
        public string TokenColor
        {
            get { return this._TokenColor; }
            set { this._TokenColor = value; }
        }
    }
}
