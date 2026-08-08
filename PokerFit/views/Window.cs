using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace PokerFit.views
{
    internal class Window
    {
        private bool _Exit;
        private Dictionary<string,Menu> _MenuList;

        public Window() {
            this._Exit = false; 
            
            Init();
        }

        public bool Exit
        {
            get { return this._Exit; }
            set { this._Exit = value; }
        }

        public Dictionary<string, Menu> MenuList {
            get { return this._MenuList; }
            set { this._MenuList = value; }
        }

        public void Init() {
            this._MenuList = new Dictionary<string, Menu>();

            InitMenus();
        
        }

        public void UpdateWindow() { 
        }

        public void InitMenus() {

            Menu mainMenu = new Menu("PokerFit Menu Principal: ");
            mainMenu.AddOption(new OptionMenu(1, "Jugar"));
            mainMenu.AddOption(new OptionMenu(2, "Comprar Tokens"));
            mainMenu.AddOption(new OptionMenu(3, "Puntajes"));
            mainMenu.AddOption(new OptionMenu(4, "Salir"));
            this._MenuList.Add("main-menu", mainMenu);

            Menu buyTokensMenu = new Menu("Compra de Tokens: ");
            buyTokensMenu.AddOption(new OptionMenu(1, "Blanco  - 1"));
            buyTokensMenu.AddOption(new OptionMenu(2, "Rojo    - 5"));
            buyTokensMenu.AddOption(new OptionMenu(3, "Azul    - 100"));
            buyTokensMenu.AddOption(new OptionMenu(4, "Gris    - 250"));
            buyTokensMenu.AddOption(new OptionMenu(5, "Verde   - 1000"));
            buyTokensMenu.AddOption(new OptionMenu(6, "Celeste - 2000"));
            buyTokensMenu.AddOption(new OptionMenu(7, "Negro   - 3000"));
            buyTokensMenu.AddOption(new OptionMenu(8, "Terminar"));
            this._MenuList.Add("buy-token-menu", buyTokensMenu);


            Menu playMenu = new Menu("Acciones: ");
            playMenu.AddOption(new OptionMenu(1, "Pedir carta"));
            playMenu.AddOption(new OptionMenu(2, "Desechar carta"));
            playMenu.AddOption(new OptionMenu(3, "Subir apuesta"));
            playMenu.AddOption(new OptionMenu(4, "Plantarse"));
            playMenu.AddOption(new OptionMenu(5, "Terminar"));
            this._MenuList.Add("play-menu", playMenu);



        }

        public int SelectOption() {
            //window.MenuList["main-menu"].getSelectedOption()
            int opcValue = 0;

            Console.WriteLine("Seleccione una opcion: ");
            opcValue = int.Parse(Console.ReadLine());

            switch (opcValue)
            {
                case 1:
                    this.MenuList["play-menu"].ShowMenu(); 
                    break;
                case 2:
                    this.MenuList["buy-token-menu"].ShowMenu();
                    break;
                case 3:
                    Console.WriteLine("Aqui se muestran los puntajes");
                    break;
                case 4: 
                    this._Exit = true;
                    break;
            }

            return opcValue;
        }
    }
}
