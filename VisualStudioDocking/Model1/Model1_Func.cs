using System;
using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisualStudioDocking.Model;

namespace VisualStudioDocking
{
    class Model1_Func
    {

        public String BuildConnectionString()
        {
            // Build the connection string from the provided datasource and database
            String DataSource = MyStaticValues.連線主機;  // "114.33.118.128";  //"114.35.139.138"; // MyStaticValues.連線主機;  //"127.0.0.1"; // MyStaticValues.連線主機;
            
            
            
            String Database = "TaiJinn";
                          
            String connString = @"data source=" + DataSource + ";initial catalog=" +
            Database + ";integrated security=false;MultipleActiveResultSets=True;App=EntityFramework;User ID=PDA_USER;Password=wms;";
           // Database + ";User ID=PDA_USER;Password=wms;";

            var entityBuilder = new EntityConnectionStringBuilder();

            // use your ADO.NET connection string
            entityBuilder.ProviderConnectionString = connString;

            entityBuilder.Provider = "System.Data.SqlClient";

            // Set the Metadata location.
            entityBuilder.Metadata = @"res://*/Model1.csdl|res://*/Model1.ssdl|res://*/Model1.msl";

            return entityBuilder.ToString();
        }
    }
}
