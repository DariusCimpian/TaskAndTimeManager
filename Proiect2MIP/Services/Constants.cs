using System;
using System.Collections.Generic;
using System.Text;
using Proiect2MIP.Models;
using SQLite;

namespace Proiect2MIP.Services
{


    public static class Constants
    {
        public const string DatabaseFilename = "Proiect2MIP.db3";

        // Flag-uri standard pentru SQLite:
        // - ReadWrite: Citire și scriere
        // - Create: Creează fișierul dacă nu există
        // - SharedCache: Permite acces multi-thread (util în aplicații async)
        public const SQLite.SQLiteOpenFlags Flags =
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;

        // Calea fizică către baza de date
        // FileSystem.AppDataDirectory este folderul standard "privat" al aplicației pe Android/iOS/Windows
        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
