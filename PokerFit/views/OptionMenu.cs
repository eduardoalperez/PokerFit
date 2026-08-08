using System;
using System.Collections.Generic;
using System.Text;

namespace PokerFit.views
{
    internal class OptionMenu
    {
        private int _OptionNbr;
        private string _OptionDesc;
        private bool _OptionSelected;
        private Menu _SubMenu;

        public OptionMenu(int OptionNbr, string OptionDesc) {
            this._OptionNbr = OptionNbr;
            this._OptionDesc = OptionDesc;
            this._OptionSelected = false;
        }

        public OptionMenu(int OptionNbr, string OptionDesc, Menu subMenu)
        {
            this._OptionNbr = OptionNbr;
            this._OptionDesc = OptionDesc;
            this._OptionSelected = false;
            this._SubMenu = subMenu;
        }

        public int OptionNbr
        {
            get { return this._OptionNbr; }
            set { this._OptionNbr = value; }
        }
        public string OptionDesc
        {
            get { return this._OptionDesc; }
            set { this._OptionDesc = value; }
        }

        public bool OptionSelected
        {
            get { return this._OptionSelected; }
            set { this._OptionSelected = value; }
        }

        public Menu SubMenu
        {
            get { return this._SubMenu; }
            set { this._SubMenu = value; }
        }

    }
}
