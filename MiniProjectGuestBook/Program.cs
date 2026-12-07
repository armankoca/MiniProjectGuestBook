using MiniProjectGuestBook;

Dictionary<string, int> guestList = new Dictionary<string, int>();
guestList = Methods.GetGuestList();
Methods.PrintGuestList(guestList);