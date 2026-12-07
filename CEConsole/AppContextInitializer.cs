using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using libCompEmp;

namespace CEConsole;

public static class AppContextInitializer
{
    public static Repository CreateRepository()
    {
        ApplicationContext context = new ApplicationContext();

        Repository repository = new Repository(context);

        return repository;
    }
}
