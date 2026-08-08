using PokerFit.views;
using System.Security.Principal;

void main() {
    bool exit = false;
    Window window = new Window();

    //window.MenuList.GetValueOrDefault("main-menu", null).ShowMenu();
    window.MenuList["main-menu"].ShowMenu();

    
    while (!window.Exit)
    {
        window.SelectOption();

    }

}

main();
