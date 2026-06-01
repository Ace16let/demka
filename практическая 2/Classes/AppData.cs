using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using практическая_2.Models;
using System.Data.Entity;

namespace практическая_2.Classes
{
    internal class AppData
    {
        private static практическая_2Entities _db;

        public static практическая_2Entities db
        {
            get
            {
                if (_db == null)
                {
                    _db = new практическая_2Entities();
                    // Отключаем создание прокси
                    _db.Configuration.ProxyCreationEnabled = false;
                    // Отключаем ленивую загрузку
                    _db.Configuration.LazyLoadingEnabled = false;
                }
                return _db;
            }
        }

        public static User CurrentUser { get; set; }
        public static SelfData UserData { get; set; }
    }
}