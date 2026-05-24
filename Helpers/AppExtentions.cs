using Book_Application.Models;
using Microsoft.VisualBasic;
using Spectre.Console;
using System;
using System.Reflection.Emit;


namespace Book_Application.Helpers
{
    internal static class AppExtentions
    {
         static Table GetAutorTable()
        {
            
            Table autorsTable =  new(); ;
           
           
            

            autorsTable.AddColumn("ID");
            autorsTable.AddColumn("FullName");
            autorsTable.AddColumn("Email");
            autorsTable.AddColumn("Age");
            autorsTable.AddColumn("Adress");
            autorsTable.AddColumn("Create Date");
            return autorsTable;
            





        }
         static Table GetBookTable()
        {
            
            Table bookTable=new Table();
            
            bookTable.AddColumn("ID");
            bookTable.AddColumn("Name");
            bookTable.AddColumn("Color");
            bookTable.AddColumn("Autor name");
            bookTable.AddColumn("Create date");

            return bookTable;
            





        }

        
           
            
        public static void ShowBook(this Book book)
        {
            Table bookTable = GetBookTable();
            bookTable.AddRow(book.ID.ToString(),book.Name,book.Color,book.Autor.Fullname,book.CreateDate.ToString("dd:MM:yyyy"));
            AnsiConsole.Write(bookTable);
        }


        public static void ShowBooks(this Book[] books)
        {
            Table bookTable = GetBookTable();
            foreach (Book book in books) { 
            bookTable.AddRow(book.ID.ToString(), book.Name, book.Color, book.Autor.Fullname, book.CreateDate.ToString("dd:MM:yyyy"));
            }
            AnsiConsole.Write(bookTable);
        }

        public static void ShowAutors(this Autor[] autors)
        {

            Table autorsTable = GetAutorTable();
            foreach (var autor in autors)
            {
                autorsTable.AddRow(autor.ID.ToString(),autor.Fullname,autor.Email,autor.Age.ToString(),autor.Adress,autor.CreateDate.ToString("dd:MM:yyyy"));
            }
            AnsiConsole.Write(autorsTable);

        }
        public static void ShowAutor(this Autor autor)
        {
             Table autorsTable = GetAutorTable();
            autorsTable.AddRow(autor.ID.ToString(), autor.Fullname, autor.Email, autor.Age.ToString(), autor.Adress, autor.CreateDate.ToString("dd:MM:yyyy"));
            
            AnsiConsole.Write(autorsTable);
        }

        public static  void ShowNotice(this string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void ShowError(this string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
        }

    }
}
