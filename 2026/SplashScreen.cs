
using System;

namespace AdventOfCode._2026;

class SplashScreenImpl : ISplashScreen {

    public void Show() {

        var color = Console.ForegroundColor;
        Write(0xcc00, false, "           ▄█▄ ▄▄█ ▄ ▄ ▄▄▄ ▄▄ ▄█▄  ▄▄▄ ▄█  ▄▄ ▄▄▄ ▄▄█ ▄▄▄\n           █▄█ █ █ █ █ █▄█ █ █ █   █ █ █▄ ");
            Write(0xcc00, false, " █  █ █ █ █ █▄█\n           █ █ █▄█ ▀▄▀ █▄▄ █ █ █▄  █▄█ █   █▄ █▄█ █▄█ █▄▄  {:year 2026}\n            ");
            Write(0xcc00, false, "\n           ");
            Write(0xcccccc, false, ".--_T\n           'o-OO\\.----.\n           'o--o'.--_T\n           'o-OO\\.----.\n           'o--o'.--_T\n");
            Write(0xcccccc, false, "           'o-OO\\.--_T\n           'o-OO\\.----.\n           'o--o'.--_T\n           'o-OO\\.----.\n      ");
            Write(0xcccccc, false, "     'o--o'.--_T\n           'o-OO\\.----.\n           'o--o'.----.\n           'o--o'.--_T\n           '");
            Write(0xcccccc, false, "o-OO\\.--_T\n           'o-OO\\.----.\n           'o--o'");
            Write(0x666666, false, "  -    ");
            Write(0xff0000, false, "_");
            Write(0xaaaaaa, false, "||");
            Write(0x666666, false, "    -   __       - ///////  ///////// #       \n                 ");
            Write(0xff0000, false, "/__\\");
            Write(0x666666, false, "       /__\\   -   ///////  ///////// #@  ");
            Write(0xcccccc, false, " 1 ");
            Write(0xffff66, false, "**\n                 ");
            Write(0xff0000, false, "|_");
            Write(0x9b715b, false, "n");
            Write(0xff0000, false, "|  /\\");
            Write(0x666666, false, "   |_n|      ///////  ///////// ###       \n           IIIIIIIIIII");
            Write(0xff0000, false, "/__\\");
            Write(0x666666, false, "IIIIIIIIIIIIIIIIIIIIIIIIIIIIIII/##  ");
            Write(0xcccccc, false, "12 ");
            Write(0x666666, false, "**\n           ");
            Write(0xaaaaaa, false, "||");
            Write(0x9900, false, "_     ");
            Write(0xffff66, true, "*  ");
            Write(0xff0000, false, "|");
            Write(0x9b715b, false, "n");
            Write(0xff0000, false, "_|");
            Write(0x666666, false, "      -     ////////// ____ ###H##       \n           ");
            Write(0x9900, false, "/__\\");
            Write(0x666666, false, " H  ");
            Write(0xff0000, false, "|");
            Write(0x666666, false, "         -    -  ////////// /|XX|\\ ##H##  ");
            Write(0xcccccc, false, " 2 ");
            Write(0x666666, false, "**\n           ");
            Write(0x9900, false, "|_");
            Write(0x9b715b, false, "n");
            Write(0x9900, false, "|");
            Write(0x666666, false, " H   ");
            Write(0x9900, false, "/\\");
            Write(0x666666, false, "    ________  //////////  |_[]_| #@H@#       \n                H  ");
            Write(0x9900, false, "/__\\");
            Write(0x666666, false, "  |        |  -       ###@####@###H##  ");
            Write(0xcccccc, false, "11 ");
            Write(0x666666, false, "**\n            -   H  ");
            Write(0x9900, false, "|__|");
            Write(0x666666, false, "  |_n_[]_[]|    - \\IIIIIIIIIIIIIII\\##       \n                H                  - []  H  #######@###");
            Write(0x666666, false, "@###@  ");
            Write(0xcccccc, false, " 3 ");
            Write(0x666666, false, "**\n              - /IIIIIIIIIIIIIII/ - [][] H [] #@#####  ..  .       \n                   -        -");
            Write(0x666666, false, "   H  []    H  .''''''...'  ''   ");
            Write(0xcccccc, false, "10 ");
            Write(0x666666, false, "**\n           -  ____      -       H [][]   H  ====  ~    ~   ~       \n             /____\\  \\IIIIIII");
            Write(0x666666, false, "III\\ ... [] H .' ~     ~    ~    ");
            Write(0xcccccc, false, " 4 ");
            Write(0x666666, false, "**\n             |n_L-|  H  .'''..''.' - '.  H '..... ~ .''.  .'       \n                     H '.  - ");
            Write(0x666666, false, "   -   -.'  /IIIII/ ''' .  ''    ");
            Write(0xcccccc, false, " 9 ");
            Write(0x666666, false, "**\n             /\\  /\\  H   ''. -  ...'' |\\|\\|\\|| H  ___|_    /       \n            /  \\/  \\ H   .' -");
            Write(0x666666, false, ".''   -  |_____n| H  \\___/   /   ");
            Write(0xcccccc, false, " 5 ");
            Write(0x666666, false, "**\n           / [] \\.'' H .'   .'  /~\\      -     H   | |   / /       \n            /\\'.'/\\  H '...' ");
            Write(0x666666, false, "- /'  \\  -     -  H   | |  /     ");
            Write(0xcccccc, false, " 8 ");
            Write(0x666666, false, "**\n           /  \\ /  \\ /III/\\III/  .' \\IIIIIIIIII\\   | | / / /       \n            /\\ /    \\ /\\/  \\ ");
            Write(0x666666, false, "/ '   . \\        -       /   /   ");
            Write(0xcccccc, false, " 6 ");
            Write(0x666666, false, "**\n           /  \\ /\\   /  \\   /.  '    .\\   -       -  / / /         \n               /  \\ /    \\. '");
            Write(0x666666, false, "  . ' x  .' .   -      /   /     ");
            Write(0xcccccc, false, " 7 ");
            Write(0x666666, false, "**\n           \n");
            
        Console.ForegroundColor = color;
        Console.WriteLine();
    }

   private static void Write(int rgb, bool bold, string text){
       Console.Write($"\u001b[38;2;{(rgb>>16)&255};{(rgb>>8)&255};{rgb&255}{(bold ? ";1" : "")}m{text}");
   }
}
