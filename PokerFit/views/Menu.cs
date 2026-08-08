using System;
using System.Collections.Generic;
using System.Text;

namespace PokerFit.views
{
    internal class Menu
    {
        private string _MenuName;
        private List<OptionMenu> _Options;        

        
        public Menu(string MenuName) {
            this._MenuName = MenuName;
            this._Options = new List<OptionMenu>();
        }

        public string MenuName
        {
            get { return this._MenuName; }
            set { this._MenuName = value; }
        }

        public List<OptionMenu> Options
        {
            get { return this._Options; }
            set { this._Options = value; }
        }

        public void ShowMenu() {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(this._MenuName);

            foreach (OptionMenu opc in this._Options) { 
                sb.AppendLine($"{opc.OptionNbr} - {opc.OptionDesc}");
            }

            sb.AppendLine("");

            Console.WriteLine(sb.ToString());
        }

        public void AddOption(OptionMenu option) { 
            this._Options.Add(option);
        }

        public OptionMenu GetSelectedOption() {
            OptionMenu option = null;

            foreach (OptionMenu opc in this._Options) {
                if (opc.OptionSelected) option = opc;
            }

            return option;
        }

        public void SelectOption(int opcValue) {
            foreach (OptionMenu opc in this._Options)
            {
                if (opc.OptionSelected) opc.OptionSelected = false;
                if (opc.OptionNbr == opcValue) opc.OptionSelected = true;
            }
        }

    }
}
