using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02.models
{
    /// <summary>
    /// Этот класс создан для хранения переменных Context (для взаимодействия с базой данных) и currentUser (для хранения текущего пользователя)
    /// </summary>
    internal class Core
    {
        public static bicyclesEntities Context = new bicyclesEntities();

        public static Users CurrentUser = null;
    }
}
