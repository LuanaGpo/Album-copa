using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using PCLExt.FileStorage.Folders;

namespace Album.Services
{
    public class DataBaseService
    {
        public SQLiteConnection GetConnection()
        {
            var pasta = new LocalRootFolder();

            var arquivo =
                pasta.CreateFile("album2026",
                    PCLExt.FileStorage.
                    CreationCollisionOption.OpenIfExists);

            return new SQLiteConnection(arquivo.Path);
        }
    }
}
