using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking
{
    public partial class TaiJinnEntities : DbContext
    {
        public TaiJinnEntities(string connectionstring)
             : base(connectionstring)
        {
        }

        public override int SaveChanges()
        {
            try
            {
                return base.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                if (!(ex.InnerException is UpdateException) || !(ex.InnerException.InnerException is SqlException))
                {
                    throw;
                }

                var sqlException = (SqlException)ex.InnerException.InnerException;
                List<string> errorMessages = new List<string>();
                for (var i = 0; i < sqlException.Errors.Count - 1; i++)
                {
                    errorMessages.Add(sqlException.Errors[i].Message.ToString());
                }
                var returnMessage = string.Join("; ", errorMessages);

                throw new DbUpdateException(returnMessage, ex.InnerException);  
            }
            catch (DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                       .SelectMany(x => x.ValidationErrors)
                       .Select(x => x.ErrorMessage);

                var returnMessage = string.Join("; ", errorMessages);
                throw new DbEntityValidationException(returnMessage, ex.EntityValidationErrors);
            }
        }
    }
}
