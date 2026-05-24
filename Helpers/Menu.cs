using Book_Application.Controllers;
using System;
using Spectre.Console;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Helpers
{
    public enum Methods
    {
        CreateAutor=1,
        GetAutorByID,
        FilterAutorsByAge,
        FilterAutorsByAdress,
        SearchAutorsByFullName,
        GetAllAutors,
        DeleteAutor,
        CreateBook,
        GetBookByID,
        FilterBooksByColor,
        FilterBooksByAutor,
        SearchBooksByName,
        GetAllBooks,
        DeleteBook


    }
    internal class Menu
    {
        public static void StartApp()
        {
            BookControllers bc = new();
            AutorController ac = new();
            AnsiConsole.Write( new FigletText("Book Application")  .Centered()   .Color(Color.Green));

             



            while (true) {
                Console.WriteLine();

               

                Console.WriteLine(" 1.Create Autor    2.Get Autor By ID   3.Filter Autors By Age       4.Filter Autor By Adress   5.Search Autors By Fullname   6.Get All Autors   7.Delete Autor   ");

                Console.WriteLine(" 8.Create Book     9.Get Book By ID   10.Filter Books By Color    11.Filter Books By Autor    12.Search Books By Name      13.Get All Books    14.Delete Book   15.Exit   16.Clear Screen");

                Console.WriteLine();
                int choose=0;
                
                   choose = CheckInputs.TryConvertToInt();
                

                switch (choose)
                {
                    case (int)Methods.CreateAutor: //1
                        ac.Create();
                        break;
                    case (int)Methods.GetAutorByID: //2
                        ac.GetByID();
                        break;
                    case (int)Methods.FilterAutorsByAge: //3
                        ac.FilterByAge();
                        break;
                    case (int)Methods.FilterAutorsByAdress: //4
                        ac.FilterByAdress();
                        break;
                    case (int)Methods.SearchAutorsByFullName: //5
                        ac.SearchByFullName();
                        break;
                    case (int)Methods.GetAllAutors: //6
                        ac.GetAll();
                        break;
                    case (int)Methods.DeleteAutor: //7
                        ac.Delete();
                        break;

                    case (int)Methods.CreateBook://8
                        bc.Create();
                        break;
                    case (int)Methods.GetBookByID://9
                        bc.GetByID();
                        break;
                    case (int)Methods.FilterBooksByColor://10
                        bc.FilterByColor();
                        break;
                    case (int)Methods.FilterBooksByAutor://11
                        bc.FilterByAutor();
                        break;
                    case (int)Methods.SearchBooksByName://12
                        bc.SearchByName();
                        break;
                    case (int)Methods.DeleteBook://13
                        bc.Delete();
                        break;
                    case (int)Methods.GetAllBooks://14
                        bc.GetAll();
                        break;
                    case 16: //15
                        return;
                    case 17:
                        Console.Clear();//16
                        break;
                    default:
                            "You can choose numbers from 1 to 17".ShowError();
                            break;

                        }


                }




               
            
            
            
            }





        }
    }

